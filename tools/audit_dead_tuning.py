"""Find public static tuning fields that are written but never read.

This project's signature defect is "a value produced and never consumed" --
a tuning knob with a careful doc comment that nothing reads, so changing it
does nothing and nothing says so. Four have been found by hand across
sprints (`ViralEntryMultiplier` aimed at the wrong consumer,
`FlushResistance`, `DcDebrisBiteReduction`, `AntibodyTuning.PoolPrewarm`).
This finds candidates in one pass.

    python3 tools/audit_dead_tuning.py /tmp/out.json

**Read the output as candidates, not findings.** The scan is line-based, so
a read split across two lines is missed: on its first run it flagged four
`EconomyTuning.*Price` fields that are read perfectly well at
`BoneMarrowManager.cs:788-793`, where the expression wraps. Verify every
candidate with a grep before believing it. Of six candidates on that run,
two were real (`AntibodyTuning.PoolPrewarm`, which was never prewarming
anything, and `AntibodyTuning.SecretionIntervalSeconds`, a dead shadow of
a live per-unit field) and four were false.

It also cannot see instance fields on profile classes, which is where
`SpeciesProfile.FlushResistance` hides, nor static sprite properties like
`SpriteShapes.SloughWave`. Both of those remain hand-found.
"""
import re, os, collections, json, sys

ROOT = "/home/lukew/Projects/Biotech/ImmunologyTowerDefense/game/Assets"
SCRIPTS = os.path.join(ROOT, "Scripts")
EDITOR = os.path.join(ROOT, "Editor")

def files(root):
    for dp, dn, fns in os.walk(root):
        for fn in fns:
            if fn.endswith(".cs"):
                yield os.path.join(dp, fn)

# public static (non-readonly, non-const) fields: the tuning knobs
DECL = re.compile(
    r'public\s+static\s+(?!readonly|const)(?:[A-Za-z_][\w<>,\.\?\[\]]*)\s+'
    r'([A-Za-z_]\w*)\s*(?:=|;)')

decls = {}   # name -> (file, line)
for path in files(SCRIPTS):
    rel = os.path.relpath(path, ROOT)
    for i, line in enumerate(open(path, encoding='utf-8', errors='replace'), 1):
        s = line.strip()
        if s.startswith("///") or s.startswith("//"):
            continue
        m = DECL.search(line)
        if m:
            decls.setdefault(m.group(1), (rel, i))

# count every mention, classified
reads = collections.Counter()
writes = collections.Counter()
where_read = collections.defaultdict(list)

ASSIGN_OPS = ('=',)
def classify(name, line, rel, lineno):
    # find each occurrence of the bare identifier
    for m in re.finditer(r'(?<![\w.])(?:[A-Za-z_]\w*\s*\.\s*)?' + re.escape(name) + r'(?![\w])', line):
        frag = line[m.end():].lstrip()
        # a write looks like `Name = ...` but not `Name ==` / `Name =>`
        is_write = frag.startswith('=') and not frag.startswith(('==', '=>'))
        if frag[:2] in ('+=', '-=', '*=', '/='):
            is_write = True   # read-modify-write: counts as both
            reads[name] += 1
            where_read[name].append(f"{rel}:{lineno}")
        if is_write:
            writes[name] += 1
        else:
            reads[name] += 1
            where_read[name].append(f"{rel}:{lineno}")

for root in (SCRIPTS, EDITOR):
    for path in files(root):
        rel = os.path.relpath(path, ROOT)
        for i, line in enumerate(open(path, encoding='utf-8', errors='replace'), 1):
            s = line.strip()
            if s.startswith("///") or s.startswith("//"):
                continue
            for name in decls:
                if name in line:
                    classify(name, line, rel, i)

out = []
for name, (rel, line) in sorted(decls.items()):
    rd = reads[name]
    runtime_reads = [w for w in where_read[name]
                     if w.startswith("Scripts") and not w.startswith(f"{rel}:")]
    out.append({
        'name': name, 'declared': f"{rel}:{line}",
        'reads': rd, 'writes': writes[name],
        'runtime_reads_outside_own_file': len(runtime_reads),
        'read_sites': runtime_reads[:4],
        'all_read_sites': where_read[name][:6],
    })

json.dump(out, open(sys.argv[1], 'w'), indent=1)
print(f"{len(decls)} public static mutable fields")
dead = [o for o in out if o['runtime_reads_outside_own_file'] == 0]
print(f"{len(dead)} with NO runtime read outside their own declaring file\n")
for o in dead:
    print(f"  {o['name']:42} {o['declared']:52} reads={o['reads']:3} writes={o['writes']}")
    if o['all_read_sites']:
        print(f"      mentions: {', '.join(o['all_read_sites'][:4])}")
