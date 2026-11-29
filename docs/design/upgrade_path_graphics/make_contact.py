"""Contact sheet: every upgrade graphic in the catalog, at TRUE 44 px, and a
4x zoom sheet beside it for inspection."""
from PIL import Image, ImageDraw
import recipes as R
import uikit as U

BOX = U.ICON_BOX
COLW = 236
ROWH = 62
PADX, PADY = 18, 16


def build(zoom=1):
    kinds = R.ORDER
    cols = 2
    per_col = [[], []]
    flat = []
    for k in kinds:
        for i, row in enumerate(R.ROWS[k]):
            flat.append((k, i, row))
    # group so a kind never splits across the two columns
    groups = [(k, R.ROWS[k]) for k in kinds]
    half = 13
    colA, colB, n = [], [], 0
    for g in groups:
        (colA if n < half else colB).append(g)
        n += len(g[1])

    def col_h(col):
        return sum(22 + len(rows) * ROWH + 10 for _, rows in col)

    H = PADY * 2 + 30 + max(col_h(colA), col_h(colB))
    W = PADX * 2 + COLW * 2 + 24
    img = Image.new("RGBA", (W, H), R.DESK)
    d = ImageDraw.Draw(img)
    U.draw_text(d, (PADX, PADY), "UPGRADE-PATH GRAPHICS  ·  ALL 25 ROWS  ·  44 px, TRUE SIZE",
                "k", 12, (236, 226, 214), tracking=0.7)

    for ci, col in enumerate((colA, colB)):
        x = PADX + ci * (COLW + 24)
        y = PADY + 30
        for kind, rows in col:
            U.draw_text(d, (x, y), R.DISPLAY[kind].upper(), "k", 11,
                        R.KIND_COLOR[kind], tracking=0.7)
            y += 20
            for row in rows:
                ic = U.upgrade_icon(row, BOX, level=1, cap=row["cap"])
                img.alpha_composite(ic, (x, y))
                U.path_bar(img, x, y + BOX + 3, row["cap"], 1)
                tx = x + BOX + 10
                d.text((tx, y + 6), row["name"], font=U.font("b", 12),
                       fill=(240, 232, 222))
                d.text((tx, y + 23), "tell: " + row["tell"], font=U.font("r", 11),
                       fill=(150, 138, 142))
                d.text((tx, y + 38), f"cap {row['cap']}  ·  {row['price']} ATP"
                       + ("  ·  trade-off" if row.get("drawback") else ""),
                       font=U.font("r", 10), fill=(130, 118, 124))
                y += ROWH
            y += 10
    if zoom > 1:
        img = img.resize((W * zoom, H * zoom), Image.NEAREST)
    return img


if __name__ == "__main__":
    build(1).save("contact_sheet.png")
    build(3).save("contact_sheet_zoom3x.png")
    print("contact sheets written")
