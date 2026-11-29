"""Path-state sheet, icon-size study, approach B, and the new-primitive sheet."""
from PIL import Image, ImageDraw
import itd_shapes as S
import recipes as R
import uikit as U
import make_panel as P

CREAM = R.CARD
DESK = R.DESK


def _sheet(w, h, title):
    img = Image.new("RGBA", (w, h), DESK)
    d = ImageDraw.Draw(img)
    U.draw_text(d, (18, 14), title, "k", 12, (236, 226, 214), tracking=0.7)
    return img, d


# ---------------------------------------------------------------- 1. path
def path_states():
    demos = [("Neutrophil", 0, "cap 4"), ("Macrophage", 0, "cap 3"),
             ("DendriticCell", 2, "cap 2"), ("CytotoxicT", 2, "cap 1")]
    cw, Z = 150, 4
    img, d = _sheet(18 * 2 + cw * len(demos), 300,
                    "HOW A PATH READS  ·  LEVEL 0 → CAP  ·  1:1 above, 4× below")
    for ci, (kind, idx, capstr) in enumerate(demos):
        row = R.ROWS[kind][idx]
        x = 18 + ci * cw
        d.text((x, 44), row["name"][:22], font=U.font("b", 12), fill=(240, 232, 222))
        d.text((x, 60), f"{capstr}", font=U.font("r", 10), fill=(140, 128, 134))
        for lv in range(row["cap"] + 1):
            y = 78 + lv * 48
            # true size on the real card colour
            U.rr(d, (x - 4, y - 4, x + 44 + 46, y + 44 + 3), 6, fill=CREAM)
            ic = U.upgrade_icon(row, 44, level=lv, cap=row["cap"], dim_unbought=True)
            img.alpha_composite(ic, (x, y))
            U.path_bar(img, x, y + 47, row["cap"], lv)
            big = ic.resize((44 * 1, 44 * 1), Image.NEAREST)
            img.alpha_composite(big, (x + 52, y))
            lab = "level 0 — not bought" if lv == 0 else (
                "MAX" if lv == row["cap"] else f"level {lv}")
            d.text((x + 100, y + 16), lab, font=U.font("r", 10),
                   fill=(180, 170, 174))
    return img


def path_states_zoom():
    row = R.ROWS["Neutrophil"][0]
    Z = 5
    img, d = _sheet(18 * 2 + 5 * (44 * Z + 16), 44 * Z + 110,
                    "PATH STATES, 5×  ·  CONTROLLED DEGRANULATION (cap 4)")
    for lv in range(5):
        x = 18 + lv * (44 * Z + 16)
        ic = U.upgrade_icon(row, 44, level=lv, cap=4, dim_unbought=True)
        img.alpha_composite(ic.resize((44 * Z, 44 * Z), Image.NEAREST), (x, 44))
        bar = Image.new("RGBA", (44, 10), (0, 0, 0, 0))
        U.path_bar(bar, 0, 0, 4, lv)
        img.alpha_composite(bar.resize((44 * Z, 10 * Z), Image.NEAREST),
                            (x, 44 + 44 * Z + 6))
        d.text((x, 44 + 44 * Z + 6 + 10 * Z + 8),
               "not bought" if lv == 0 else ("MAX" if lv == 4 else f"level {lv}"),
               font=U.font("b", 12), fill=(236, 226, 214))
    return img


# ---------------------------------------------------------------- 2. size
def size_study():
    rows = [("Macrophage", 0), ("NaturalKiller", 1), ("PlasmaCell", 0),
            ("GammaDeltaT", 1), ("HelperT", 3)]
    sizes = [28, 32, 40, 44, 56]
    img, d = _sheet(18 * 2 + 90 + sum(s + 22 for s in sizes), 90 + len(rows) * 66,
                    "ICON SIZE STUDY  ·  TRUE PIXELS  ·  44 px IS THE PROPOSAL")
    x0 = 18 + 90
    for i, s in enumerate(sizes):
        x = x0 + sum(sz + 22 for sz in sizes[:i])
        d.text((x, 44), f"{s} px", font=U.font("b", 12),
               fill=(255, 199, 56) if s == 44 else (200, 190, 194))
        d.text((x, 60), {28: "pip row", 32: "tight", 40: "", 44: "proposed",
                         56: "shop tile"}[s], font=U.font("r", 9), fill=(130, 120, 126))
    for ri, (kind, idx) in enumerate(rows):
        row = R.ROWS[kind][idx]
        y = 86 + ri * 66
        d.text((18, y + 18), row["name"][:14], font=U.font("r", 11), fill=(220, 212, 216))
        for i, s in enumerate(sizes):
            x = x0 + sum(sz + 22 for sz in sizes[:i])
            U.rr(d, (x - 5, y - 5, x + s + 4, y + s + 4), 6, fill=CREAM)
            img.alpha_composite(U.upgrade_icon(row, s, 1, row["cap"]), (x, y))
    return img


# ---------------------------------------------------------------- 3. new prims
def primitives():
    names = list(S._SPRITES)
    new = list(S.NEW_PRIMITIVES)
    old = [n for n in names if n not in new]
    img, d = _sheet(18 * 2 + 3 * 230, 330,
                    "PRIMITIVES  ·  gold = the 3 PROPOSED additions  ·  64 px source, shown 1:1 and at 44")
    for i, n in enumerate(new):
        x = 18 + i * 230
        d.text((x, 44), n, font=U.font("k", 13), fill=(255, 199, 56))
        xx = x
        for sz in (64, 44, 24):
            U.rr(d, (xx - 4, 66 - 4, xx + sz + 3, 66 + sz + 3), 6, fill=CREAM)
            sp = S._tint(S.sprite(n).resize((sz, sz), Image.LANCZOS), R.INK)
            img.alpha_composite(sp, (xx, 66))
            d.text((xx, 66 + 70), f"{sz}", font=U.font("r", 10), fill=(150, 140, 144))
            xx += sz + 14
        # 4x inspection
        sp = S._tint(S.sprite(n).resize((44, 44), Image.LANCZOS), R.INK)
        U.rr(d, (x - 4, 166, x + 44 * 3 + 3, 166 + 44 * 3 + 7), 6, fill=CREAM)
        img.alpha_composite(sp.resize((44 * 3, 44 * 3), Image.NEAREST), (x, 170))
    return img


# ---------------------------------------------------------------- 4. approach B
def approach_b():
    """Before -> after diptych in the gutter: 2 x 32 px + a 8 px arrow."""
    kind = "Macrophage"
    rows = R.ROWS[kind]
    GUT = 76
    TW = P.CONTENT - GUT - 10
    H = 0
    heights = []
    for row in rows:
        h = round(13 * U.LINE) + U.para_h(row["effect"], "r", 11, TW) + U.P_S if False else 0
        h = (round(13 * U.LINE) + U.para_h(row["effect"], "r", 11, TW) + 4
             + U.para_h(row["mech"], "r", 11, TW - 9) + 4 + 29 + 4)
        h = max(h, 32 + 3 + 8 + 4)
        heights.append(h)
    H = (2 * P.BORDER + 3 + 2 * P.PAD + 26 + 2 * P.S + 48
         + 2 * P.S + 2 + 2 * P.S + sum(heights) + 2 * (2 * P.S + 2 + 2 * P.S))
    img = Image.new("RGBA", (P.W, H), (0, 0, 0, 0))
    d = U.card(img, 0, 0, P.W, H, P.PAD)
    x = P.BORDER + P.PAD + 2
    y = P.BORDER + P.PAD
    U.draw_text(d, (x, y + 1), "PROGENITOR NICHE · SLOT 2", "k", 12, R.INKDIM, 0.72)
    y += 26 + 2 * P.S
    U.portrait(img, R.KIND_SPRITE[kind], R.KIND_COLOR[kind], x, y, 48)
    d.text((x + 60, y + 7), R.DISPLAY[kind], font=U.font("k", 17), fill=R.INK)
    d.text((x + 60, y + 30), "3 / 5 cells fielded  ·  niche level 2",
           font=U.font("b", 11), fill=R.INKDIM)
    y += 48

    def divider(y):
        y += 2 * P.S
        d.rectangle((x, y, x + P.CONTENT - 1, y + 1), fill=(216, 209, 196))
        return y + 2 + 2 * P.S
    y = divider(y)
    for i, row in enumerate(rows):
        if i:
            y = divider(y)
        y0 = y
        before = U.upgrade_icon(row, 32, level=0, cap=row["cap"], dim_unbought=True)
        after = U.upgrade_icon(row, 32, level=row["cap"], cap=row["cap"])
        img.alpha_composite(before, (x, y))
        d.polygon([(x + 35, y + 12), (x + 35, y + 20), (x + 41, y + 16)], fill=R.INKDIM)
        img.alpha_composite(after, (x + 44, y))
        U.path_bar(img, x, y + 35, row["cap"], 1, width=76)
        tx = x + GUT + 10
        d.text((tx, y), row["name"], font=U.font("b", 13), fill=R.INK)
        y += round(13 * U.LINE)
        y = U.para(d, tx, y, row["effect"], "r", 11, R.INKDIM, TW) + 4
        my = y
        y = U.para(d, tx + 9, y, row["mech"], "r", 11, R.ACCENTLIP, TW - 9)
        d.rectangle((tx, my, tx + 2, y - 3), fill=R.ACCENT)
        y += 4
        bw = U.text_w("BUY", "k", 13) + 28
        U.buy_button(img, int(x + P.CONTENT - bw), y, "BUY", True)
        U.chip(img, int(x + P.CONTENT - bw - 8 - 56), y + 4,
               int(row["price"] * 1.35), True, minw=56)
        y += 29 + 4
        y = max(y, y0 + 32 + 3 + 8 + 4)
    out, dd = _sheet(P.W + 36, H + 60, "B — BEFORE → AFTER DIPTYCH (2 × 32 px)")
    out.alpha_composite(img, (18, 44))
    return out


U.P_S = 4
if __name__ == "__main__":
    path_states().save("path_levels.png")
    path_states_zoom().save("path_levels_zoom5x.png")
    size_study().save("icon_size_study.png")
    primitives().save("new_primitives.png")
    approach_b().save("approach_b.png")
    print("extras written")
