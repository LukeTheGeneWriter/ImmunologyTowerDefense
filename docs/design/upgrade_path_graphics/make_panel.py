"""The upgrade panel at TRUE panel pixels (400 px wide, the width
UpgradePanelView.cs sets), today's text-only version beside the proposal."""
from PIL import Image, ImageDraw
import recipes as R
import uikit as U

W = 400
PAD = 10           # UiTheme.Card(10): padT/B = 10, padL/R = 12
BORDER = 3
CONTENT = W - 2 * BORDER - 2 * (PAD + 2)      # 370
S = 4              # UiTheme.S

ICON = U.ICON_BOX  # 44
GUTTER = ICON + 10
TEXTW_A = CONTENT - GUTTER                    # 316
MECHW_A = TEXTW_A - 9                         # the 3 px rule + 6 px padding
MECHW_TXT = CONTENT - 9


def row_height(row, mode):
    tw = TEXTW_A if mode == "A" else CONTENT
    mw = MECHW_A if mode == "A" else MECHW_TXT
    h = round(13 * U.LINE)
    h += U.para_h(row["effect"], "r", 11, tw) + S
    h += U.para_h(row["mech"], "r", 11, mw) + S
    h += 29 + S
    if mode == "A":
        h = max(h, ICON + 3 + 8 + S)
    if mode == "C":
        h += 44 + S
    return h


def panel_height(kind, mode):
    rows = R.ROWS[kind]
    h = 2 * BORDER + 3 + 2 * PAD
    h += 26                      # head
    h += 2 * S + 48              # header
    h += 2 * S + 2 + 2 * S       # divider
    for i, row in enumerate(rows):
        if i:
            h += 2 * S + 2 + 2 * S
        h += row_height(row, mode)
    return h


def draw_panel(kind, mode="A", levels=None, balance=120, title="SLOT 2"):
    rows = R.ROWS[kind]
    levels = levels or [1 if r["cap"] > 1 else 0 for r in rows]
    H = panel_height(kind, mode)
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = U.card(img, 0, 0, W, H, PAD)
    x = BORDER + PAD + 2
    y = BORDER + PAD

    # ---- head
    U.draw_text(d, (x, y + 1), f"PROGENITOR NICHE · {title}", "k", 12,
                R.INKDIM, tracking=0.72)
    bx = W - BORDER - PAD - 2 - 26
    d.ellipse((bx, y, bx + 25, y + 25), fill=R.TILE, outline=R.INK, width=2)
    U.icon(img, "IconClose", R.INK, bx + 6, y + 6, 14)
    y += 26 + 2 * S

    # ---- header
    U.portrait(img, R.KIND_SPRITE[kind], R.KIND_COLOR[kind], x, y, 48)
    d.text((x + 48 + 3 * S, y + 7), R.DISPLAY[kind], font=U.font("k", 17), fill=R.INK)
    d.text((x + 48 + 3 * S, y + 30), "3 / 5 cells fielded  ·  niche level "
           + str(sum(levels)), font=U.font("b", 11), fill=R.INKDIM)
    y += 48

    def divider(y):
        y += 2 * S
        d.rectangle((x, y, x + CONTENT - 1, y + 1), fill=(216, 209, 196))
        return y + 2 + 2 * S

    y = divider(y)

    for i, row in enumerate(rows):
        if i:
            y = divider(y)
        y0 = y
        if mode == "A":
            ic = U.upgrade_icon(row, ICON, level=levels[i], cap=row["cap"],
                                dim_unbought=True)
            img.alpha_composite(ic, (x, y))
            U.path_bar(img, x, y + ICON + 3, row["cap"], levels[i])
            tx = x + GUTTER
            tw, mw = TEXTW_A, MECHW_A
        else:
            tx = x
            tw, mw = CONTENT, MECHW_TXT

        if mode == "C":
            band(img, d, tx, y, CONTENT, row, levels[i])
            y += 44 + S

        d.text((tx, y), row["name"], font=U.font("b", 13), fill=R.INK)
        y += round(13 * U.LINE)
        y = U.para(d, tx, y, row["effect"], "r", 11, R.INKDIM, tw) + S
        my = y
        y = U.para(d, tx + 9, y, row["mech"], "r", 11, R.ACCENTLIP, mw)
        d.rectangle((tx, my, tx + 2, y - 3), fill=R.ACCENT)
        y += S

        # control line, right-aligned
        maxed = levels[i] >= row["cap"]
        price = int(row["price"] * (1 + 0.35 * levels[i]))
        rx = x + CONTENT
        if maxed:
            w = U.text_w("MAX", "k", 13)
            d.text((rx - w, y + 7), "MAX", font=U.font("k", 13), fill=R.INKDIM)
        else:
            bw, bh = 0, 29
            bw = U.text_w("BUY", "k", 13) + 28
            U.buy_button(img, int(rx - bw), y, "BUY", balance >= price)
            cw = U.chip(img, int(rx - bw - 2 * S - 56), y + 4, price,
                        balance >= price, minw=56)
        if mode == "B":
            pass
        y += 29 + S
        if mode == "A":
            y = max(y, y0 + ICON + 3 + 8 + S)
    return img


def band(img, d, x, y, w, row, level):
    """Approach C: a full-width 'mechanism band' above the row text."""
    U.rr(d, (x, y, x + w - 1, y + 43), 8, fill=R.TILE, outline=R.INK, w=2)
    n = len(row["layers"])
    # lay the composition's own layers out left to right instead of stacked
    step = (w - 16) / max(n, 1)
    for i, lay in enumerate(row["layers"]):
        cell = Image.new("RGBA", (40, 40), (0, 0, 0, 0))
        import itd_shapes as S2
        S2.layer(cell, lay["s"], lay["c"], 40,
                 min(1.0, lay.get("scale", 1.0) * 1.7),
                 0, 0, lay.get("alpha", 1.0), lay.get("rotate", 0.0),
                 lay.get("flip", False),
                 None if lay.get("w") is None else 1.0,
                 None if lay.get("h") is None else lay.get("h") * 1.7)
        cx = int(x + 8 + step * i + (step - 40) / 2)
        img.alpha_composite(cell, (cx, y + 2))
        if i < n - 1:
            ax = int(x + 8 + step * (i + 1)) - 6
            d.polygon([(ax, y + 18), (ax, y + 26), (ax + 7, y + 22)], fill=R.INKDIM)


if __name__ == "__main__":
    import sys

    def sheet(items, name, gap=22, label_h=26, bg=R.DESK):
        imgs = [(lab, im) for lab, im in items]
        Wt = sum(im.width for _, im in imgs) + gap * (len(imgs) + 1)
        Ht = max(im.height for _, im in imgs) + gap * 2 + label_h
        out = Image.new("RGBA", (Wt, Ht), bg)
        dd = ImageDraw.Draw(out)
        xx = gap
        for lab, im in imgs:
            U.draw_text(dd, (xx, gap - 4), lab, "k", 12, (236, 226, 214), tracking=0.7)
            out.alpha_composite(im, (xx, gap + label_h - 8))
            xx += im.width + gap
        out.save(name)
        print(name, out.size)

    sheet([("TODAY — TEXT ONLY", draw_panel("Macrophage", "T")),
           ("PROPOSED — APPROACH A", draw_panel("Macrophage", "A"))],
          "panel_macrophage.png")
    sheet([("HELPER-T — FOUR ROWS, THE TALLEST PANEL", draw_panel("HelperT", "A", title="SLOT 4"))],
          "panel_helpert.png")
    sheet([("A — ROW ICON (44 px)", draw_panel("NaturalKiller", "A")),
           ("C — MECHANISM BAND (370×44)", draw_panel("NaturalKiller", "C"))],
          "approach_a_vs_c.png")
