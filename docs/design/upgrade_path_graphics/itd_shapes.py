"""A faithful PIL/numpy port of ImmunologyTD.Rendering.SpriteShapes.

Same contract as the C#: a 64x64 buffer, drawn WHITE with the silhouette in
the alpha channel and all detail in VALUE, y-UP (row 0 = y 0 = bottom, as in
Unity's Texture2D), flipped only at image time.

Primitives are 2x2 supersampled exactly like SpriteShapes.Coverage.
"""
import numpy as np
from PIL import Image

RES = 64
C = RES * 0.5

# pixel-centre subsample grid, matching Coverage()'s 0.25/0.75 offsets
_ix = np.arange(RES)
_X, _Y = np.meshgrid(_ix, _ix)          # _X[y, x] = x, _Y[y, x] = y


def _coverage(pred):
    tot = np.zeros((RES, RES), dtype=np.float64)
    for sy in (0.25, 0.75):
        for sx in (0.25, 0.75):
            tot += pred(_X + sx, _Y + sy).astype(np.float64)
    return tot * 0.25


class Buf:
    """alpha + value, both (RES, RES), y-up."""

    def __init__(self):
        self.a = np.zeros((RES, RES))
        self.v = np.ones((RES, RES))

    def copy(self):
        b = Buf()
        b.a = self.a.copy()
        b.v = self.v.copy()
        return b

    def blend(self, cov):
        self.a = np.maximum(self.a, cov)


def Y(y_down):
    """SpriteShapes.Ui.cs's y-down -> y-up flip."""
    return RES - y_down


# ---------------------------------------------------------------- fills

def fill_disc(b, cx, cy, r):
    b.blend(_coverage(lambda fx, fy: (fx - cx) ** 2 + (fy - cy) ** 2 <= r * r))


def clear_disc(b, cx, cy, r):
    m = (_X + 0.5 - cx) ** 2 + (_Y + 0.5 - cy) ** 2 <= r * r
    b.a[m] = 0.0


def fill_ring(b, cx, cy, ro, ri):
    def p(fx, fy):
        d2 = (fx - cx) ** 2 + (fy - cy) ** 2
        return (d2 <= ro * ro) & (d2 >= ri * ri)
    b.blend(_coverage(p))


def _seg_dist(px, py, ax, ay, bx, by):
    dx, dy = bx - ax, by - ay
    l2 = dx * dx + dy * dy
    t = 0.0 if l2 <= 0 else np.clip(((px - ax) * dx + (py - ay) * dy) / l2, 0, 1)
    qx, qy = ax + t * dx, ay + t * dy
    return np.sqrt((px - qx) ** 2 + (py - qy) ** 2)


def fill_capsule(b, ax, ay, bx, by, halfw):
    b.blend(_coverage(lambda fx, fy: _seg_dist(fx, fy, ax, ay, bx, by) <= halfw))


def fill_lobed(b, cx, cy, baser, lobes, depth, phase):
    def p(fx, fy):
        ang = np.arctan2(fy - cy, fx - cx)
        rr = baser * (1 + depth * np.sin(lobes * ang + phase))
        return (fx - cx) ** 2 + (fy - cy) ** 2 <= rr * rr
    b.blend(_coverage(p))


def fill_star(b, cx, cy, ri, ro, points, phase):
    def p(fx, fy):
        ang = np.arctan2(fy - cy, fx - cx) + phase
        seg = points * ang / (2 * np.pi)
        frac = seg - np.floor(seg)
        tri = np.abs(2 * frac - 1)
        rr = ri + (ro - ri) * tri
        return (fx - cx) ** 2 + (fy - cy) ** 2 <= rr * rr
    b.blend(_coverage(p))


def fill_rounded(b, cx, cy, half, corner):
    h = half - corner

    def p(fx, fy):
        qx = np.abs(fx - cx) - h
        qy = np.abs(fy - cy) - h
        out = (np.sqrt(np.maximum(qx, 0) ** 2 + np.maximum(qy, 0) ** 2)
               + np.minimum(np.maximum(qx, qy), 0) - corner)
        return out <= 0
    b.blend(_coverage(p))


def fill_polygon(b, pts):
    pts = [(float(x), float(y)) for x, y in pts]

    def p(fx, fy):
        inside = np.zeros(fx.shape, dtype=bool)
        n = len(pts)
        j = n - 1
        for i in range(n):
            xi, yi = pts[i]
            xj, yj = pts[j]
            cond = ((yi > fy) != (yj > fy))
            with np.errstate(divide='ignore', invalid='ignore'):
                xint = (xj - xi) * (fy - yi) / (yj - yi) + xi
            inside ^= cond & (fx < xint)
            j = i
        return inside
    b.blend(_coverage(p))


def fill_star_polygon(b, cx, cy, ro, ri, points):
    pts = []
    for i in range(points * 2):
        a = np.pi * 0.5 + i * np.pi / points
        r = ro if i % 2 == 0 else ri
        pts.append((cx + np.cos(a) * r, cy + np.sin(a) * r))
    fill_polygon(b, pts)


def fill_arc(b, cx, cy, r, halfw, center, half_angle):
    def p(fx, fy):
        a = np.arctan2(fy - cy, fx - cx) - center
        a = np.mod(a + np.pi, 2 * np.pi) - np.pi
        cl = np.clip(a, -half_angle, half_angle)
        px = cx + np.cos(center + cl) * r
        py = cy + np.sin(center + cl) * r
        return (fx - px) ** 2 + (fy - py) ** 2 <= halfw * halfw
    b.blend(_coverage(p))


# ---------------------------------------------------------------- shades

def inner_shade(b, cx, cy, r, mul):
    d = np.sqrt((_X + 0.5 - cx) ** 2 + (_Y + 0.5 - cy) ** 2)
    m = (b.a > 0) & (d < r)
    f = mul + (1.0 - mul) * (d / r)
    b.v = np.where(m, b.v * f, b.v)


def inner_shade_ring(b, cx, cy, ro, ri, mul):
    d = np.sqrt((_X + 0.5 - cx) ** 2 + (_Y + 0.5 - cy) ** 2)
    m = (b.a > 0) & (d < ro) & (d > ri)
    b.v = np.where(m, b.v * mul, b.v)


def inner_shade_capsule(b, ax, ay, bx, by, halfw, mul):
    d = _seg_dist(_X + 0.5, _Y + 0.5, ax, ay, bx, by)
    m = (b.a > 0) & (d < halfw)
    f = mul + (1.0 - mul) * (d / halfw)
    b.v = np.where(m, b.v * f, b.v)


def _opaque_neighbourhood_min(src_a, w):
    """True where any pixel within the (2w+1) box is NOT opaque (or off-texture)."""
    pad = np.pad(src_a > 0.5, w, mode='constant', constant_values=False)
    allop = np.ones_like(src_a, dtype=bool)
    for dy in range(-w, w + 1):
        for dx in range(-w, w + 1):
            allop &= pad[w + dy:w + dy + RES, w + dx:w + dx + RES]
    return ~allop


def rim_shade(b, w, mul):
    src = b.a.copy()
    rim = (src > 0.5) & _opaque_neighbourhood_min(src, w)
    b.v = np.where(rim, b.v * mul, b.v)


def interior_shade(b, w, mul):
    src = b.a.copy()
    inner = (src > 0.5) & ~_opaque_neighbourhood_min(src, w)
    b.v = np.where(inner, b.v * mul, b.v)


def multiply(b, v=1.0, a=1.0):
    b.v = b.v * v
    b.a = b.a * a


def _hash01(x, y, seed):
    h = (x.astype(np.int64) * 374761393 + y.astype(np.int64) * 668265263
         + seed * 362437).astype(np.uint32)
    h = ((h ^ (h >> np.uint32(13))) * np.uint32(1274126177)).astype(np.uint32)
    h = h ^ (h >> np.uint32(16))
    return (h & np.uint32(0xFFFFFF)) / float(0x1000000)


def stipple(b, seed, density):
    k = _hash01(_X, _Y, seed)
    m = (b.a > 0) & (k >= density)
    b.a = np.where(m, b.a * 0.4, b.a)


def value_stipple(b, seed, density, mul):
    k = _hash01(_X // 3, _Y // 3, seed)
    m = (b.a > 0) & (k < density)
    b.v = np.where(m, b.v * mul, b.v)


def axis_gradient(b, along_x, a_start, a_end):
    t = (_X if along_x else _Y) / float(RES - 1)
    b.a = np.where(b.a > 0, b.a * (a_start + (a_end - a_start) * t), b.a)


def radial_gradient(b, cx, cy, ri, ro, a_inner, a_outer):
    d = np.sqrt((_X + 0.5 - cx) ** 2 + (_Y + 0.5 - cy) ** 2)
    t = np.clip((d - ri) / max(ro - ri, 1e-6), 0, 1)
    t = t * t * (3 - 2 * t)
    b.a = a_inner + (a_outer - a_inner) * t


# ---------------------------------------------------------------- finish

def _sample(a, v, sx, sy):
    x0 = np.floor(sx).astype(int)
    y0 = np.floor(sy).astype(int)
    fx = sx - x0
    fy = sy - y0

    def px(xx, yy, arr, fill):
        ok = (xx >= 0) & (xx < RES) & (yy >= 0) & (yy < RES)
        xi = np.clip(xx, 0, RES - 1)
        yi = np.clip(yy, 0, RES - 1)
        return np.where(ok, arr[yi, xi], fill)

    out = []
    for arr, fill in ((a, 0.0), (v, 1.0)):
        t = px(x0, y0, arr, fill) * (1 - fx) + px(x0 + 1, y0, arr, fill) * fx
        bb = px(x0, y0 + 1, arr, fill) * (1 - fx) + px(x0 + 1, y0 + 1, arr, fill) * fx
        out.append(t * (1 - fy) + bb * fy)
    return out


def shrink(b, f):
    sx = C + (_X + 0.5 - C) / f - 0.5
    sy = C + (_Y + 0.5 - C) / f - 0.5
    a, v = _sample(b.a, b.v, sx, sy)
    b.a, b.v = a, v


def outer_stroke(b, px, value):
    src = b.a.copy()
    reach = px + 1
    near = np.full((RES, RES), np.inf)
    pad = np.pad(src > 0.5, reach, mode='constant', constant_values=False)
    for dy in range(-reach, reach + 1):
        for dx in range(-reach, reach + 1):
            hit = pad[reach + dy:reach + dy + RES, reach + dx:reach + dx + RES]
            d = float(dx * dx + dy * dy)
            near = np.where(hit & (d < near), d, near)
    a = np.clip(px + 1.0 - np.sqrt(near), 0, 1)
    m = (src < 0.5) & np.isfinite(near) & (a > 0)
    b.a = np.where(m, np.maximum(a, src), b.a)
    b.v = np.where(m, value, b.v)


def finish(b, stroke_px, do_shrink=True, stroke_value=0.18):
    if stroke_px > 0:
        if do_shrink:
            shrink(b, (C - stroke_px - 0.5) / C)
        outer_stroke(b, stroke_px, stroke_value)
    return b


# ---------------------------------------------------------------- to image

def to_image(b):
    """RGBA Image at 64x64, y-down (display order). RGB = value, A = alpha."""
    v = np.clip(b.v, 0, 1)
    a = np.clip(b.a, 0, 1)
    rgb = (v * 255).round().astype(np.uint8)
    arr = np.dstack([rgb, rgb, rgb, (a * 255).round().astype(np.uint8)])
    arr = arr[::-1]                                  # y-up -> y-down
    return Image.fromarray(arr, "RGBA")


# ================================================================
# The shipped sprites, ported verbatim.
# ================================================================

_cache = {}


def sprite(name):
    if name not in _cache:
        _cache[name] = to_image(_SPRITES[name]())
    return _cache[name]


def _macrophage():
    b = Buf()
    fill_lobed(b, C, C, 26, 4, 0.16, 0.3)
    inner_shade(b, C + 3, C - 2, 10, 0.70)
    rim_shade(b, 2, 0.55)
    return finish(b, 5)


def _neutrophil():
    b = Buf()
    fill_disc(b, C, C, 24)
    inner_shade(b, C - 6, C + 3, 7, 0.60)
    inner_shade(b, C + 6, C + 4, 6, 0.60)
    inner_shade(b, C, C - 7, 6, 0.60)
    rim_shade(b, 2, 0.60)
    return finish(b, 6)


def _dendrite_star():
    b = Buf()
    fill_star(b, C, C, 11, 30, 9, 0)
    fill_disc(b, C, C, 10)
    rim_shade(b, 1, 0.60)
    return finish(b, 5)


def _dendrite_star_loaded():
    b = Buf()
    fill_star(b, C, C, 11, 30, 9, 0)
    fill_disc(b, C, C, 10)
    rim_shade(b, 1, 0.60)
    fill_disc(b, C, C, 7)
    b.v = np.where((_X - C) ** 2 + (_Y - C) ** 2 <= 49, 1.0, b.v)
    return finish(b, 5)


def _lymphocyte():
    b = Buf()
    fill_disc(b, C, C, 24)
    inner_shade(b, C, C, 17, 0.72)
    rim_shade(b, 1, 0.78)
    return finish(b, 5)


def _cytotoxic_t():
    b = Buf()
    fill_disc(b, C, C, 24)
    inner_shade(b, C - 5, C - 4, 14, 0.74)
    inner_shade(b, C + 9, C + 7, 3.6, 0.42)
    inner_shade(b, C + 3, C + 13, 3.2, 0.42)
    inner_shade(b, C + 14, C + 1, 3.0, 0.42)
    rim_shade(b, 1, 0.78)
    return finish(b, 5)


def _natural_killer():
    b = Buf()
    fill_disc(b, C, C, 26)
    inner_shade(b, C - 7, C - 6, 13, 0.76)
    inner_shade(b, C + 9, C + 6, 4.0, 0.38)
    inner_shade(b, C + 2, C + 14, 3.6, 0.38)
    inner_shade(b, C + 15, C - 1, 3.4, 0.38)
    inner_shade(b, C + 11, C + 15, 3.0, 0.38)
    inner_shade(b, C + 15, C - 11, 3.0, 0.38)
    rim_shade(b, 1, 0.78)
    return finish(b, 5)


def _gamma_delta_t():
    b = Buf()
    fill_rounded(b, C, C, 21, 13)
    inner_shade(b, C - 2, C - 2, 13, 0.74)
    fill_disc(b, C - 13, C + 19, 5.0)
    fill_disc(b, C - 4.5, C + 21, 5.4)
    fill_disc(b, C + 4.5, C + 21, 5.4)
    fill_disc(b, C + 13, C + 19, 5.0)
    rim_shade(b, 1, 0.76)
    return finish(b, 5)


def _plasma_cell():
    b = Buf()
    fill_disc(b, C, C, 25)
    inner_shade(b, C - 10, C - 7, 11, 0.58)
    inner_shade(b, C + 13, C + 10, 12, 0.74)
    rim_shade(b, 2, 0.70)
    return finish(b, 5)


def _large_bacterium():
    b = Buf()
    fill_capsule(b, 19, C, 45, C, 13)
    inner_shade(b, C - 4, C + 4, 8, 1.15)
    return finish(b, 6)


def _virion():
    b = Buf()
    fill_disc(b, C, C, 15)
    for i in range(8):
        a = i * np.pi / 4 + 0.2
        ex, ey = C + np.cos(a) * 22, C + np.sin(a) * 22
        fill_capsule(b, C, C, ex, ey, 2.2)
        fill_disc(b, ex, ey, 4.5)
    return finish(b, 6)


def _host_cell():
    b = Buf()
    fill_rounded(b, C, C, 30, 8)
    inner_shade(b, C + 4, C - 4, 9, 0.85)
    rim_shade(b, 1, 0.80)
    return b


def _host_cell_infected_viral():
    b = Buf()
    fill_rounded(b, C, C, 30, 8)
    rim_shade(b, 2, 0.70)
    fill_disc(b, C + 3, C - 3, 12)
    return b


def _host_cell_recognised():
    b = Buf()
    fill_rounded(b, C, C, 30, 8)
    rim_shade(b, 2, 0.70)
    inner_shade_ring(b, C, C, 26, 20, 0.42)
    inner_shade(b, C, C, 11, 0.62)
    return b


def _debris():
    b = Buf()
    # The C# uses System.Random(90210), whose stream we cannot reproduce; the
    # chunks are hand-placed to the same description (7 fragments, r 5-11,
    # inside a 40 px box) so the READ matches even though the layout differs.
    for ox, oy, rr in ((-14, -9, 7.5), (-3, 8, 9.5), (10, -2, 8.5),
                       (14, 13, 6.0), (-13, 12, 5.5), (4, -15, 6.5),
                       (18, -13, 5.0)):
        fill_disc(b, C + ox, C + oy, rr)
    value_stipple(b, 1337, 0.5, 0.8)
    rim_shade(b, 2, 0.55)
    return finish(b, 2)


def _epithelial_bar():
    b = Buf()
    fill_rounded(b, C, C, 31, 2)
    seam = ((_X % 10) == 0) | ((_Y % 20) == 0)
    b.v = np.where((b.a > 0) & seam, b.v * 0.6, b.v)
    rng = np.random.RandomState(918)
    for _ in range(5):
        inner_shade(b, 6 + rng.rand() * 52, 6 + rng.rand() * 52, 4, 1.20)
    return b


def _granule_burst():
    b = Buf()
    fill_ring(b, C, C, 30, 10)
    stipple(b, 808, 0.55)
    return b


def _breach_star():
    b = Buf()
    fill_star(b, C, C, 12, 32, 10, 0)
    clear_disc(b, C, C, 10)
    return b


def _effe_bloom():
    b = Buf()
    fill_disc(b, C, C, 30)
    multiply(b, a=0.65)
    fill_disc(b, C, C, 17)
    return b


def _stress_ring():
    b = Buf()
    fill_ring(b, C, C, 30, 19)
    fill_disc(b, C, C, 8)
    return b


def _knowledge_ring():
    b = Buf()
    fill_ring(b, C, C, 30, 25)
    fill_disc(b, C, C, 6)
    return b


def _granule_cluster():
    b = Buf()
    fill_disc(b, C - 9, C - 4, 8)
    fill_disc(b, C + 9, C - 4, 8)
    fill_disc(b, C, C + 9, 8)
    fill_disc(b, C, C - 14, 7)
    rim_shade(b, 2, 0.72)
    return b


def _iga_y():
    b = Buf()
    fill_capsule(b, C, C - 20, C, C + 2, 5)
    fill_capsule(b, C, C + 2, C - 16, C + 20, 5)
    fill_capsule(b, C, C + 2, C + 16, C + 20, 5)
    return finish(b, 3)


def _antibody():
    b = Buf()
    fill_capsule(b, C, C - 20, C, C + 2, 6)
    fill_capsule(b, C, C + 2, C - 16, C + 20, 6)
    fill_capsule(b, C, C + 2, C + 16, C + 20, 6)
    return finish(b, 6)


def _agglomerate():
    b = Buf()
    fill_lobed(b, C, C, 22, 7, 0.10, 0.4)
    return finish(b, 2, stroke_value=0.12)


def _icon_waves():
    b = Buf()
    fill_disc(b, 17, Y(32), 9)
    for r in (16, 25, 34):
        fill_arc(b, 17, Y(32), r, 2.5, 0.0, np.deg2rad(50))
    return finish(b, 3)


def _icon_droplet():
    b = Buf()
    fill_disc(b, 32, Y(38), 16)
    fill_polygon(b, [(18, Y(32)), (32, Y(6)), (46, Y(32))])
    inner_shade(b, 26, Y(40), 5, 1.25)
    return finish(b, 3)


def _icon_block():
    b = Buf()
    fill_ring(b, C, C, 22, 15)
    fill_capsule(b, C - 15, C - 15, C + 15, C + 15, 3.5)
    return finish(b, 2)


def _icon_bolt():
    b = Buf()
    fill_polygon(b, [(36, Y(4)), (12, Y(36)), (30, Y(36)), (24, Y(60)),
                     (52, Y(24)), (34, Y(24)), (42, Y(4))])
    return finish(b, 3)


def _icon_arrow_down():
    b = Buf()
    fill_capsule(b, C, Y(8), C, Y(34), 6)
    fill_polygon(b, [(12, Y(32)), (52, Y(32)), (32, Y(58))])
    return finish(b, 3)


def _icon_close():
    b = Buf()
    fill_capsule(b, 16, 16, 48, 48, 5)
    fill_capsule(b, 16, 48, 48, 16, 5)
    return finish(b, 3)


def _icon_play():
    b = Buf()
    fill_polygon(b, [(16, Y(8)), (16, Y(56)), (56, Y(32))])
    return finish(b, 3)


def _icon_star():
    b = Buf()
    fill_star_polygon(b, C, C, 28, 12, 5)
    return finish(b, 3)


def _plus_glyph():
    b = Buf()
    fill_capsule(b, C, C - 18, C, C + 18, 4.5)
    fill_capsule(b, C - 18, C, C + 18, C, 4.5)
    return finish(b, 3, stroke_value=0.30)


def _select_ring():
    b = Buf()
    fill_rounded(b, C, C, 31, 18)
    # ClearRounded
    qx = np.abs(_X + 0.5 - C) - (25 - 12)
    qy = np.abs(_Y + 0.5 - C) - (25 - 12)
    d = (np.sqrt(np.maximum(qx, 0) ** 2 + np.maximum(qy, 0) ** 2)
         + np.minimum(np.maximum(qx, qy), 0) - 12)
    b.a = np.where(d < 0.5, b.a * np.clip(d + 0.5, 0, 1), b.a)
    return finish(b, 2)


def _m_cell():
    b = Buf()
    fill_rounded(b, C, C + 2, 22, 12)
    ex = (_X + 0.5 - C) / 11.0
    ey = (_Y + 0.5 - (C - 14)) / 16.0
    m = (b.a > 0) & (ex ** 2 + ey ** 2 <= 1)
    b.v = np.where(m, b.v * 0.45, b.v)
    rim_shade(b, 2, 0.75)
    return b


def _crypt():
    b = Buf()
    fill_capsule(b, C, 14, C, 70, 15)
    d = _seg_dist(_X + 0.5, _Y + 0.5, C, 22, C, 80)
    m = (b.a > 0) & (d < 7)
    b.a = np.where(m, b.a * 0.35, b.a)
    b.v = np.where(m, b.v * 0.7, b.v)
    rim_shade(b, 2, 0.70)
    return finish(b, 5, do_shrink=False)


# ================================================================
# PROPOSED new primitives (spec.md 4).
# ================================================================

def _plaque_blister():
    b = Buf()
    fill_disc(b, C, C, 26)
    return finish(b, 3)


def _flag_ring():
    """PROPOSED. A ring of 8 knobs with no body: "molecules displayed on a
    cell surface". The Virion corona minus its core."""
    b = Buf()
    for i in range(8):
        a = i * np.pi / 4 + 0.2
        ex, ey = C + np.cos(a) * 23, C + np.sin(a) * 23
        fill_disc(b, ex, ey, 6.0)
    return finish(b, 4)


def _icon_hourglass():
    """PROPOSED. Duration. Two triangles meeting at a waist, with caps -- a
    clock's hands are 2 px at this size and an hourglass's silhouette is not."""
    b = Buf()
    fill_capsule(b, 16, Y(9), 48, Y(9), 4.5)          # top cap
    fill_capsule(b, 16, Y(55), 48, Y(55), 4.5)        # bottom cap
    fill_polygon(b, [(17, Y(11)), (47, Y(11)), (36, Y(32)), (36, Y(32))])
    fill_polygon(b, [(17, Y(11)), (47, Y(11)), (32, Y(33))])
    fill_polygon(b, [(17, Y(53)), (47, Y(53)), (32, Y(31))])
    return finish(b, 4)


def _icon_chevrons():
    """PROPOSED. Speed / motion, pointing right. Three nested chevrons;
    the trailing ones are thinner so the direction reads before the count."""
    b = Buf()
    for i, (x, w) in enumerate(((44, 6.0), (31, 5.0), (19, 4.0))):
        fill_capsule(b, x - 11, Y(12), x, Y(32), w)
        fill_capsule(b, x, Y(32), x - 11, Y(52), w)
    return finish(b, 3)


_SPRITES = {
    "Macrophage": _macrophage,
    "Neutrophil": _neutrophil,
    "DendriteStar": _dendrite_star,
    "DendriteStarLoaded": _dendrite_star_loaded,
    "Lymphocyte": _lymphocyte,
    "CytotoxicT": _cytotoxic_t,
    "NaturalKiller": _natural_killer,
    "GammaDeltaT": _gamma_delta_t,
    "PlasmaCell": _plasma_cell,
    "LargeBacterium": _large_bacterium,
    "Virion": _virion,
    "HostCell": _host_cell,
    "HostCellInfectedViral": _host_cell_infected_viral,
    "HostCellRecognised": _host_cell_recognised,
    "Debris": _debris,
    "EpithelialBar": _epithelial_bar,
    "GranuleBurst": _granule_burst,
    "BreachStar": _breach_star,
    "EffeBloom": _effe_bloom,
    "StressRing": _stress_ring,
    "KnowledgeRing": _knowledge_ring,
    "GranuleCluster": _granule_cluster,
    "IgaY": _iga_y,
    "Antibody": _antibody,
    "Agglomerate": _agglomerate,
    "IconWaves": _icon_waves,
    "IconDroplet": _icon_droplet,
    "IconBlock": _icon_block,
    "IconBolt": _icon_bolt,
    "IconArrowDown": _icon_arrow_down,
    "IconPlay": _icon_play,
    "IconClose": _icon_close,
    "IconStar": _icon_star,
    "PlusGlyph": _plus_glyph,
    "SelectRing": _select_ring,
    "MCell": _m_cell,
    "Crypt": _crypt,
    "PlaqueBlister": _plaque_blister,
    # proposed
    "FlagRing": _flag_ring,
    "IconHourglass": _icon_hourglass,
    "IconChevrons": _icon_chevrons,
}

NEW_PRIMITIVES = ("FlagRing", "IconHourglass", "IconChevrons")


# ================================================================
# UiTheme.Layer, in PIL.
# ================================================================

def _tint(img, rgb, alpha=1.0):
    r, g, b, a = img.split()
    arr = np.dstack([
        (np.asarray(r, float) * rgb[0] / 255.0).astype(np.uint8),
        (np.asarray(g, float) * rgb[1] / 255.0).astype(np.uint8),
        (np.asarray(b, float) * rgb[2] / 255.0).astype(np.uint8),
        (np.asarray(a, float) * alpha).astype(np.uint8),
    ])
    return Image.fromarray(arr, "RGBA")


def layer(canvas, name, rgb, box, scale=1.0, dx=0.0, dy=0.0, alpha=1.0,
          rotate=0.0, flip=False, wfrac=None, hfrac=None):
    """UiTheme.Layer(box, sprite, tint, boxSize, scale, dx, dy) in PIL.

    canvas is an RGBA image of size (box, box). Resizing is done on the
    un-premultiplied channels, as Unity's bilinear sampling does; the buffer's
    transparent pixels are white, so the bleed is the same colour it is in
    the engine. LANCZOS stands in for bilinear (as in docs/ART_DIRECTION.md 5).
    """
    img = sprite(name)
    if rotate:
        img = img.rotate(rotate, resample=Image.BICUBIC, expand=False)
    if flip:
        img = img.transpose(Image.FLIP_LEFT_RIGHT)
    if wfrac is not None or hfrac is not None:
        # UiTheme.LayerRect (PROPOSED): independent w/h, for wall strips.
        w = max(1, int(round(box * (wfrac if wfrac is not None else scale))))
        h = max(1, int(round(box * (hfrac if hfrac is not None else scale))))
    else:
        w = h = max(1, int(round(box * scale)))
    img = img.resize((w, h), Image.LANCZOS)
    img = _tint(img, rgb, alpha)
    left = int(round((box - w) * 0.5 + dx * box))
    top = int(round((box - h) * 0.5 + dy * box))
    canvas.alpha_composite(img, (left, top))
    return canvas


def compose(recipe, box):
    """recipe = list of dicts accepted by layer()."""
    canvas = Image.new("RGBA", (box, box), (0, 0, 0, 0))
    for lay in recipe:
        layer(canvas, lay["s"], lay["c"], box,
              lay.get("scale", 1.0), lay.get("dx", 0.0), lay.get("dy", 0.0),
              lay.get("alpha", 1.0), lay.get("rotate", 0.0),
              lay.get("flip", False), lay.get("w"), lay.get("h"))
    return canvas
