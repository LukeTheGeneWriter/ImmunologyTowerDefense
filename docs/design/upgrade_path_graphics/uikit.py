"""A thin PIL stand-in for UiTheme, so the mocks are drawn at TRUE panel
pixels with the shipped font."""
from PIL import Image, ImageDraw, ImageFont
import numpy as np
import itd_shapes as S
import recipes as R

FONTDIR = "/home/lukew/Projects/Biotech/ImmunologyTowerDefense/game/Assets/Resources/Fonts"
_fonts = {}


def font(weight, px):
    key = (weight, px)
    if key not in _fonts:
        name = {"r": "Regular", "b": "Bold", "k": "Black"}[weight]
        _fonts[key] = ImageFont.truetype(f"{FONTDIR}/ImmunoSans-{name}.ttf", px)
    return _fonts[key]


def text_w(s, weight, px, tracking=0.0):
    f = font(weight, px)
    return f.getlength(s) + tracking * max(0, len(s) - 1)


def draw_text(d, xy, s, weight, px, color, tracking=0.0, anchor="la"):
    f = font(weight, px)
    if tracking <= 0:
        d.text(xy, s, font=f, fill=color, anchor=anchor)
        return text_w(s, weight, px)
    x, y = xy
    for ch in s:
        d.text((x, y), ch, font=f, fill=color, anchor=anchor)
        x += f.getlength(ch) + tracking
    return x - xy[0]


def wrap(s, weight, px, width):
    f = font(weight, px)
    words, lines, cur = s.split(" "), [], ""
    for w in words:
        t = (cur + " " + w).strip()
        if f.getlength(t) <= width or not cur:
            cur = t
        else:
            lines.append(cur)
            cur = w
    if cur:
        lines.append(cur)
    return lines


LINE = 1.28   # UITK default line height factor, near enough for a mock


def para(d, x, y, s, weight, px, color, width):
    for ln in wrap(s, weight, px, width):
        d.text((x, y), ln, font=font(weight, px), fill=color)
        y += round(px * LINE)
    return y


def para_h(s, weight, px, width):
    return len(wrap(s, weight, px, width)) * round(px * LINE)


def rr(d, box, radius, fill=None, outline=None, w=0):
    d.rounded_rectangle(box, radius=radius, fill=fill, outline=outline, width=w)


def card(img, x, y, w, h, pad=10):
    """UiTheme.Card: cream, 3 px ink edge, 6 px bottom edge, radius 12."""
    d = ImageDraw.Draw(img)
    rr(d, (x, y, x + w - 1, y + h - 1), 12, fill=R.CARD, outline=R.INK, w=3)
    d.line((x + 3, y + h - 3, x + w - 4, y + h - 3), fill=R.INK, width=5)
    rr(d, (x, y, x + w - 1, y + h - 1), 12, outline=R.INK, w=3)
    return d


def icon(img, name, color, x, y, size):
    sp = S._tint(S.sprite(name).resize((size, size), Image.LANCZOS), color)
    img.alpha_composite(sp, (x, y))


def portrait(img, name, tint, x, y, size=48):
    d = ImageDraw.Draw(img)
    d.ellipse((x, y, x + size - 1, y + size - 1), fill=R.PORTRAITBG,
              outline=R.INK, width=2)
    s = int(size * 0.82)
    icon(img, name, tint, x + (size - s) // 2, y + (size - s) // 2, s)


def chip(img, x, y, price, affordable=True, minw=0):
    """UiTheme.Chip: h 22, radius 10, 2 px edge, bolt 16 + 13 px Black."""
    d = ImageDraw.Draw(img)
    tw = text_w(str(price), "k", 13)
    w = max(minw, int(4 + 16 + 2 + tw + 8))
    rr(d, (x, y, x + w - 1, y + 21), 10,
       fill=R.GOLD if affordable else R.CHIPDIM, outline=R.INK, w=2)
    icon(img, "IconBolt", R.GOLD if affordable else R.CHIPDIM, x + 4, y + 3, 16)
    d.text((x + 22, y + 11), str(price), font=font("k", 13),
           fill=R.INK if affordable else R.BAD, anchor="lm")
    return w


def buy_button(img, x, y, label="BUY", enabled=True):
    d = ImageDraw.Draw(img)
    tw = text_w(label, "k", 13)
    w = int(tw + 24 + 4)
    h = 29
    fill = R.ACCENT if enabled else R.CHIPDIM
    lip = R.ACCENTLIP if enabled else R.INKDIM
    rr(d, (x, y, x + w - 1, y + h - 1), 10, fill=fill, outline=R.INK, w=2)
    d.line((x + 2, y + h - 3, x + w - 3, y + h - 3), fill=lip, width=5)
    rr(d, (x, y, x + w - 1, y + h - 1), 10, outline=R.INK, w=2)
    d.text((x + w / 2, y + h / 2 - 2), label, font=font("k", 13),
           fill=(255, 255, 255), anchor="mm",
           stroke_width=1, stroke_fill=R.INK)
    return w, h


def pips_row(img, x, y, cap, level, size=12):
    d = ImageDraw.Draw(img)
    for i in range(cap):
        cx = x + i * (size + 3)
        d.ellipse((cx, y, cx + size - 1, y + size - 1),
                  fill=R.ACCENT if i < level else R.TILE, outline=R.INK, width=2)
    return cap * (size + 3) - 3


# ------------------------------------------------------------------ icons

ICON_BOX = 44


def upgrade_icon(row, box=ICON_BOX, level=1, cap=1, tile=True, dim_unbought=False):
    """The proposed row graphic: a tile + the layered composition."""
    img = Image.new("RGBA", (box, box), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    if tile:
        edge = R.GOLD if (cap and level >= cap) else R.INK
        rr(d, (0, 0, box - 1, box - 1), 8, fill=R.TILE, outline=R.INK, w=2)
        if cap and level >= cap:
            rr(d, (1, 1, box - 2, box - 2), 7, outline=R.GOLD, w=2)
        elif row.get("drawback"):
            d.line((4, box - 2, box - 5, box - 2), fill=R.BAD, width=3)
    art = Image.new("RGBA", (box, box), (0, 0, 0, 0))
    layers = row["layers"]
    for i, lay in enumerate(layers):
        a = lay.get("alpha", 1.0)
        S.layer(art, lay["s"], lay["c"], box, lay.get("scale", 1.0),
                lay.get("dx", 0.0), lay.get("dy", 0.0), a,
                lay.get("rotate", 0.0), lay.get("flip", False),
                lay.get("w"), lay.get("h"))
    if dim_unbought and level == 0:
        # Level 0: the whole composition at 0.55 -- one style.opacity write,
        # and buying visibly switches the picture on.
        art.putalpha(Image.fromarray(
            (np.asarray(art.split()[3], float) * 0.55).astype("uint8")))
    if tile:
        # UITK: the tile sets overflow: Hidden, so a full-bleed layer (a wall
        # strip) is clipped to the tile's radius instead of poking out.
        mask = Image.new("L", (box, box), 0)
        ImageDraw.Draw(mask).rounded_rectangle((1, 1, box - 2, box - 2), 7, fill=255)
        art.putalpha(Image.fromarray(
            (np.asarray(art.split()[3], float) * np.asarray(mask, float) / 255.0
             ).astype("uint8")))
    img.alpha_composite(art)
    if tile:
        rr(d, (0, 0, box - 1, box - 1), 8, outline=R.INK, w=2)
        if cap and level >= cap:
            rr(d, (1, 1, box - 2, box - 2), 7, outline=R.GOLD, w=2)
        elif row.get("drawback"):
            d.line((5, box - 3, box - 6, box - 3), fill=R.BAD, width=3)
    return img


def path_bar(img, x, y, cap, level, width=44, h=8):
    """The PROPOSED path rail: one segment per level, filled left to right,
    the next one outlined in Accent."""
    d = ImageDraw.Draw(img)
    rr(d, (x, y, x + width - 1, y + h - 1), 4, fill=R.TILEDIM, outline=R.INK, w=2)
    gap = 2
    seg = (width - 4 - gap * (cap - 1)) / cap
    for i in range(cap):
        sx = x + 2 + i * (seg + gap)
        bx = (sx, y + 2, sx + seg - 1, y + h - 3)
        if i < level:
            d.rectangle(bx, fill=R.ACCENT)
        elif i == level:
            d.rectangle(bx, outline=R.ACCENT, width=1)
    return h
