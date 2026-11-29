#!/usr/bin/env python3
"""Mockups for the bolus-cargo cosmetic pass (docs/ART_DIRECTION.md Daylight).

Every colour is read off game/Assets/Scripts/Rendering/Palette.cs.
Geometry follows BoardConfig: lumen is the RIGHT-hand band, wall on its LEFT
edge, flow top -> bottom, coarse cell = 7 * 0.16 world units.

Run:  python3 -I mock.py
"""
import math, os, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont

OUT = os.path.dirname(os.path.abspath(__file__))
FONT_DIR = "/home/lukew/Projects/Biotech/ImmunologyTowerDefense/game/Assets/Resources/Fonts"


def font(sz, weight="Bold"):
    try:
        return ImageFont.truetype(f"{FONT_DIR}/Nunito-{weight}.ttf", sz)
    except Exception:
        return ImageFont.load_default()


# ---------------------------------------------------------------- Palette.cs
P = dict(
    CameraClear=(0.18, 0.13, 0.17),
    HostHealthy=(0.99, 0.86, 0.82),
    TissueUnderlay=(0.93, 0.70, 0.70),
    Chyme=(0.80, 0.91, 0.95),
    Mucus=(1.00, 1.00, 1.00),
    MucusSlough=(1.00, 1.00, 1.00),
    FlowMote=(0.55, 0.74, 0.82),
    Villus=(1.00, 0.62, 0.57),
    VillusBack=(0.98, 0.78, 0.75),
    GutWallQuiet=(0.98, 0.68, 0.60),
    FoodBolus=(0.64, 0.44, 0.20),
    Bacterium=(0.36, 0.76, 0.12),
    Virion=(0.58, 0.20, 0.92),
    Vibrio=(0.22, 0.78, 0.38),
    Ink=(0.20, 0.12, 0.16),
    Card=(0.99, 0.96, 0.90),
)
STROKE_VALUE = 0.18  # SpriteShapes.OuterStroke default


def rgb(c, mul=1.0):
    return tuple(max(0, min(255, int(255 * v * mul))) for v in c)


# ------------------------------------------------------------------ canvas
class Scene:
    """A lumen window. x grows away from the wall (into the channel),
    y grows downstream."""

    def __init__(self, cells_w, cells_h, cell_px, ss=3, bg=None):
        self.cw, self.ch, self.cell, self.ss = cells_w, cells_h, cell_px, ss
        self.w = int(cells_w * cell_px)
        self.h = int(cells_h * cell_px)
        self.img = Image.new("RGBA", (self.w * ss, self.h * ss),
                             rgb(bg or P["CameraClear"]) + (255,))

    # cells -> supersampled px
    def X(self, cx):
        return cx * self.cell * self.ss

    def Y(self, cy):
        return cy * self.cell * self.ss

    def U(self, c):  # a length in cells
        return c * self.cell * self.ss

    def newmask(self):
        return Image.new("L", self.img.size, 0)

    def stamp(self, mask, tint, stroke_cells=0.0, alpha=1.0,
              stroke_value=STROKE_VALUE):
        """SpriteShapes semantics: white shape in alpha, tinted on draw, with
        OuterStroke baked at `stroke_value` so the line is the tint's own
        dark shade."""
        if stroke_cells > 0:
            n = max(1, int(round(self.U(stroke_cells))))
            bb = mask.getbbox()
            if bb is not None:
                pad = n + 2
                box = (max(0, bb[0] - pad), max(0, bb[1] - pad),
                       min(mask.width, bb[2] + pad), min(mask.height, bb[3] + pad))
                sub = mask.crop(box)
                for _ in range(n):
                    sub = sub.filter(ImageFilter.MaxFilter(3))
                outer = Image.new("L", mask.size, 0)
                outer.paste(sub, box)
                lay = Image.new("RGBA", self.img.size, rgb(tint, stroke_value) + (0,))
                lay.putalpha(outer.point(lambda v: int(v * alpha)))
                self.img.alpha_composite(lay)
        lay = Image.new("RGBA", self.img.size, rgb(tint) + (0,))
        lay.putalpha(mask.point(lambda v: int(v * alpha)))
        self.img.alpha_composite(lay)

    def finish(self):
        return self.img.resize((self.w, self.h), Image.LANCZOS)


def disc(d, x, y, r, v=255):
    d.ellipse([x - r, y - r, x + r, y + r], fill=v)


def capsule(d, x0, y0, x1, y1, r, v=255):
    d.line([x0, y0, x1, y1], fill=v, width=int(2 * r))
    disc(d, x0, y0, r, v)
    disc(d, x1, y1, r, v)


def lobed(d, cx, cy, baseR, lobes, depth, phase, v=255):
    pts = []
    for i in range(180):
        a = i / 180 * 2 * math.pi
        rr = baseR * (1 + depth * math.sin(lobes * a + phase))
        pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a)))
    d.polygon(pts, fill=v)


# ------------------------------------------------------------- scene pieces
def draw_ground(S, wall_x=1.0, tissue_cells=1.0):
    """wall_x = x (cells) of the tissue|lumen seam."""
    d = ImageDraw.Draw(S.img)
    # tissue side
    d.rectangle([0, 0, S.X(wall_x), S.Y(S.ch)], fill=rgb(P["TissueUnderlay"]) + (255,))
    for r in range(int(math.ceil(S.ch)) + 1):
        for c in range(int(math.ceil(wall_x)) + 1):
            m = S.newmask()
            dm = ImageDraw.Draw(m)
            x0, y0 = S.X(c - 1), S.Y(r)
            dm.rounded_rectangle([x0 + S.U(0.03), y0 + S.U(0.03),
                                  x0 + S.U(0.97), y0 + S.U(0.97)],
                                 radius=S.U(0.16), fill=255)
            S.stamp(m, P["HostHealthy"], 0.0)
    # lumen chyme
    d = ImageDraw.Draw(S.img)
    d.rectangle([S.X(wall_x), 0, S.X(S.cw), S.Y(S.ch)], fill=rgb(P["Chyme"]) + (255,))
    # gut wall bar on the seam
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    dm.rectangle([S.X(wall_x - 0.11), 0, S.X(wall_x + 0.11), S.Y(S.ch)], fill=255)
    S.stamp(m, P["GutWallQuiet"], 0.0)


def draw_villi(S, wall_x, seed=7, patch=None):
    rnd = random.Random(seed)
    H, W, SP = 1.05, 0.72, 0.55
    # back row first (order 0), then front (1)
    for row, (tint, hmul, stroke) in enumerate(
            [(P["VillusBack"], 0.8, 0.028), (P["Villus"], 1.0, 0.035)]):
        off = 0.0 if row == 0 else 0.5
        n = int(math.ceil(S.ch / SP))
        for i in range(n + 1):
            cy = (i + off) * SP
            if patch and patch[0] <= cy <= patch[1]:
                continue
            h = H * hmul * rnd.uniform(0.84, 1.14)
            w = W * (0.95 if row == 0 else 1.0)
            sway = math.radians(rnd.uniform(-5, 5))
            m = S.newmask()
            dm = ImageDraw.Draw(m)
            bx, by = S.X(wall_x), S.Y(cy)
            tx = bx + S.U(h) * math.cos(sway)
            ty = by + S.U(h) * math.sin(sway)
            capsule(dm, bx, by, tx, ty, S.U(w * 0.5))
            S.stamp(m, tint, stroke, alpha=1.0 if row else 0.95)
            # lit epithelial rim / darker core: an interior shade
            m2 = S.newmask()
            dm2 = ImageDraw.Draw(m2)
            capsule(dm2, bx + S.U(0.10), by, tx - S.U(0.10), ty,
                    S.U(w * 0.5) - S.U(0.13))
            S.stamp(m2, tint, 0.0, alpha=0.55)


def draw_mucus(S, wall_x, depth=1.6, a=0.35):
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    steps = 40
    for i in range(steps):
        t = i / (steps - 1)
        x = S.X(wall_x) + S.U(depth) * t
        v = int(255 * (1 - t) ** 1.4)
        dm.rectangle([x, 0, x + S.U(depth) / steps + 2, S.Y(S.ch)], fill=v)
    S.stamp(m, P["Mucus"], 0.0, alpha=a)


def draw_motes(S, wall_x, seed=3, n=14):
    rnd = random.Random(seed)
    for _ in range(n):
        cx = rnd.uniform(wall_x + 0.3, S.cw - 0.2)
        cy = rnd.uniform(0, S.ch)
        r = rnd.uniform(0.07, 0.13)
        m = S.newmask()
        dm = ImageDraw.Draw(m)
        lobed(dm, S.X(cx), S.Y(cy), S.U(r), 3, 0.30, rnd.uniform(0, 6))
        S.stamp(m, P["FlowMote"], 0.0, alpha=0.7)


# ------------------------------------------------------------------ agents
def bacterium(S, cx, cy, ang=0.0, size=0.67, tint=None, alpha=1.0, stroke=0.063):
    """SpriteShapes.LargeBacterium: a chunky 2:1 bean."""
    tint = tint or P["Bacterium"]
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    L = S.U(size) * (26.0 / 64.0)
    r = S.U(size) * (13.0 / 64.0)
    dx, dy = math.cos(ang) * L, math.sin(ang) * L
    capsule(dm, S.X(cx) - dx, S.Y(cy) - dy, S.X(cx) + dx, S.Y(cy) + dy, r)
    S.stamp(m, tint, stroke * size / 0.67, alpha=alpha)
    m2 = S.newmask()
    dm2 = ImageDraw.Draw(m2)
    disc(dm2, S.X(cx) - dx * 0.3, S.Y(cy) - dy * 0.3 - r * 0.3, r * 0.55)
    S.stamp(m2, tuple(min(1.0, c * 1.35) for c in tint), 0.0, alpha=0.75 * alpha)


def virion(S, cx, cy, size=0.67, tint=None, alpha=1.0, stroke=0.063, phase=0.2):
    """SpriteShapes.Virion: a knobbed corona ball."""
    tint = tint or P["Virion"]
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    u = S.U(size) / 64.0
    disc(dm, S.X(cx), S.Y(cy), 15 * u)
    for i in range(8):
        a = i * math.pi / 4 + phase
        ex, ey = S.X(cx) + math.cos(a) * 22 * u, S.Y(cy) + math.sin(a) * 22 * u
        capsule(dm, S.X(cx), S.Y(cy), ex, ey, 2.2 * u)
        disc(dm, ex, ey, 4.5 * u)
    S.stamp(m, tint, stroke * size / 0.67, alpha=alpha)


def bolus(S, cx, cy, size=1.4, roll=0.0, speckle=None, scoured=0.0, rim_flash=0.0,
          wallward=-1.0):
    """SpriteShapes.FoodBolus, lumpy + opaque, value flecks."""
    u = S.U(size) / 64.0
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    X, Y = S.X(cx), S.Y(cy)

    def rot(px, py):
        c, s = math.cos(roll), math.sin(roll)
        return X + (px * c - py * s), Y + (px * s + py * c)

    lobed(dm, X, Y, 23 * u, 5, 0.07, 0.9 + roll)
    for (ox, oy, rr) in [(-9, 8, 15), (10, 5, 14), (2, -11, 15)]:
        px, py = rot(ox * u, oy * u)
        disc(dm, px, py, rr * u)
    S.stamp(m, P["FoodBolus"], 0.078 * size / 1.4)
    # grubby value flecks
    rnd = random.Random(4242)
    for _ in range(60):
        a, rr = rnd.uniform(0, 6.3), rnd.uniform(0, 21) * u
        px, py = rot(math.cos(a) * rr, math.sin(a) * rr)
        m2 = S.newmask()
        ImageDraw.Draw(m2).ellipse(
            [px - 2.2 * u, py - 2.2 * u, px + 2.2 * u, py + 2.2 * u], fill=255)
        m2 = Image.composite(m2, Image.new("L", m2.size, 0), m)
        S.stamp(m2, P["FoodBolus"], 0.0, alpha=0.55)
        # darken: re-stamp the fleck at 0.72 value
        lay = Image.new("RGBA", S.img.size, rgb(P["FoodBolus"], 0.72) + (0,))
        lay.putalpha(m2.point(lambda v: int(v * 0.8)))
        S.img.alpha_composite(lay)
    if speckle:  # OPTION B: cargo carried as flecks in the mass
        tint, frac = speckle
        rnd = random.Random(99)
        kept = int(26 * frac)
        for i in range(kept):
            a = i * 2.399 + roll
            rr = (3 + 17 * ((i * 0.37) % 1.0)) * u
            px, py = rot(math.cos(a) * rr, math.sin(a) * rr)
            m2 = S.newmask()
            ImageDraw.Draw(m2).ellipse(
                [px - 3.1 * u, py - 3.1 * u, px + 3.1 * u, py + 3.1 * u], fill=255)
            m2 = Image.composite(m2, Image.new("L", m2.size, 0), m)
            S.stamp(m2, tint, 0.0, alpha=0.92)
    if rim_flash > 0:  # the wall-facing rim lights up as it sheds
        m2 = S.newmask()
        dm2 = ImageDraw.Draw(m2)
        a0 = 90 if wallward < 0 else -90
        dm2.pieslice([X - 24 * u, Y - 24 * u, X + 24 * u, Y + 24 * u],
                     a0 + 60, a0 + 300, fill=255)
        m2 = Image.composite(m2, Image.new("L", m2.size, 0),
                             m.filter(ImageFilter.GaussianBlur(S.U(0.02))))
        S.stamp(m2, P["MucusSlough"], 0.0, alpha=0.55 * rim_flash)
    return m


def clump(S, cx, cy, tint, size=0.40, alpha=1.0, spread=1.0, stroke=0.034):
    """A cargo clump: 3 overlapping dots. SMALLER than a real pathogen and
    thinly stroked, so it never reads as an agent in its own right."""
    u = S.U(size) / 64.0
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    for (ox, oy, r) in [(-8, 5, 12), (8, 7, 10), (1, -9, 11)]:
        dm.ellipse([S.X(cx) + (ox * spread - r) * u, S.Y(cy) + (oy * spread - r) * u,
                    S.X(cx) + (ox * spread + r) * u, S.Y(cy) + (oy * spread + r) * u],
                   fill=255)
    S.stamp(m, tint, stroke, alpha=alpha)


def smear(S, cx, cy, r_cells, alpha):
    """The pooled white puff: BirthPuff through the DegranulationFlash pool."""
    m = S.newmask()
    dm = ImageDraw.Draw(m)
    steps = 18
    for i in range(steps):
        t = i / (steps - 1)
        rr = S.U(r_cells) * (0.35 + 0.65 * t)
        dm.ellipse([S.X(cx) - rr, S.Y(cy) - rr, S.X(cx) + rr, S.Y(cy) + rr],
                   outline=int(255 * (1 - t) ** 1.2), width=int(S.U(0.05)) + 1)
    S.stamp(m, P["MucusSlough"], 0.0, alpha=alpha)


# -------------------------------------------------------------- the frames
WALL = 1.0            # seam at x = 1.0 cells
BOLUS_X = WALL + 1.5  # axis NearWall+1 -> centre 1.5 cells off the wall
SPAWN_X = WALL + 0.5  # axis NearWall+0..1
SPECIES = P["Vibrio"]  # a green-family named organism; the round's own colour

# t, label, cargo remaining, lift, detach offset, puff radius, puff alpha,
# pathogen alpha, pathogen scale
TIMELINE = [
    ("RIDE   t -1.20 s", 4, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0),
    ("WIND-UP   t -0.25 s", 4, 1.0, 0.0, 0.0, 0.0, 0.0, 0.0),
    ("DETACH   t +0.10 s", 3, 0.0, 0.45, 0.45, 0.60, 0.33, 0.62),
    ("PUFF   t +0.35 s", 3, 0.0, 1.00, 1.05, 0.28, 0.92, 1.05),
]


def frame(option, idx, cell_px, cells_w=5.6, cells_h=5.4, seed=11):
    label, cargo, lift, det, pr, pa, ag_a, ag_s = TIMELINE[idx]
    S = Scene(cells_w, cells_h, cell_px, ss=3)
    draw_ground(S, WALL)
    draw_villi(S, WALL, seed=seed)
    draw_mucus(S, WALL)
    draw_motes(S, WALL, seed=seed + 1, n=12)

    by = 2.4
    roll = 0.5 + idx * 0.22

    # three organisms already adhered further upstream, for context
    bacterium(S, WALL + 0.45, 0.55, ang=0.7, tint=SPECIES)
    bacterium(S, WALL + 0.30, 1.25, ang=-0.4, tint=SPECIES)

    if option == "B":
        bolus(S, BOLUS_X, by, roll=roll, speckle=(SPECIES, cargo / 4.0),
              rim_flash=(1.0 if idx == 2 else (0.5 if idx == 3 else 0.0)))
    else:
        bolus(S, BOLUS_X, by, roll=roll,
              rim_flash=(0.8 if idx == 2 else (0.35 if idx == 3 else 0.0)))
    # NOTE the sorting: pathogens are order 20 and the bolus is 22, so an
    # arrival at axis NearWall+1 materialises UNDERNEATH the bolus today.
    # The spec lifts a fading arrival to order 23 for the 0.30 s of its
    # fade, which is what is drawn here.

    # --- the riders -------------------------------------------------------
    if option == "A":
        # on the silhouette, weighted to the wall-facing side
        seats = [(-0.50, -0.22), (-0.54, 0.20), (-0.24, 0.48), (0.26, -0.46)]
        for i in range(cargo):
            ox, oy = seats[i]
            a = math.atan2(oy, ox) + roll * 0.55
            rr = math.hypot(ox, oy)
            jx = BOLUS_X + math.cos(a) * rr
            jy = by + math.sin(a) * rr
            if i == 0 and lift > 0:
                jx -= 0.20 * lift
                smear(S, jx, jy, 0.34, 0.40 * lift)
                clump(S, jx, jy, SPECIES, size=0.40 * (1 + 0.30 * lift))
                continue
            clump(S, jx, jy, SPECIES, size=0.40)
    elif option == "C":
        # tumbling alongside, just off the mass, in the mucus
        for i in range(cargo):
            a = roll * 0.9 + i * 1.57
            rr = 0.92 + 0.07 * math.sin(roll * 2 + i)
            jx = BOLUS_X + math.cos(a) * rr
            jy = by + math.sin(a) * rr
            if i == 0 and lift > 0:
                jx -= 0.22 * lift
                smear(S, jx, jy, 0.34, 0.40 * lift)
                clump(S, jx, jy, SPECIES, size=0.40 * (1 + 0.30 * lift))
                continue
            clump(S, jx, jy, SPECIES, size=0.40)

    # --- the shed ---------------------------------------------------------
    if det > 0:
        sx = BOLUS_X - 0.75 - 0.55 * det
        sy = by + 0.18 * det
        if option != "B":
            clump(S, sx, sy, SPECIES, size=0.40 * (1 + 0.35 * det),
                  alpha=max(0.0, 1.0 - det * 0.95), spread=1 + 2.6 * det)
        if pa > 0:
            smear(S, sx - 0.05, sy, pr, pa)

    # --- the arrivals -----------------------------------------------------
    if ag_a > 0:
        for (px, py, ang) in [(SPAWN_X, by - 0.05, 0.25),
                              (SPAWN_X + 0.55, by + 0.60, 1.1),
                              (SPAWN_X - 0.1, by + 0.95, -0.6)]:
            bacterium(S, px, py, ang=ang, tint=SPECIES,
                      size=0.67 * min(1.0, ag_s), alpha=ag_a)
    return S.finish(), label


# ------------------------------------------------------------------ sheets
def label_bar(img, text, sub=None, h=34):
    out = Image.new("RGBA", (img.width, img.height + h), rgb(P["CameraClear"]) + (255,))
    out.paste(img, (0, h))
    d = ImageDraw.Draw(out)
    d.text((6, 6), text, font=font(17, "Black"), fill=rgb(P["Card"]) + (255,))
    if sub:
        d.text((6 + d.textlength(text, font=font(17, "Black")) + 12, 9), sub,
               font=font(14, "Regular"), fill=(170, 150, 155, 255))
    return out


def option_sheet(option, title, blurb, path):
    big = [frame(option, i, 72) for i in range(4)]
    small = [frame(option, i, 28) for i in range(4)]
    gap, pad, top = 14, 16, 72
    w = max(pad * 2 + sum(b[0].width for b in big) + gap * 3,
            pad * 2 + 4 * (small[0][0].width * 4 + 8 + gap + 10))
    hb = big[0][0].height
    hs = small[0][0].height
    h = top + hb + 30 + 26 + hs * 3 + 26 + pad
    sheet = Image.new("RGBA", (w, h), rgb(P["CameraClear"]) + (255,))
    d = ImageDraw.Draw(sheet)
    d.text((pad, 14), title, font=font(30, "Black"), fill=rgb(P["Card"]) + (255,))
    d.text((pad, 50), blurb, font=font(15, "Regular"), fill=(185, 165, 170, 255))

    x = pad
    for img, lab in big:
        sheet.paste(img, (x, top))
        d.text((x + 4, top + hb + 5), lab, font=font(15, "Bold"),
               fill=rgb(P["Card"]) + (255,))
        x += img.width + gap

    y2 = top + hb + 30
    d.text((pad, y2 + 4), "TRUE SCALE  -  28 px per coarse cell (the 100x40 board), shown x1 and x3 nearest",
           font=font(14, "Bold"), fill=(190, 170, 175, 255))
    x = pad
    for img, lab in small:
        big3 = img.resize((img.width * 3, img.height * 3), Image.NEAREST)
        sheet.paste(big3, (x, y2 + 26))
        sheet.paste(img, (x + big3.width + 8, y2 + 26))
        d.text((x + 2, y2 + 26 + big3.height + 3), lab, font=font(13, "Bold"),
               fill=(190, 170, 175, 255))
        x += big3.width + 8 + img.width + gap + 10
    sheet.convert("RGB").save(path)
    print("wrote", path)


# ------------------------------------------------------- worst-case frame
def worst_case(path, option="A"):
    cell = 34
    S = Scene(6.4, 10.6, cell, ss=3)
    draw_ground(S, WALL)
    draw_villi(S, WALL, seed=5, patch=(4.2, 6.3))
    # Peyer's dome over the villus-free stretch
    m = S.newmask()
    ImageDraw.Draw(m).pieslice(
        [S.X(WALL - 0.55), S.Y(3.9), S.X(WALL + 0.55), S.Y(6.6)], -90, 90, fill=255)
    S.stamp(m, (1.00, 0.70, 0.64), 0.03)
    draw_mucus(S, WALL)
    draw_motes(S, WALL, seed=9, n=30)

    rnd = random.Random(2026)
    # TWO boluses is impossible today (one per round) -- one bolus, 8 clumps,
    # two sheds in flight, and three bursts' worth already in the channel.
    by = 5.6
    roll = 1.1
    if option == "B":
        bolus(S, BOLUS_X, by, roll=roll, speckle=(SPECIES, 0.75), rim_flash=0.8)
    else:
        bolus(S, BOLUS_X, by, roll=roll, rim_flash=0.8)
        for i in range(8):
            a = roll * 0.6 + i * (2 * math.pi / 8)
            rr = 0.60 if i % 2 else 0.68
            clump(S, BOLUS_X + math.cos(a) * rr, by + math.sin(a) * rr,
                  SPECIES, size=0.40)
    # two sheds in flight
    for (dx, dy, det) in [(-0.95, 0.15, 0.4), (-1.15, 0.75, 0.85)]:
        if option != "B":
            clump(S, BOLUS_X + dx, by + dy, SPECIES,
                  size=0.40 * (1 + 0.35 * det), alpha=1 - det * 0.9,
                  spread=1 + 2.6 * det)
        smear(S, BOLUS_X + dx, by + dy, 0.5 + 0.5 * det, 0.5 * (1 - det * 0.6))
    # a wall pile + loose organisms from earlier bursts
    for i in range(22):
        px = WALL + rnd.uniform(0.12, 0.75)
        py = rnd.uniform(0.3, 4.9)
        bacterium(S, px, py, ang=rnd.uniform(0, 3.1), tint=SPECIES)
    for i in range(8):
        px = WALL + rnd.uniform(0.4, 2.4)
        py = rnd.uniform(6.8, 10.3)
        bacterium(S, px, py, ang=rnd.uniform(0, 3.1), tint=SPECIES)
    for i in range(4):
        virion(S, WALL + rnd.uniform(0.3, 2.0), rnd.uniform(0.4, 10.2))
    img = S.finish()

    pad = 16
    big = img.resize((img.width * 2, img.height * 2), Image.NEAREST)
    sheet = Image.new("RGBA", (max(760, pad * 3 + img.width + big.width), big.height + 86),
                      rgb(P["CameraClear"]) + (255,))
    d = ImageDraw.Draw(sheet)
    d.text((pad, 12), "WORST CASE  -  8 clumps aboard, 2 sheds in flight, 34 live organisms",
           font=font(22, "Black"), fill=rgb(P["Card"]) + (255,))
    d.text((pad, 42), "Option A riders, 34 px per coarse cell (true scale, left) and x2 nearest (right).",
           font=font(14, "Regular"), fill=(185, 165, 170, 255))
    sheet.paste(img, (pad, 72))
    sheet.paste(big, (pad * 2 + img.width, 72))
    sheet.convert("RGB").save(path)
    print("wrote", path)


# -------------------------------------------------------- side-by-side read
def compare(path):
    cell = 30
    cols = []
    for opt, name in [("A", "A  riding on top"),
                      ("B", "B  embedded in the mass"),
                      ("C", "C  tumbling alongside")]:
        strip = [frame(opt, i, cell)[0] for i in (0, 3)]
        col = Image.new("RGBA", (strip[0].width * 2 + 10,
                                 strip[0].height + 30), rgb(P["CameraClear"]) + (255,))
        col.paste(strip[0], (0, 30))
        col.paste(strip[1], (strip[0].width + 10, 30))
        ImageDraw.Draw(col).text((2, 6), name, font=font(16, "Black"),
                                 fill=rgb(P["Card"]) + (255,))
        cols.append(col)
    pad, gap = 16, 18
    w = pad * 2 + sum(c.width for c in cols) + gap * 2
    sheet = Image.new("RGBA", (w, cols[0].height + 78), rgb(P["CameraClear"]) + (255,))
    d = ImageDraw.Draw(sheet)
    d.text((pad, 12), "THE THREE OPTIONS AT TRUE SCALE  -  ride frame, then puff frame",
           font=font(24, "Black"), fill=rgb(P["Card"]) + (255,))
    d.text((pad, 44), "30 px per coarse cell. This is the only comparison that decides it: can you see the cargo without zooming?",
           font=font(14, "Regular"), fill=(185, 165, 170, 255))
    x = pad
    for c in cols:
        sheet.paste(c, (x, 70))
        x += c.width + gap
    sheet.convert("RGB").save(path)
    print("wrote", path)


if __name__ == "__main__":
    option_sheet("A", "OPTION A  -  riding on top",
                 "One clump per undelivered burst, seated on the bolus silhouette, weighted to the wall-facing side. The clump detaches, puffs, and the organisms fade in where it lands.",
                 f"{OUT}/option_A_riding_on_top.png")
    option_sheet("B", "OPTION B  -  embedded in the mass",
                 "No separate riders: the cargo is pathogen-coloured flecks inside the bolus, clipped to its silhouette. A shed thins the flecks, flashes the wall-facing rim and puffs.",
                 f"{OUT}/option_B_embedded.png")
    option_sheet("C", "OPTION C  -  tumbling alongside",
                 "Clumps orbit just off the mass in the mucus, carried along rather than stuck on. One peels out of the orbit per burst and dives at the wall.",
                 f"{OUT}/option_C_tumbling.png")
    compare(f"{OUT}/compare_true_scale.png")
    worst_case(f"{OUT}/worst_case.png")
