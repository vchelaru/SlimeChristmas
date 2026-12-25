"""Writes the game's SVG art. See README.md."""
import math, os, random

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "SlimeChristmas", "Content", "Art")
random.seed(4)


# ---- svg helpers

def n(v): return f"{v:.2f}".rstrip("0").rstrip(".") if isinstance(v, float) else str(v)
def attrs(k): return "".join(f' {a.replace("_", "-")}="{n(v)}"' for a, v in k.items())
def path(d, **k): return f'<path d="{d}"{attrs(k)}/>'
def ellipse(x, y, rx, ry, **k): return f'<ellipse cx="{n(x)}" cy="{n(y)}" rx="{n(rx)}" ry="{n(ry)}"{attrs(k)}/>'
def circle(x, y, r, **k): return f'<circle cx="{n(x)}" cy="{n(y)}" r="{n(r)}"{attrs(k)}/>'
def polygon(points, **k): return f'<polygon points="{" ".join(f"{n(float(x))},{n(float(y))}" for x, y in points)}"{attrs(k)}/>'
def group(inner, transform): return f'<g transform="{transform}">{inner}</g>'
def move(inner, x, y): return group(inner, f"translate({n(x)} {n(y)})")
def line(d, color, width, **k):
    return path(d, fill="none", stroke=color, stroke_width=width, stroke_linecap="round", stroke_linejoin="round", **k)

def lerp(c1, c2, t):
    a, b = ([int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in (c1, c2))
    return "#" + "".join(f"{round(x + (y - x) * t):02x}" for x, y in zip(a, b))

def linear(id, y1, y2, stops):
    inner = "".join(f'<stop offset="{o}" stop-color="{c}"/>' for o, c in stops)
    return f'<linearGradient id="{id}" gradientUnits="userSpaceOnUse" x1="0" y1="{y1}" x2="0" y2="{y2}">{inner}</linearGradient>'

def write(name, inner, half_width, half_height, defs=""):
    w, h = half_width, half_height
    with open(os.path.join(OUT, name + ".svg"), "w", encoding="utf8", newline="\n") as file:
        file.write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-w} {-h} {2 * w} {2 * h}" width="{2 * w}" height="{2 * h}">\n'
                   f'{"<defs>" + defs + "</defs>" if defs else ""}{inner}\n</svg>\n')


# ---- slimes: 200 wide, feet at 0,0

PALETTE = dict(
    pink=dict(b="#ff8fb8", s="#f0679d", l="#ffc4da", o="#b3336b", i="#ff6fa5"),
    mint=dict(b="#4fd6b0", s="#26b394", l="#a8f2dc", o="#0d6e62", i="#37c9a4"),
    grape=dict(b="#b08cf5", s="#8b63e0", l="#dccbff", o="#54309c", i="#a57cff"),
    tang=dict(b="#ffab4a", s="#f5852a", l="#ffd79b", o="#a84a0c", i="#ff9a3c"))
BOTTOM = "C56,-3 52,5 38,5 C24,5 20,-2 6,-1 C-8,0 -12,7 -28,6 C-42,5 -46,-3 -62,-2"
BODY = f"M-100,-32 C-106,-98 -62,-150 0,-150 C62,-150 106,-98 100,-32 C99,-8 84,0 68,-2 {BOTTOM} C-84,0 -99,-8 -100,-32Z"
SHADE = f"M22,-148 C72,-140 105,-92 100,-32 C99,-8 84,0 68,-2 {BOTTOM} C-84,0 -97,-8 -99,-26 C-50,-10 30,-10 60,-44 C86,-76 66,-122 22,-148Z"
BIG_BODY = f"M-104,-36 C-116,-130 -70,-196 0,-196 C70,-196 116,-130 104,-36 C102,-8 86,0 68,-2 {BOTTOM} C-86,0 -102,-8 -104,-36Z"
BIG_SHADE = f"M30,-192 C84,-176 114,-120 104,-36 C102,-8 86,0 68,-2 {BOTTOM} C-86,0 -100,-8 -103,-28 C-50,-8 50,-8 76,-50 C96,-96 80,-156 30,-192Z"
INK = "#46203f"

def body(p):
    return (path(BODY, fill=p["b"]) + path(SHADE, fill=p["s"])
            + ellipse(-54, -116, 17, 9, fill="#fff", opacity=.85, transform="rotate(-38 -54 -116)") + circle(-77, -90, 5.5, fill="#fff", opacity=.85)
            + path(BODY, fill="none", stroke=p["o"], stroke_width=6, stroke_linejoin="round"))

def big_body(p):
    return (path(BIG_BODY, fill=p["b"]) + path(BIG_SHADE, fill=p["s"])
            + ellipse(-60, -160, 18, 9, fill="#fff", opacity=.85, transform="rotate(-42 -60 -160)") + circle(-85, -130, 6, fill="#fff", opacity=.85)
            + path(BIG_BODY, fill="none", stroke=p["o"], stroke_width=5, stroke_linejoin="round"))

def star(r, inner=.5):
    points = []
    for i in range(10):
        a, k = math.radians(-90 + i * 36), r * (1 if i % 2 == 0 else inner)
        points.append(f"{n(k * math.cos(a))},{n(k * math.sin(a))}")
    return "M" + " L".join(points) + "Z"

def eye(x, y, p, s=1.1):
    return group(ellipse(0, 0, 17, 23, fill=INK) + ellipse(0, 9, 12, 12, fill=p["i"]) + circle(-6, -9, 7.5, fill="#fff") + circle(6, 8, 3.6, fill="#fff")
                 + line("M-19,-12 C-13,-27 12,-28 19,-14", INK, 6), f"translate({x} {y}) scale({s})")
def star_eye(x):
    return move(ellipse(0, 0, 21, 25, fill=INK) + path(star(17), fill="#ffe14d", stroke="#ffe14d", stroke_width=3, stroke_linejoin="round")
                + circle(-9, -13, 5.5, fill="#fff"), x, -134)
def both(d, color, width): return line(d, color, width) + group(line(d, color, width), "scale(-1 1)")
def blush(x, y, color="#ff5c7c"): return ellipse(-x, y, 14, 8, fill=color, opacity=.5) + ellipse(x, y, 14, 8, fill=color, opacity=.5)
SPIRAL = "M0,0 C3,-5 9,-2 8,4 C6,12 -6,12 -10,4 C-14,-8 -2,-17 9,-13 C22,-8 22,10 12,18"
def spiral(x, y): return line(SPIRAL, "#5b2416", 6, transform=f"translate({x} {y}) scale(1.15)")

def faces(p, mouth=None):
    dark = lerp(p["o"], "#301030", .55)
    cat_mouth = mouth or line("M-15,-61 C-13,-51 -3,-51 0,-59 C3,-51 13,-51 15,-61", dark, 5.5)
    yield "wow", eye(-34, -88, p) + eye(34, -88, p) + blush(62, -62) + ellipse(0, -58, 9, 12, fill="#6b1f4a", stroke=p["o"], stroke_width=4)
    yield "calm", eye(-34, -88, p) + eye(34, -88, p) + blush(62, -62) + cat_mouth
    yield "blink", both("M20,-84 C26,-76 42,-76 48,-84", dark, 7) + blush(62, -62) + cat_mouth
    yield "happy", (both("M54,-106 L28,-93 L54,-80", dark, 9) + blush(64, -68)
                    + path("M-24,-76 C-12,-72 12,-72 24,-76 C26,-42 -26,-42 -24,-76Z", fill="#8a1f45", stroke=dark, stroke_width=5, stroke_linejoin="round")
                    + ellipse(0, -57, 11, 6, fill="#ff8fa8"))
    yield "hit", (spiral(-36, -82) + line("M52,-96 L26,-84 L52,-72", "#5b2416", 8) + blush(67, -56, "#ff4d4d")
                  + line("M-20,-48 C-14,-58 -8,-58 -2,-49 C4,-41 10,-41 16,-52", "#5b2416", 6))
    yield "dizzy", (spiral(-36, -86) + spiral(32, -86) + blush(67, -58, "#ff4d4d")
                    + path("M-20,-54 C-12,-62 12,-62 20,-54 C18,-40 -18,-40 -20,-54Z", fill="#8a1f45", stroke="#5b2416", stroke_width=5, stroke_linejoin="round")
                    + path("M-2,-48 C6,-54 18,-50 18,-40 C18,-28 2,-28 0,-38Z", fill="#ff8fa8", stroke="#5b2416", stroke_width=4, stroke_linejoin="round"))
    yield "full", (both("M20,-90 C26,-104 44,-104 50,-90", dark, 8) + blush(66, -66)
                   + line("M-22,-70 C-14,-54 14,-54 22,-70", dark, 6) + path("M4,-60 C6,-44 20,-44 20,-62Z", fill="#ff8fa8", stroke=dark, stroke_width=4, stroke_linejoin="round"))

def chomps(p):
    """The mouth of a chewing slime, from wide open to shut. Drawn on the big body."""
    brows = both("M28,-166 C36,-172 50,-172 58,-164", p["o"], 6)
    eyes = star_eye(-38) + star_eye(38) + blush(78, -104) + brows
    yield "chomp0", (path("M-66,-98 C-36,-112 36,-112 66,-98 C76,-90 74,-54 58,-34 C36,-10 -36,-10 -58,-34 C-74,-54 -76,-90 -66,-98Z", fill="#7d1440", stroke=p["o"], stroke_width=5, stroke_linejoin="round")
                     + path("M-48,-32 C-40,-58 -12,-60 0,-50 C12,-60 40,-58 48,-32 C26,-14 -26,-14 -48,-32Z", fill="#ff7d96") + line("M0,-49 L0,-32", "#d94f74", 4)
                     + path("M-46,-102.5 L-36,-82 L-24,-106Z M24,-106 L36,-82 L46,-102.5Z", fill="#fff", stroke="#fff", stroke_width=3, stroke_linejoin="round") + eyes)
    yield "chomp1", (path("M-64,-94 C-34,-106 34,-106 64,-94 C74,-86 70,-68 56,-58 C34,-44 -34,-44 -56,-58 C-70,-68 -74,-86 -64,-94Z", fill="#7d1440", stroke=p["o"], stroke_width=5, stroke_linejoin="round")
                     + path("M-40,-56 C-32,-70 32,-70 40,-56 C24,-49 -24,-49 -40,-56Z", fill="#ff7d96")
                     + path("M-46,-98 L-36,-80 L-24,-101Z M24,-101 L36,-80 L46,-98Z", fill="#fff", stroke="#fff", stroke_width=3, stroke_linejoin="round") + eyes)
    cheek = ellipse(62, -84, 27, 23, fill=p["l"]) + line("M44,-64 C58,-54 84,-60 88,-82", p["o"], 5)
    yield "chomp2", (cheek + group(cheek, "scale(-1 1)") + both("M20,-128 C27,-144 47,-144 54,-128", INK, 8) + brows
                     + line("M-34,-80 L-22,-73 L-11,-81 L0,-73 L11,-81 L22,-73 L34,-80", p["o"], 6)
                     + path("M-28,-77 L-22,-62 L-14,-78Z M14,-78 L22,-62 L28,-77Z", fill="#fff", stroke=p["o"], stroke_width=3, stroke_linejoin="round"))

def nub(p): return ellipse(0, 0, 21, 15, fill=p["b"], stroke=p["o"], stroke_width=6)

# The tip of the hat and the tail of the scarf swing, so they are separate pieces that turn around these
# points of the hat and the scarf. SlimeArt.cs has the same numbers.
HAT_TIP, SCARF_TAIL = (30, -66), (44, -10)

def hat_tip():
    o = "#8f1d33"
    return (path("M10,-86 C62,-88 84,-58 88,-28 C70,-44 56,-46 48,-32 L10,-40Z", fill="#cb2745", stroke=o, stroke_width=6, stroke_linejoin="round")
            + circle(90, -22, 17, fill="#fff", stroke="#7f9cc4", stroke_width=5))

def hat_crown():
    o = "#8f1d33"
    return (path("M-56,-8 C-50,-62 -18,-92 22,-88 C46,-82 58,-50 56,-6Z", fill="#f0415a", stroke=o, stroke_width=6, stroke_linejoin="round")
            + path("M22,-85 C43,-79 55,-50 53,-9 L20,-9 C38,-36 38,-62 22,-85Z", fill="#cb2745")
            + path("M-64,-2 C-72,-22 -52,-30 -44,-22 C-34,-34 -16,-32 -8,-24 C2,-34 20,-32 28,-23 C38,-32 60,-28 64,-12 C68,4 54,12 44,6 C34,14 16,14 8,7 C-4,14 -20,13 -28,7 C-40,14 -58,12 -64,-2Z", fill="#fff", stroke="#7f9cc4", stroke_width=5, stroke_linejoin="round"))

def hat(): return hat_tip() + hat_crown()

def scarf_tail(c, d, o):
    return (path("M34,-22 C70,-18 78,8 72,30 L46,34 C48,12 42,-4 30,-14Z", fill=d, stroke=o, stroke_width=5, stroke_linejoin="round")
            + path("M48,18 L74,14", stroke="#fff", stroke_width=8, fill="none"))

def scarf(c, d, o):
    stripes = "".join(path(f"M{a},{b} L{a + e},{b + 25}", stroke="#fff", stroke_width=9, fill="none") for a, b, e in [(-72, -31, -3), (-38, -23, -2), (0, -21, 0), (74, -31, 3)])
    return (path("M-100,-46 C-60,-20 60,-20 100,-46 C108,-34 106,-20 98,-12 C56,12 -56,12 -98,-12 C-106,-20 -108,-34 -100,-46Z", fill=c, stroke=o, stroke_width=5, stroke_linejoin="round")
            + stripes + ellipse(44, -10, 17, 15, fill=c, stroke=o, stroke_width=5))

SPLAT = (path("M-26,4 C-34,-8 -22,-20 -12,-18 C-6,-30 14,-28 16,-16 C30,-16 34,0 24,8 C26,20 14,24 8,18 C0,28 -14,24 -14,14 C-20,16 -25,10 -26,4Z", fill="#fff", stroke="#8fb4dc", stroke_width=4, stroke_linejoin="round")
         + path("M-14,12 C-2,16 14,12 22,4 C22,18 12,20 8,16 C0,24 -12,22 -14,12Z", fill="#cfe5f8"))
MOUND = (path("M-128,10 C-128,-14 -104,-16 -92,-26 C-80,-42 -56,-30 -44,-24 C-28,-38 -4,-34 6,-24 C22,-38 46,-38 58,-24 C78,-38 96,-26 104,-14 C122,-12 132,0 128,12 C60,26 -60,26 -128,10Z", fill="#fff", stroke="#8fb8de", stroke_width=5, stroke_linejoin="round")
         + path("M-110,8 C-50,2 60,18 122,2 C124,8 126,10 126,11 C60,22 -60,22 -110,8Z", fill="#cfe4f7"))

# The giant: 240 wide and 168 tall, tangled in Christmas lights.
GIANT = dict(b="#7db7ff", s="#5592ee", l="#c3deff", o="#274f9e", i="#5aa0ff")
GIANT_BOTTOM = "C64,-3 58,6 42,6 C26,6 22,-2 6,-1 C-10,0 -14,8 -32,7 C-48,6 -52,-3 -70,-2"
GIANT_BODY = f"M-120,-36 C-132,-112 -80,-168 0,-168 C80,-168 132,-112 120,-36 C118,-6 98,2 78,-2 {GIANT_BOTTOM} C-98,2 -118,-6 -120,-36Z"
GIANT_SHADE = f"M34,-164 C92,-152 130,-104 120,-36 C118,-6 98,2 78,-2 {GIANT_BOTTOM} C-96,2 -116,-6 -119,-28 C-60,-6 40,-6 80,-46 C108,-78 84,-134 34,-164Z"
# Where the loose end of the lights hangs from. SlimeArt.cs has the same numbers.
LIGHTS_END = (118, -52)

def giant_body(p):
    return (path(GIANT_BODY, fill=p["b"]) + path(GIANT_SHADE, fill=p["s"])
            + ellipse(-66, -130, 22, 11, fill="#fff", opacity=.85, transform="rotate(-38 -66 -130)") + circle(-95, -98, 7, fill="#fff", opacity=.85)
            + path(GIANT_BODY, fill="none", stroke=p["o"], stroke_width=5, stroke_linejoin="round"))

def lights(points, first):
    """A wire through every other point, curved toward the ones between, with two bulbs per curve."""
    wire, ink, colors = "#1c6b4a", "#2a2d63", ["#ff5b6e", "#ffd23f", "#3ecf8e", "#ff9ad0", "#ff9a3c"]
    out, k = "", first
    for i in range(0, len(points) - 2, 2):
        (x0, y0), (x1, y1), (x2, y2) = points[i:i + 3]
        out += line(f"M{x0},{y0} Q{x1},{y1} {x2},{y2}", wire, 6)
    for i in range(0, len(points) - 2, 2):
        (x0, y0), (x1, y1), (x2, y2) = points[i:i + 3]
        for t in (.25, .75):
            x, y = (1 - t) ** 2 * x0 + 2 * t * (1 - t) * x1 + t * t * x2, (1 - t) ** 2 * y0 + 2 * t * (1 - t) * y1 + t * t * y2
            color = colors[k % 5]
            out += circle(x, y + 11, 14, fill=color, opacity=.28) + ellipse(x, y + 12, 6.5, 9.5, fill=color, stroke=ink, stroke_width=3) + f'<rect x="{n(x - 4)}" y="{n(y - 1)}" width="8" height="6" fill="{wire}"/>'
            k += 1
    return out

def giant():
    p = GIANT
    smile = line("M-11,-57 C-5,-51 5,-51 11,-57", lerp(p["o"], "#301030", .55), 6)
    write("slime-giant-body", giant_body(p), 130, 175)
    write("slime-giant-nub", nub(p), 26, 26)
    for name, art in faces(p, smile): write(f"slime-giant-{name}", move(art, 0, 82), 90, 50)
    for name, art in chomps(p): write(f"slime-giant-{name}", group(art, "scale(.84)"), 110, 180)
    write("lights", lights([(-104, -124), (-40, -116), (8, -138), (50, -158), (84, -142)], 0) + lights([(-121, -46), (-66, -22), (0, -34), (66, -22), (120, -56)], 2), 135, 165)
    write("lights-end", lights([(0, 0), (18, 20), (44, 14)], 1), 62, 50)
    write("star", path(star(24), fill="#ffd23f", stroke="#b07a00", stroke_width=5, stroke_linejoin="round", transform="translate(-10 -28) rotate(-10) scale(1.22)"), 50, 68)

def slimes():
    for color, p in PALETTE.items():
        write(f"slime-{color}-body", body(p), 110, 160)
        write(f"slime-{color}-bigbody", big_body(p), 120, 210)
        write(f"slime-{color}-nub", nub(p), 26, 26)
        for name, art in faces(p): write(f"slime-{color}-{name}", move(art, 0, 82), 90, 50)
        for name, art in chomps(p): write(f"slime-{color}-{name}", art, 110, 180)
    write("hat", hat_crown(), 76, 96)
    write("hat-tip", move(hat_tip(), -HAT_TIP[0], -HAT_TIP[1]), 82, 66)
    for name, colors in dict(red=("#ff5b6e", "#d63a55", "#8f1d33"), blue=("#4a9df0", "#2b78cc", "#1b4c8c")).items():
        write(f"scarf-{name}", scarf(*colors), 110, 50)
        write(f"scarf-{name}-tail", move(scarf_tail(*colors), -SCARF_TAIL[0], -SCARF_TAIL[1]), 36, 50)
    write("splat", SPLAT, 36, 32)
    write("mound", MOUND, 134, 46)
    write("snow-clump", circle(0, 0, 12, fill="#fff", stroke="#a9cbe9", stroke_width=2.5), 14, 14)
    p = PALETTE["pink"]
    write("slime-hero", big_body(p) + dict(chomps(p))["chomp0"] + group(hat(), "translate(-4 -190) rotate(-7) scale(.95)"), 130, 300)


# ---- presents: a front face 260 wide

class Box:
    """Projected like the mockup's: its camera is higher than the game's, which shows more of the lid."""
    HORIZON, CAMERA_HEIGHT, NEAR, FAR = 330, 3.0, 4.3, 4.86
    WIDTH, HEIGHT = 1.12, .84

    def __init__(self, screen_x):
        self.screen_x = screen_x
        self.floor = 0
        self.center = (screen_x - 960) * self.NEAR / 1000
        self.left, self.right = self.center - self.WIDTH / 2, self.center + self.WIDTH / 2
        # Only the side that faces the middle of the scene can be seen.
        self.side = self.right if self.center < 0 else self.left
        self.floor = self.at(0, 0, self.NEAR)[1] - 29

    def at(self, x, y, z):
        return 960 + 1000 * x / z - self.screen_x, self.HORIZON + 1000 * (self.CAMERA_HEIGHT - y) / z - self.floor

GIFTS = dict(
    red=("#ff5d6c", "#dc3a52", "#ff8c95", "#fff2c9", "#e8c77a", "#8f1d33"), yellow=("#ffd04a", "#eda828", "#ffe58c", "#e8456b", "#b92c50", "#94600a"),
    green=("#46c98f", "#27a272", "#86e6b9", "#ffffff", "#c5ddeb", "#0f6146"), blue=("#5a9cff", "#3a78de", "#93c1ff", "#ffd75e", "#e0a92e", "#1d438f"))
DAMAGE_STAGES = 6   # PresentHealth.Stages

def bow(ribbon, ribbon_dark, outline):
    q = dict(stroke=outline, stroke_width=5, stroke_linejoin="round")
    return (path("M-8,2 C-30,24 -44,30 -58,28 L-46,44 L-28,40 C-12,30 0,16 4,6Z M8,2 C30,24 44,30 58,28 L46,44 L28,40 C12,30 0,16 -4,6Z", fill=ribbon_dark, **q)
            + path("M0,0 C-20,-46 -72,-56 -78,-26 C-82,2 -30,14 0,0Z M0,0 C20,-46 72,-56 78,-26 C82,2 30,14 0,0Z", fill=ribbon, **q)
            + path("M-14,-6 C-30,-26 -56,-34 -60,-22 C-60,-10 -34,-4 -14,-6Z M14,-6 C30,-26 56,-34 60,-22 C60,-10 34,-4 14,-6Z", fill=ribbon_dark) + ellipse(0, -2, 15, 13, fill=ribbon, **q))

def snow_at_base(y):
    return path(f"M-165,{n(y + 26)} C-150,{n(y - 14)} -105,{n(y - 20)} -80,{n(y - 4)} C-50,{n(y - 18)} -10,{n(y - 12)} 10,{n(y)} C50,{n(y - 18)} 90,{n(y - 16)} 110,{n(y - 2)} "
                f"C145,{n(y - 12)} 165,{n(y + 8)} 170,{n(y + 26)}Z", fill="#fff")

def gift(screen_x, colors):
    """An untouched present."""
    b = Box(screen_x)
    front, dark, light, ribbon, ribbon_dark, outline = colors
    q = dict(stroke=outline, stroke_width=5, stroke_linejoin="round")
    near, far, middle, half, h = b.NEAR, b.FAR, (b.NEAR + b.FAR) / 2, .1, b.HEIGHT
    base = b.at(0, 0, near)[1]
    def flat(x0, x1, z0, z1): return [b.at(x0, h, z0), b.at(x1, h, z0), b.at(x1, h, z1), b.at(x0, h, z1)]

    out = ellipse(0, base + 4, 165, 30, fill="#8fb8e2", opacity=.6)
    out += polygon([b.at(b.side, 0, near), b.at(b.side, 0, far), b.at(b.side, h, far), b.at(b.side, h, near)], fill=dark, **q)
    out += polygon([b.at(b.side, 0, middle - half), b.at(b.side, 0, middle + half), b.at(b.side, h, middle + half), b.at(b.side, h, middle - half)], fill=ribbon_dark)
    (left, top), right = b.at(b.left, h, near), b.at(b.right, h, near)[0]
    out += polygon([(left, top), (right, top), (right, base), (left, base)], fill=front, **q)
    out += dots(left, right, top, base, light)
    out += polygon([b.at(b.center - half, h, near), b.at(b.center + half, h, near), b.at(b.center + half, 0, near), b.at(b.center - half, 0, near)], fill=ribbon)
    out += (polygon(flat(b.left, b.right, near, far), fill=light, **q) + polygon(flat(b.left, b.right, middle - half * .7, middle + half * .7), fill=ribbon)
            + polygon(flat(b.center - half, b.center + half, near, far), fill=ribbon))
    return out + move(bow(ribbon, ribbon_dark, outline), *b.at(b.center, h, middle)) + snow_at_base(base)

def dots(left, right, top, base, color):
    out = ""
    for i in range(3):
        for j in range(4):
            x, y = left + (right - left) * (j + .5) / 4 + (12 if i % 2 else -12), base - 32 - i * 62
            if abs(x) > 34 and left + 14 < x < right - 14 and y > top + 14: out += circle(x, y, 9, fill=color)
    return out

CARD, CARD_DARK, CARD_LIGHT, WOOD = "#d9a66b", "#b9824a", "#edc592", "#8a5a2e"

def along(shape, start, end):
    """The part of a closed outline from one point on it to another, in the outline's own order."""
    def place(p):
        best = None
        for k, a in enumerate(shape):
            c = shape[(k + 1) % len(shape)]
            dx, dy = c[0] - a[0], c[1] - a[1]
            t = max(0, min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / (dx * dx + dy * dy)))
            at = a[0] + dx * t, a[1] + dy * t
            distance = math.dist(at, p)
            if best is None or distance < best[0] - .01: best = distance, k, t, at
        return best[1:]
    (i, t, first), (j, u, last) = place(start), place(end)
    points = [first]
    k = i
    while k != j or (k == i and u < t and len(points) == 1):
        k = (k + 1) % len(shape)
        points.append(shape[k])
    return points + [last]

def tear(shape, start, end, inner, card, outline):
    """Paper missing from start to end along the edge of a shape. inner is the ragged edge, from end back to start."""
    edge = along(shape, start, end)
    ragged = [edge[-1], *inner, edge[0]]
    zig = [ragged[0]]
    for (x, y), (x2, y2) in zip(ragged, ragged[1:]):
        zig += [((x + x2) / 2 + (y2 - y) * .16, (y + y2) / 2 - (x2 - x) * .16), (x2, y2)]
    d = "M" + " L".join(f"{n(float(x))},{n(float(y))}" for x, y in zig)
    return (path(d, fill="none", stroke=outline, stroke_width=15, stroke_linejoin="round") + path(d, fill="none", stroke="#fff", stroke_width=9, stroke_linejoin="round")
            + polygon(edge + zig[1:-1], fill=card))

def crease(x, y, angle, ink, size=1):
    """Folds that run into a face from where its edge is pushed in."""
    return group(path("M0,0 C14,-3 24,-12 42,-12 M2,3 C18,4 30,10 52,6 M0,6 C8,14 16,24 30,27", fill="none", stroke=ink, stroke_width=4, stroke_linecap="round"), f"translate({n(x)} {n(y)}) rotate({angle}) scale({size})")

def hollow(x, y, angle, ink, size=1):
    """A soft dent: a long bent fold, shaded on the side that is pushed in, with a short one across it."""
    return group(path("M-42,10 C-24,2 -8,-2 4,-14 C14,-8 30,-6 44,-14 C34,8 -14,24 -42,10Z", fill=ink, fill_opacity=.28)
                 + path("M-42,10 C-24,2 -8,-2 4,-14 C14,-8 30,-6 44,-14 M4,-14 C2,-24 6,-32 12,-38", fill="none", stroke=ink, stroke_width=4, stroke_linecap="round", stroke_linejoin="round"), f"translate({n(x)} {n(y)}) rotate({angle}) scale({size})")

def plaster(x, y, angle, size=1):
    box = "M-22,-12 L22,-12 C38,-12 38,12 22,12 L-22,12 C-38,12 -38,-12 -22,-12Z"
    return group(path(box, fill="#ffd9b8", stroke=WOOD, stroke_width=4) + path("M-11,-12 L11,-12 L11,12 L-11,12Z", fill="#fff3e6", stroke=WOOD, stroke_width=3), f"translate({n(x)} {n(y)}) rotate({angle}) scale({size})")

def tape(x, y, angle): return group(path("M-42,-11 L42,-11 L37,-4 L42,3 L37,11 L-42,11 L-37,4 L-42,-3Z", fill="#fff6c9", stroke=WOOD, stroke_width=3), f"translate({n(x)} {n(y)}) rotate({angle})")

def damaged(screen_x, colors, stage):
    """The wrapping comes off and the box gets battered, but it stays shut, upright and full size."""
    # Drawn with the side at the left, and turned around for the presents that show their right side.
    if screen_x < 960: return group(damaged(1920 - screen_x, colors, stage), "scale(-1 1)")
    b = Box(screen_x)
    front, dark, light, ribbon, ribbon_dark, outline = colors
    near, far, middle, half, h = b.NEAR, b.FAR, (b.NEAR + b.FAR) / 2, .1, b.HEIGHT
    (L, T), (R, B) = b.at(b.left, h, near), b.at(b.right, 0, near)
    BL, BR = b.at(b.left, h, far), b.at(b.right, h, far)
    lid_middle = b.at(b.center, h, middle)
    bare = stage == 5

    # Corners and edges cave in one after the other.
    left_corner, right_corner, notch, right_dent, left_dent, back = [(L, T)], [(R, T)], [], [], [], [BR]
    if stage >= 1: right_corner = [(R - 26, T), (R - 18, T + 11), (R - 4, T + 10), (R, T + 24)]
    if stage >= 2:
        right_corner = [(R - 48, T), (R - 35, T + 19), (R - 11, T + 15), (R, T + 42)]
        left_dent = [(L, B - 60), (L + 15, B - 84), (L, B - 106)]
    if stage >= 3:
        right_dent = [(R, B - 104), (R - 17, B - 80), (R, B - 56)]
        back = [(BR[0], BR[1] + 9), (BR[0] - 28, BR[1]), (BR[0] - 46, BR[1] + 12), (BR[0] - 68, BR[1])]
    if stage >= 4: left_corner = [(L, T + 34), (L + 13, T + 13), (L + 36, T + 16), (L + 46, T)]
    if stage >= 5: notch = [(-34, T), (-14, T + 20), (14, T + 12), (26, T)]
    face = left_corner + notch + right_corner + right_dent + [(R, B), (L, B)] + left_dent
    lid = left_corner + notch + right_corner + back + [BL]
    side = [left_corner[0], BL, b.at(b.left, 0, far), (L, B)] + left_dent

    q = dict(stroke=WOOD if bare else outline, stroke_width=5, stroke_linejoin="round")
    out = ellipse(0, B + 4, 165, 30, fill="#8fb8e2", opacity=.6) + polygon(side, fill=CARD_DARK if bare else dark, **q)

    out += polygon(lid, fill=CARD_LIGHT if stage >= 4 else light)
    seam = b.at(b.left, h, middle), b.at(b.right, h, middle)
    if stage >= 4: out += line(f"M{n(seam[0][0] + 6)},{n(seam[0][1])} L{n(seam[1][0] - 22)},{n(seam[1][1])}", WOOD, 4)
    else:
        # The band ends under the tear.
        near_band, far_band = b.at(b.left, h, middle - half * .7), b.at(b.left, h, middle + half * .7)
        x = [0, 62, 44, 34][stage]
        out += polygon([near_band, (x - 6, near_band[1]), (x - 6, far_band[1]), far_band], fill=ribbon)
        out += polygon([b.at(b.center - half, h, near), b.at(b.center + half, h, near), b.at(b.center + half, h, far), b.at(b.center - half, h, far)], fill=ribbon)
        out += tear(lid, (x, T), (x - 14, BR[1]), [(x + 2, T - 20), (x - 16, T - 34)], CARD_LIGHT, outline)
    out += polygon(lid, fill="none", **q)

    out += polygon(face, fill=CARD if bare else front)
    if not bare:
        out += dots(L, R, T + (30 if stage >= 4 else 0), B, light) + polygon([(-23, T), (23, T), (23, B), (-23, B)], fill=ribbon)
        if stage < 4: out += tear(face, ([0, 62, 44, 34][stage], T), (R, T + [0, 58, 84, 122][stage]),
                                  [[], [(R - 34, T + 60), (R - 42, T + 28)], [(R - 36, T + 92), (R - 50, T + 52), (R - 78, T + 44)], [(R - 40, T + 134), (R - 62, T + 84), (R - 90, T + 76)]][stage], CARD, outline)
        else: out += tear(face, left_corner[0], (R, B - 42), [(R - 44, B - 34), (R - 66, B - 66), (R - 120, B - 58), (R - 146, B - 84), (L + 74, B - 72), (L + 48, B - 104), (L + 16, B - 104)], CARD, outline)
        if stage in (2, 3): out += tear(face, (L + [0, 0, 62, 92][stage], B), (L, B - [0, 0, 74, 112][stage]), [[], [], [(L + 34, B - 66), (L + 40, B - 40)], [(L + 38, B - 100), (L + 46, B - 62), (L + 80, B - 52)]][stage], CARD, outline)

    # Folds run in from every place that is pushed in.
    if stage >= 2: out += crease(R - 30, T + 24, 118, WOOD, .8) + crease(L + 16, B - 84, 0, WOOD if stage >= 3 else outline, .8)
    if stage >= 3: out += crease(R - 18, B - 80, 176, WOOD if stage >= 4 else outline, .8)
    if stage >= 4: out += crease(L + 26, T + 20, 62, WOOD, .8)
    if stage >= 5: out += crease(-6, T + 20, 80, WOOD, .8)
    if stage == 3: out += hollow(-74, T + 66, -40, outline, .85)
    if stage == 4: out += hollow(-34, T + 62, -38, WOOD) + hollow(52, T + 90, 28, WOOD, .8) + plaster(R - 40, T + 62, -24, .9)
    if stage == 5:
        out += hollow(-60, T + 84, -48, WOOD) + hollow(44, T + 66, 34, WOOD, .9) + hollow(6, B - 66, -12, WOOD, .85)
        out += plaster(-70, B - 40, -22, .9) + plaster(R - 44, T + 104, 28, .8) + tape(62, B - 32, -8)
    out += polygon(face, fill="none", **q)

    bow_art = bow(ribbon, ribbon_dark, outline)
    if stage < 4:
        x, y, angle = [None, (-10, lid_middle[1] + 2, 8), (-8, lid_middle[1] + 6, 16), (-26, lid_middle[1] + 16, 27)][stage]
        out += group(bow_art, f"translate({n(x)} {n(y)}) rotate({angle})")
    out += snow_at_base(B)
    if stage >= 4: out += group(bow_art, f"translate(-126 {n(B + 6)}) rotate(-26) scale(.6)")
    for x, y, angle, size in [(118, 20, 40, 1), (-60, 22, 10, .9), (30, 24, 70, .8), (146, 8, 12, .8), (-20, 18, 30, .9)][:stage]:
        out += group(path("M-12,-6 L-2,-11 L10,-7 L13,4 L2,11 L-10,7Z", fill=front, stroke=outline, stroke_width=3.5, stroke_linejoin="round"), f"translate({x} {n(B + y)}) rotate({angle}) scale({size})")
    return out

def leftovers(colors):
    front, dark, light, ribbon, _, outline = colors
    q = dict(stroke=outline, stroke_width=5, stroke_linejoin="round")
    def scrap(x, y, angle, size, fill):
        return group(path("M-30,-10 L-16,-22 L-4,-12 L12,-24 L20,-8 L34,-4 L22,8 L26,18 L4,12 L-10,20 L-18,8 L-34,8Z", fill=fill, **q), f"translate({x} {y}) rotate({angle}) scale({size} {size * .6:.2f})")
    curl = "M20,2 C40,-26 66,-22 60,-4 C54,10 34,2 46,-12 C62,-32 96,-20 104,2"
    return (ellipse(0, 24, 150, 28, fill="#8fb8e2", opacity=.6)
            + path("M-140,34 C-120,4 -90,8 -66,14 C-40,-4 -6,0 16,12 C46,-2 84,2 100,16 C130,10 146,24 144,38 C60,54 -70,54 -140,34Z", fill="#fff", stroke="#8fb8de", stroke_width=5, stroke_linejoin="round")
            + scrap(-76, 14, -14, 1.2, dark) + scrap(80, 16, 24, 1.1, front) + scrap(2, 30, 6, 1.3, front) + scrap(-34, 4, 40, .8, light)
            + line(curl, outline, 17) + line(curl, ribbon, 9))

def presents():
    for screen_x, (color, colors) in zip([235, 700, 1220, 1690], GIFTS.items()):
        for stage in range(DAMAGE_STAGES): write(f"present-{color}-{stage}", damaged(screen_x, colors, stage) if stage else gift(screen_x, colors), 250, 280)
        write(f"present-{color}-eaten", leftovers(colors), 160, 60)
        write(f"scrap-{color}", path("M-12,-6 L-2,-11 L10,-7 L13,4 L2,11 L-10,7Z", fill=colors[0], stroke=colors[5], stroke_width=3.5, stroke_linejoin="round"), 16, 14)


# ---- snowball and reticles

RETICLES = dict(star=("#f2304c", "#8d0f28"), bell=("#12a150", "#07562a"), flake=("#2272f0", "#0c3a94"))
BELL = "M0,-42 C25,-42 32,-22 32,-3 C32,14 36,20 44,29 L-44,29 C-36,20 -32,14 -32,-3 C-32,-22 -25,-42 0,-42Z"

FLAT = .25   # how flat a circle on the snow looks; the game scales these evenly, which is cheaper

def flake(r):
    d = ""
    for i in range(6):
        c, s = math.cos(math.radians(60 * i - 90)), math.sin(math.radians(60 * i - 90))
        def at(u, v): return f"{n(r * (u * c - v * s))},{n(r * (u * s + v * c))}"
        d += f"M0,0 L{at(1, 0)} M{at(.88, .3)} L{at(.58, 0)} L{at(.88, -.3)} "
    return d.strip()

def reticle(kind):
    color, _ = RETICLES[kind]
    # Hollow, so that a reticle never hides the slime behind it, and players' reticles blend where they cross.
    halo = dict(fill="none", stroke="#fff", stroke_opacity=.35)
    edge = dict(fill=color, fill_opacity=.08, stroke=color, stroke_opacity=.75)
    if kind == "flake":
        return line(flake(44), "#ffffff", 14, stroke_opacity=.35) + line(flake(44), color, 7, stroke_opacity=.75)
    d, y, out = (star(46, .52), 0, "") if kind == "star" else (BELL, -8, "")
    if kind == "bell": out = circle(0, 36, 9, stroke_width=11, **halo) + circle(0, 36, 9, stroke_width=5, **edge)
    out += path(d, stroke_width=14, stroke_linejoin="round", **halo) + path(d, stroke_width=7, stroke_linejoin="round", **edge)
    return out + circle(0, y, 5, fill=color, fill_opacity=.8)

def throwing():
    for kind, (color, _) in RETICLES.items():
        write(f"reticle-{kind}", reticle(kind), 62, 62)
        write(f"landing-{kind}", ellipse(0, 0, 100, 100 * FLAT, fill="#fff", fill_opacity=.15, stroke="#fff", stroke_width=16, stroke_opacity=.4)
              + ellipse(0, 0, 100, 100 * FLAT, fill="none", stroke=color, stroke_width=9), 112, 38)
        write(f"hit-{kind}", circle(0, 0, 100, fill="none", stroke="#fff", stroke_width=15, stroke_opacity=.7) + circle(0, 0, 100, fill="none", stroke=color, stroke_width=8), 112, 112)
    write("shadow", ellipse(0, 0, 100, 100 * FLAT, fill="#4f7fbd", opacity=.55), 100, 26)
    for i in range(4):
        write(f"track-{i}", ellipse(0, 0, 100, 100 * FLAT, fill="#a5c8e8", opacity=.75 - i * .18) + ellipse(0, 6, 80, 80 * FLAT * .8, fill="#d6e9f8", opacity=.9 - i * .2), 100, 26)
    write("snowball", circle(0, 0, 24, fill="#fff", stroke="#4a86c4", stroke_width=5) + path("M20,-10 C26,10 8,26 -14,18 C6,16 16,6 20,-10Z", fill="#bcdaf3") + circle(-8, -9, 4, fill="#dcecf9"), 27, 27)
    write("snowball-trail", path("M0,-21 C-40,-17 -74,-7 -100,0 C-74,7 -40,17 0,21Z", fill="#8cc6f2", opacity=.9), 104, 24)


# ---- scenery: the horizon is at y 0 and x 0 is the middle of the screen

def pine(x, y, s, c="#3aa27e", d="#26806a"):
    o = ""
    for w, t, b in [(62, -90, -18), (50, -128, -58), (36, -164, -100)]:
        right = f"M0,{t - 22} C{n(w * .35)},{t + 20} {n(w * .8)},{b - 10} {w},{b} C{n(w * .7)},{b + 12} {n(w * .4)},{b + 4} {n(w * .3)},{b + 8} "
        o += path(right + f"C0,{b + 16} {n(-w * .3)},{b + 12} {n(-w * .4)},{b + 6} C{n(-w * .7)},{b + 12} {n(-w * .9)},{b + 8} {-w},{b} C{n(-w * .8)},{b - 10} {n(-w * .35)},{t + 20} 0,{t - 22}Z", fill=c)
        o += path(right + f"C{n(w * .4)},{b - 20} {n(w * .2)},{t + 10} 0,{t - 22}Z", fill=d)
        o += path(f"M0,{t - 24} C{n(w * .3)},{t + 10} {n(w * .5)},{t + 24} {n(w * .55)},{t + 32} C{n(w * .3)},{t + 24} {n(w * .2)},{t + 40} 0,{t + 30} "
                  f"C{n(-w * .2)},{t + 42} {n(-w * .35)},{t + 26} {n(-w * .6)},{t + 36} C{n(-w * .5)},{t + 24} {n(-w * .3)},{t + 10} 0,{t - 24}Z", fill="#fff")
    return group('<rect x="-9" y="-20" width="18" height="24" rx="4" fill="#8a5a44"/>' + o + ellipse(0, 6, 40, 9, fill="#fff"), f"translate({x} {y}) scale({s})")

COTTAGE = ('<rect x="-62" y="-60" width="124" height="66" fill="#e9a06c"/><rect x="20" y="-60" width="42" height="66" fill="#d58756"/><rect x="-14" y="-34" width="26" height="40" rx="12" fill="#a4473f"/>'
           '<rect x="-48" y="-44" width="24" height="22" rx="4" fill="#ffe58a"/><rect x="28" y="-44" width="24" height="22" rx="4" fill="#ffe58a"/><rect x="30" y="-128" width="20" height="36" fill="#c06a55"/>'
           + path("M-86,-54 C-60,-70 -30,-112 0,-118 C30,-112 60,-70 86,-54 C70,-42 60,-56 46,-48 C30,-42 20,-56 0,-48 C-20,-42 -34,-56 -48,-48 C-64,-42 -74,-44 -86,-54Z", fill="#fff") + ellipse(40, -130, 16, 7, fill="#fff")
           + "".join(circle(44 + i * 9, -150 - i * 20, 8 + i * 4, fill="#fff", opacity=.8 - i * .2) for i in range(3)))

def power_star():
    # The same star three times, smaller each time, with rounded points.
    def layer(r, color, edge, width, **k): return path(star(r, .55), fill=color, stroke=edge, stroke_width=width, stroke_linejoin="round", **k)
    write("power-star", circle(0, 0, 112, fill="#fff6c2", opacity=.55) + layer(88, "#ffc21f", "#b36b00", 26) + layer(88, "#ffc21f", "#ffc21f", 13)
          + layer(60, "#ffe26b", "#ffe26b", 10) + ellipse(-24, -26, 13, 7, fill="#fff", opacity=.95, transform="rotate(-40 -24 -26)") + circle(-38, -8, 5, fill="#fff", opacity=.95), 116, 116)

def scenery():
    # Mockup coordinates: 1920 wide with the horizon at 345.
    defs = (linear("sky", 0, 1080, [(0, "#5cc3ee"), (.7, "#bdeaf8"), (1, "#fff3dc")]) + linear("hill1", 170, 340, [(0, "#a9d6ee"), (1, "#dff3fb")]) + linear("hill2", 240, 350, [(0, "#cfeaf6"), (1, "#f4fbff")])
            + '<radialGradient id="sun"><stop offset="0" stop-color="#fffbe0"/><stop offset=".3" stop-color="#fff3b8" stop-opacity=".8"/><stop offset="1" stop-color="#fff3b8" stop-opacity="0"/></radialGradient>')
    sky = '<rect x="-20" y="-400" width="1960" height="750" fill="url(#sky)"/>' + circle(1530, 130, 260, fill="url(#sun)") + circle(1530, 130, 58, fill="#fffbe4")
    cloud = "M-90,20 C-120,20 -120,-18 -84,-18 C-80,-52 -30,-58 -14,-34 C6,-64 60,-54 60,-20 C96,-24 104,20 72,20Z"
    for x, y, s, o in [(420, 170, 1.3, .95), (730, 100, .9, .85), (1250, 200, .7, .8), (1800, 210, 1.1, .9)]:
        sky += path(cloud, fill="#fff", opacity=o, transform=f"translate({x} {y}) scale({s})")
    sky += path("M-20,340 L-20,262 C120,170 260,170 400,250 C520,190 660,170 800,262 C940,200 1100,190 1240,262 C1400,160 1560,170 1700,240 C1800,205 1880,200 1940,215 L1940,350 L-20,350Z", fill="url(#hill1)")
    sky += path("M-20,350 L-20,300 C200,236 380,262 560,304 C760,250 980,262 1130,306 C1300,262 1560,240 1940,296 L1940,350Z", fill="url(#hill2)")
    for x, y, s in [(60, 318, .42), (110, 326, .52), (168, 320, .4), (560, 326, .34), (598, 330, .42), (1118, 326, .36), (1152, 332, .46), (1330, 322, .38), (1376, 330, .5), (1430, 326, .4), (1830, 322, .5), (1880, 332, .6)]:
        sky += pine(x, y, s, "#5cb99b", "#459f89")
    sky += group(COTTAGE, "translate(1010 338) scale(.86)")
    write("sky", move(sky, -960, -345), 980, 760, defs)

    # Game coordinates: how far the ground is below the camera, and the camera from the screen plane (World.cs).
    ground, focal, bottom = 270, 650, 560
    field = f'<rect x="-660" y="0" width="1320" height="{bottom}" fill="#d9ecfa"/>'
    for i, depth in enumerate([7000, 3500, 2340, 1625, 1170, 878, 675, 532, 428]):
        amplitude, points = 6 if depth > 2600 else 13, []
        for k in range(49):
            x = -660 + 1320 * k / 48
            along = x * depth / focal / ground * 3
            points.append((x, (ground - amplitude * (math.sin(along * .55 + i * 1.7) + .5 * math.sin(along * 1.3 + i * 3.57))) * focal / depth))
        ridge = f"M{n(float(points[0][0]))},{n(points[0][1])}"
        for (x0, y0), (x1, y1) in zip(points[1:-1], points[2:]): ridge += f" Q{n(x0)},{n(y0)} {n((x0 + x1) / 2)},{n((y0 + y1) / 2)}"
        field += path(ridge + f" L660,{bottom} L-660,{bottom}Z", fill=lerp("#d9ecfa", "#fbfeff", i / 8))
        if i > 1: field += line(ridge, lerp("#c3def3", "#cfe5f7", i / 8), 1 + i / 8 * 3.3)
    for x, y, s in [(400, 408, .5), (452, 420, .6), (1560, 420, .6), (1505, 408, .46)]: field += group(pine(x, y, s), "scale(.6667) translate(-960 -345)")
    for _ in range(60):
        depth = random.uniform(360, 2300)
        x, y, r = random.uniform(-640, 640), ground * focal / depth, 2000 / depth
        q = r * .25
        field += polygon([(x, y - r), (x + q, y - q), (x + r, y), (x + q, y + q), (x, y + r), (x - q, y + q), (x - r, y), (x - q, y - q)], fill="#a9d4f5")
    write("field", field, 670, bottom)
    write("snow-front", path("M-660,-12 C-440,-30 -170,-4 30,-18 C230,-30 455,-6 660,-24 L660,20 L-660,20Z", fill="#fff"), 670, 40)


os.makedirs(OUT, exist_ok=True)
for file in os.listdir(OUT):
    if file.endswith(".svg"): os.remove(os.path.join(OUT, file))
slimes(); giant(); presents(); throwing(); power_star(); scenery()
print(len(os.listdir(OUT)), "files")
