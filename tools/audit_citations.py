#!/usr/bin/env python3
"""Audit every DOI / PMID in the repo against PubMed and Crossref.

Why this exists
---------------
Sprint 40 caught five identifiers typed from memory that pointed at the
wrong papers (a quantum-physics paper, a demography letter, a mosquito
study). The follow-up pass found 28 more, 23 of them in a single research
doc, in a pattern that is almost invisible to a human reader: **the right
journal and the right year, attached to the wrong paper.** A reader who
spot-checks "Czepielewski 2021, Immunity" sees a plausible citation and
moves on. Only resolving the identifier catches it.

The test is corroboration, not extraction. For each identifier we resolve
the real record, then ask whether the surrounding prose actually mentions
that paper's authors or title words. That survives the things a regex
cannot parse: markdown tables, reference lists, "The 2014 result", journal
names that look like surnames.

Usage
-----
    python3 tools/audit_citations.py                # whole repo
    python3 tools/audit_citations.py docs/research  # one subtree
    python3 tools/audit_citations.py --json out.json

Exit code is 1 if anything lands in SUSPECT or DEAD, so this can gate a
commit. Needs network; nothing here sends anything but the identifier
itself.

Buckets
-------
  CORROBORATED  resolved, and the prose names its authors or title
  YEAR_OFF      right paper, cited year differs by >1 (usually epub vs
                print — normally benign, listed so it is a choice)
  SUSPECT       resolves to a real paper the prose does NOT describe.
                **This is the dangerous one.** Treat as wrong until proven.
  NO_RECORD     not in PubMed; real in Crossref (fine — many journals are
                not PubMed-indexed), reported for completeness
  DEAD          resolves nowhere. Fabricated, mistyped, or a
                meeting-abstract id masquerading as a paper.
"""
import argparse
import collections
import json
import os
import re
import sys
import time
import urllib.error
import urllib.parse
import urllib.request

UA = {"User-Agent": "citation-audit-script/1.0"}
EUTILS = "https://eutils.ncbi.nlm.nih.gov/entrez/eutils/"
IDCONV = "https://www.ncbi.nlm.nih.gov/pmc/utils/idconv/v1.0/"
CROSSREF = "https://api.crossref.org/works/"

# DOIs in this repo include old Elsevier ids with parentheses
# (10.1016/S0140-6736(13)60844-2), so parens must be allowed -- but a
# trailing ")" that closes a markdown link must not be swallowed.
ID_RE = re.compile(
    r"(10\.\d{4,9}/(?:[^\s\"'`\],;]|\((?=\d))+"   # DOI, incl. "(13)" segments
    r"|PMID:?\s?\d{6,8}"
    r"|PMC\d{6,8})"
)
TRAILING = ".,;:`)]>"

STOP = set(
    """the and for with from that this into their there which when human mouse
    during between after before study results among through within against
    cellular immune response responses cells cell analysis review effects
    effect role roles using based associated global national regional""".split()
)

SKIP_DIRS = (".git", "Library", "Builds", "Logs", "obj", "Temp", "node_modules")


def fetch(url, data=None, tries=4):
    for attempt in range(tries):
        try:
            req = urllib.request.Request(
                url, data=data.encode() if data else None, headers=UA
            )
            return urllib.request.urlopen(req, timeout=90).read().decode(
                "utf-8", "replace"
            )
        except urllib.error.HTTPError as exc:
            if exc.code == 404:
                return "NOTFOUND"
            if attempt == tries - 1:
                return None
            time.sleep(2 + 3 * attempt)
        except Exception:
            if attempt == tries - 1:
                return None
            time.sleep(2 + 3 * attempt)
    return None


def harvest(roots):
    """Every identifier occurrence, with the prose around it."""
    out = []
    for root in roots:
        if os.path.isfile(root):
            walk = [(os.path.dirname(root) or ".", [], [os.path.basename(root)])]
        else:
            walk = os.walk(root)
        for dirpath, dirnames, filenames in walk:
            dirnames[:] = [d for d in dirnames if d not in SKIP_DIRS]
            if any(os.sep + s in dirpath for s in SKIP_DIRS):
                continue
            for name in sorted(filenames):
                if not name.endswith((".md", ".cs")):
                    continue
                path = os.path.join(dirpath, name)
                try:
                    lines = open(path, encoding="utf-8", errors="replace").read().split("\n")
                except OSError:
                    continue
                for i, line in enumerate(lines):
                    for match in ID_RE.finditer(line):
                        raw = match.group(1).rstrip(TRAILING)
                        # A markdown link's closing paren can still cling to
                        # an old-style DOI; balance it.
                        while raw.count("(") < raw.count(")"):
                            raw = raw[: raw.rfind(")")]
                        window = " ".join(lines[max(0, i - 3): i + 4])
                        out.append(
                            {
                                "file": os.path.relpath(path),
                                "line": i + 1,
                                "id": raw,
                                "window": re.sub(r"\s+", " ", window),
                                "line_text": line.strip(),
                            }
                        )
    return out


def resolve_to_pmid(ids, verbose):
    """DOI -> PMID, batched through the id converter, then esearch for the rest."""
    mapping = {}
    dois = [i for i in ids if i.startswith("10.")]

    for start in range(0, len(dois), 150):
        chunk = dois[start: start + 150]
        raw = fetch(IDCONV + "?format=json&ids=" + urllib.parse.quote(",".join(chunk), safe=""))
        if raw and raw != "NOTFOUND":
            try:
                for rec in json.loads(raw).get("records", []):
                    if rec.get("doi") and rec.get("pmid"):
                        mapping[rec["doi"].lower()] = str(rec["pmid"])
            except ValueError:
                pass
        if verbose:
            print(f"  converter {min(start + 150, len(dois))}/{len(dois)}", file=sys.stderr)
        time.sleep(0.5)

    missing = [d for d in dois if d.lower() not in mapping]
    for n, doi in enumerate(missing, 1):
        raw = fetch(
            EUTILS + "esearch.fcgi?db=pubmed&retmode=json&term="
            + urllib.parse.quote(doi + "[doi]", safe="")
        )
        if raw:
            try:
                hits = json.loads(raw)["esearchresult"].get("idlist", [])
                if hits:
                    mapping[doi.lower()] = hits[0]
            except (ValueError, KeyError):
                pass
        if verbose and n % 40 == 0:
            print(f"  esearch {n}/{len(missing)}", file=sys.stderr)
        time.sleep(0.36)

    for raw_id in ids:
        if raw_id.upper().startswith("PMID"):
            digits = re.sub(r"\D", "", raw_id)
            if digits:
                mapping[raw_id] = digits
    return mapping


def fetch_metadata(pmids, verbose):
    meta = {}
    pmids = sorted(set(pmids))
    for start in range(0, len(pmids), 180):
        chunk = pmids[start: start + 180]
        raw = fetch(
            EUTILS + "esummary.fcgi",
            data=urllib.parse.urlencode(
                {"db": "pubmed", "retmode": "json", "id": ",".join(chunk)}
            ),
        )
        if not raw:
            continue
        try:
            result = json.loads(raw).get("result", {})
        except ValueError:
            continue
        for pmid in chunk:
            rec = result.get(pmid)
            if not isinstance(rec, dict):
                continue
            authors = [a["name"] for a in (rec.get("authors") or []) if a.get("name")]
            meta[pmid] = {
                "title": rec.get("title", ""),
                "authors": authors,
                "date": rec.get("pubdate", ""),
                "journal": rec.get("source", ""),
            }
        if verbose:
            print(f"  metadata {min(start + 180, len(pmids))}/{len(pmids)}", file=sys.stderr)
        time.sleep(0.5)
    return meta


def crossref(doi):
    raw = fetch(CROSSREF + urllib.parse.quote(doi, safe=""))
    if raw == "NOTFOUND":
        return {"found": False}
    if not raw:
        return {"found": None}
    try:
        msg = json.loads(raw)["message"]
    except (ValueError, KeyError):
        return {"found": None}
    issued = (msg.get("issued", {}).get("date-parts") or [[None]])[0]
    return {
        "found": True,
        "title": (msg.get("title") or [""])[0],
        "authors": [a.get("family", "") for a in (msg.get("author") or [])],
        "year": issued[0] if issued else None,
        "journal": (msg.get("container-title") or [""])[0],
        "type": msg.get("type", ""),
    }


def corroborate(window, authors, title, year):
    low = window.lower()
    surnames = [a.split()[0].lower() for a in authors if a.split()]
    # keep 2-letter surnames: Gu, Yu, Lim, Kuo are real and were a false-
    # positive source when filtered out by length
    surnames = [s for s in surnames if len(s) >= 2]
    compound = [" ".join(a.split()[:2]).lower() for a in authors if len(a.split()) > 2]
    author_hit = any(s in low for s in surnames + compound)
    words = {w for w in re.findall(r"[a-z]{6,}", (title or "").lower()) if w not in STOP}
    title_hits = sum(1 for w in words if w in low)
    year_hit = bool(year) and str(year) in window
    return author_hit, title_hits, year_hit


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("roots", nargs="*", default=["."])
    ap.add_argument("--json", dest="json_out")
    ap.add_argument("-q", "--quiet", action="store_true")
    args = ap.parse_args()
    verbose = not args.quiet

    occurrences = harvest(args.roots or ["."])
    by_id = collections.OrderedDict()
    for occ in occurrences:
        by_id.setdefault(occ["id"], []).append(occ)
    if verbose:
        print(f"{len(occurrences)} occurrences, {len(by_id)} unique identifiers",
              file=sys.stderr)

    pmid_of = resolve_to_pmid(list(by_id), verbose)
    meta = fetch_metadata(list(pmid_of.values()), verbose)

    report = []
    for ident, occs in by_id.items():
        pmid = pmid_of.get(ident) or pmid_of.get(ident.lower())
        rec = meta.get(pmid) if pmid else None
        entry = {
            "id": ident,
            "pmid": pmid,
            "locations": [f"{o['file']}:{o['line']}" for o in occs],
        }

        if not rec:
            if ident.startswith("10."):
                cr = crossref(ident)
                time.sleep(0.25)
                if cr.get("found") is False:
                    entry["status"] = "DEAD"
                    entry["line_text"] = occs[0]["line_text"][:200]
                    report.append(entry)
                    continue
                if cr.get("found"):
                    joined = " ".join(o["window"] for o in occs)
                    ah, th, _ = corroborate(joined, cr["authors"], cr["title"], cr["year"])
                    entry["status"] = "NO_RECORD" if (ah or th >= 2) else "SUSPECT"
                    entry["actual"] = {
                        "first": (cr["authors"] or [""])[0],
                        "date": str(cr.get("year")),
                        "journal": cr.get("journal", ""),
                        "title": cr.get("title", ""),
                        "source": "crossref",
                    }
                    report.append(entry)
                    continue
            entry["status"] = "DEAD"
            entry["line_text"] = occs[0]["line_text"][:200]
            report.append(entry)
            continue

        year = re.search(r"(19|20)\d{2}", rec["date"])
        year = int(year.group(0)) if year else None
        best = None
        for occ in occs:
            ah, th, yh = corroborate(occ["window"], rec["authors"], rec["title"], year)
            cand = {"author_hit": ah, "title_hits": th, "year_hit": yh,
                    "loc": f"{occ['file']}:{occ['line']}",
                    "line_text": occ["line_text"][:200]}
            if best is None or (ah, th >= 2, yh).count(True) > (
                best["author_hit"], best["title_hits"] >= 2, best["year_hit"]
            ).count(True):
                best = cand

        entry["actual"] = {
            "first": (rec["authors"] or [""])[0],
            "date": rec["date"],
            "journal": rec["journal"],
            "title": rec["title"],
            "source": "pubmed",
        }
        entry["evidence"] = best
        if best["author_hit"] or best["title_hits"] >= 2:
            entry["status"] = "CORROBORATED" if (best["year_hit"] or not year) else "YEAR_OFF"
        else:
            entry["status"] = "SUSPECT"
        report.append(entry)

    counts = collections.Counter(e["status"] for e in report)
    print()
    for status in ("CORROBORATED", "NO_RECORD", "YEAR_OFF", "SUSPECT", "DEAD"):
        if counts.get(status):
            print(f"{status:14} {counts[status]}")

    for status in ("SUSPECT", "DEAD"):
        bad = [e for e in report if e["status"] == status]
        if not bad:
            continue
        print(f"\n{'=' * 70}\n{status}  ({len(bad)})\n{'=' * 70}")
        for e in bad:
            print(f"\n  {e['id']}")
            print(f"      at {', '.join(e['locations'][:4])}")
            if e.get("actual"):
                a = e["actual"]
                print(f"      resolves to: {a['first']} | {a['date']} | {a['journal']}")
                print(f"                   {a['title'][:95]}")
            if e.get("evidence"):
                print(f"      prose says : {e['evidence']['line_text'][:150]}")
            elif e.get("line_text"):
                print(f"      prose says : {e['line_text'][:150]}")

    if args.json_out:
        json.dump(report, open(args.json_out, "w"), indent=1)
        print(f"\nfull report -> {args.json_out}")

    return 1 if (counts.get("SUSPECT") or counts.get("DEAD")) else 0


if __name__ == "__main__":
    sys.exit(main())
