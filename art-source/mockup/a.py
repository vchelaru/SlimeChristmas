"""A - Mochi Morning: bright day, soft tonal outlines, squishy rounded mochi slimes with big sparkly eyes."""
from common import *
random.seed(4)
defs = (lin("aSky", [(0, "#5cc3ee"), (.7, "#bdeaf8"), (1, "#fff3dc")]) + lin("aHill1", [(0, "#a9d6ee"), (1, "#dff3fb")]) +
        lin("aHill2", [(0, "#cfeaf6"), (1, "#f4fbff")]) + rad("aSun", [(0, "#fffbe0", 1), (.3, "#fff3b8", .8), (1, "#fff3b8", 0)]) +
        lin("aSnow", [(0, "#eaf6ff"), (1, "#ffffff")]))
PAL = dict(
    pink=dict(b="#ff8fb8", s="#f0679d", l="#ffc4da", o="#b3336b", i="#ff6fa5"),
    mint=dict(b="#4fd6b0", s="#26b394", l="#a8f2dc", o="#0d6e62", i="#37c9a4"),
    grape=dict(b="#b08cf5", s="#8b63e0", l="#dccbff", o="#54309c", i="#a57cff"),
    tang=dict(b="#ffab4a", s="#f5852a", l="#ffd79b", o="#a84a0c", i="#ff9a3c"))
BODY = "M-100,-32 C-106,-98 -62,-150 0,-150 C62,-150 106,-98 100,-32 C99,-8 84,0 68,-2 C56,-3 52,5 38,5 C24,5 20,-2 6,-1 C-8,0 -12,7 -28,6 C-42,5 -46,-3 -62,-2 C-84,0 -99,-8 -100,-32Z"
SHADE = "M22,-148 C72,-140 105,-92 100,-32 C99,-8 84,0 68,-2 C56,-3 52,5 38,5 C24,5 20,-2 6,-1 C-8,0 -12,7 -28,6 C-42,5 -46,-3 -62,-2 C-84,0 -97,-8 -99,-26 C-50,-10 30,-10 60,-44 C86,-76 66,-122 22,-148Z"

def body(p):
    return (pa(BODY, fill=p["b"]) + pa(SHADE, fill=p["s"]) + el(-54, -116, 17, 9, fill="#fff", opacity=".85", transform="rotate(-38 -54 -116)") +
            ci(-77, -90, 5.5, fill="#fff", opacity=".85") + pa(BODY, fill="none", stroke=p["o"], stroke_width=6, stroke_linejoin="round"))
def eye(x, y, p, s=1):
    return g(el(0, 0, 17, 23, fill="#46203f") + el(0, 9, 12, 12, fill=p["i"]) + ci(-6, -9, 7.5, fill="#fff") + ci(6, 8, 3.6, fill="#fff") +
             pa("M-19,-12 C-13,-27 12,-28 19,-14", fill="none", stroke="#46203f", stroke_width=6, stroke_linecap="round"), f"translate({x} {y}) scale({s})")
def blush(x, y, c="#ff5c7c"): return el(x, y, 14, 8, fill=c, opacity=".5")
def nub(x, y, r, p, s=1): return g(el(0, 0, 21, 15, fill=p["b"], stroke=p["o"], stroke_width=6), f"translate({x} {y}) rotate({r}) scale({s})")
def hat(x, y, r, s=1):
    o = "#8f1d33"
    return g(pa("M-56,-8 C-50,-62 -18,-92 26,-88 C62,-84 84,-58 88,-28 C70,-44 56,-44 50,-34 C54,-24 56,-14 56,-6Z", fill="#f0415a", stroke=o, stroke_width=6, stroke_linejoin="round") +
             pa("M26,-85 C60,-81 78,-58 84,-34 C70,-44 56,-46 49,-35 C52,-25 53,-16 53,-9 L20,-9 C38,-36 40,-62 26,-85Z", fill="#cb2745") +
             pa("M-64,-2 C-72,-22 -52,-30 -44,-22 C-34,-34 -16,-32 -8,-24 C2,-34 20,-32 28,-23 C38,-32 60,-28 64,-12 C68,4 54,12 44,6 C34,14 16,14 8,7 C-4,14 -20,13 -28,7 C-40,14 -58,12 -64,-2Z", fill="#fff", stroke="#7f9cc4", stroke_width=5, stroke_linejoin="round") +
             ci(90, -22, 17, fill="#fff", stroke="#7f9cc4", stroke_width=5), f"translate({x} {y}) rotate({r}) scale({s})")
def scarf(c, d, o, y=0):
    return g(pa("M52,-26 C70,-16 78,8 72,30 L46,34 C48,12 42,-4 30,-14Z", fill=d, stroke=o, stroke_width=5, stroke_linejoin="round") +
             pa("M48,18 L74,14", stroke="#fff", stroke_width=8, fill="none") +
             pa("M-100,-46 C-60,-20 60,-20 100,-46 C108,-34 106,-20 98,-12 C56,12 -56,12 -98,-12 C-106,-20 -108,-34 -100,-46Z", fill=c, stroke=o, stroke_width=5, stroke_linejoin="round") +
             "".join(pa(f"M{a},{b} L{a+e},{b+25}", stroke="#fff", stroke_width=9, fill="none") for a, b, e in [(-72, -31, -3), (-38, -23, -2), (0, -21, 0), (74, -31, 3)]) +
             el(44, -10, 17, 15, fill=c, stroke=o, stroke_width=5), f"translate(0 {y})")
def splat(x, y, s, r=0):
    return g(pa("M-26,4 C-34,-8 -22,-20 -12,-18 C-6,-30 14,-28 16,-16 C30,-16 34,0 24,8 C26,20 14,24 8,18 C0,28 -14,24 -14,14 C-20,16 -25,10 -26,4Z", fill="#fff", stroke="#8fb4dc", stroke_width=4, stroke_linejoin="round") +
             pa("M-14,12 C-2,16 14,12 22,4 C22,18 12,20 8,16 C0,24 -12,22 -14,12Z", fill="#cfe5f8"), f"translate({x} {y}) rotate({r}) scale({s})")

def slime_pop():
    p = PAL["grape"]
    mound = ("M-128,10 C-128,-14 -104,-16 -92,-26 C-80,-42 -56,-30 -44,-24 C-28,-38 -4,-34 6,-24 C22,-38 46,-38 58,-24 C78,-38 96,-26 104,-14 C122,-12 132,0 128,12 C60,26 -60,26 -128,10Z")
    return (nub(-98, -88, 60, p) + nub(98, -88, -60, p) + g(body(p), "translate(0 -8) scale(.94 1.08)") + eye(-34, -88, p, 1.1) + eye(34, -88, p, 1.1) + blush(-62, -62) + blush(62, -62) +
            el(0, -58, 9, 12, fill="#6b1f4a", stroke=p["o"], stroke_width=4) + hat(2, -152, -8, .86) +
            pa(mound, fill="#fff", stroke="#8fb8de", stroke_width=5, stroke_linejoin="round") + pa("M-110,8 C-50,2 60,18 122,2 C124,8 126,10 126,11 C60,22 -60,22 -110,8Z", fill="#cfe4f7") +
            "".join(ci(x, y, r, fill="#fff", stroke="#8fb8de", stroke_width=4) for x, y, r in [(-142, -74, 11), (-120, -118, 7), (146, -82, 9), (128, -128, 12), (-162, -30, 7), (164, -40, 7)]))
def slime_mid():
    p = PAL["mint"]; sq = "stroke:#46203f"
    return (nub(-96, -96, 40, p) + nub(96, -96, -40, p) + g(body(p), "scale(.92 1.12)") +
            "".join(pa(d, fill="none", stroke="#17473f", stroke_width=9, stroke_linecap="round", stroke_linejoin="round") for d in ("M-54,-106 L-28,-93 L-54,-80", "M54,-106 L28,-93 L54,-80")) +
            blush(-64, -68) + blush(64, -68) + pa("M-24,-76 C-12,-72 12,-72 24,-76 C26,-42 -26,-42 -24,-76Z", fill="#8a1f45", stroke="#17473f", stroke_width=5, stroke_linejoin="round") + el(0, -57, 11, 6, fill="#ff8fa8") +
            scarf("#ff5b6e", "#d63a55", "#8f1d33", 2))
def slime_big():
    p = PAL["pink"]
    B = "M-104,-36 C-116,-130 -70,-196 0,-196 C70,-196 116,-130 104,-36 C102,-8 86,0 68,-2 C56,-3 52,5 38,5 C24,5 20,-2 6,-1 C-8,0 -12,7 -28,6 C-42,5 -46,-3 -62,-2 C-86,0 -102,-8 -104,-36Z"
    S = "M30,-192 C84,-176 114,-120 104,-36 C102,-8 86,0 68,-2 C56,-3 52,5 38,5 C24,5 20,-2 6,-1 C-8,0 -12,7 -28,6 C-42,5 -46,-3 -62,-2 C-86,0 -100,-8 -103,-28 C-50,-8 50,-8 76,-50 C96,-96 80,-156 30,-192Z"
    m = "M-66,-98 C-36,-112 36,-112 66,-98 C76,-90 74,-54 58,-34 C36,-10 -36,-10 -58,-34 C-74,-54 -76,-90 -66,-98Z"
    st = star_d(12.5, .5)
    def ey(x): return g(el(0, 0, 21, 25, fill="#46203f") + pa(star_d(17, .5), fill="#ffe14d", stroke="#ffe14d", stroke_width=3, stroke_linejoin="round") + ci(-9, -13, 5.5, fill="#fff"), f"translate({x} -134)")
    return (pa(B, fill=p["b"]) + pa(S, fill=p["s"]) + el(-60, -160, 18, 9, fill="#fff", opacity=".85", transform="rotate(-42 -60 -160)") + ci(-85, -130, 6, fill="#fff", opacity=".85") +
            pa(B, fill="none", stroke=p["o"], stroke_width=5, stroke_linejoin="round") + pa(m, fill="#7d1440", stroke=p["o"], stroke_width=5, stroke_linejoin="round") +
            pa("M-48,-32 C-40,-58 -12,-60 0,-50 C12,-60 40,-58 48,-32 C26,-14 -26,-14 -48,-32Z", fill="#ff7d96") + pa("M0,-49 L0,-32", stroke="#d94f74", stroke_width=4, stroke_linecap="round", fill="none") +
            pa("M-46,-102.500 L-36,-82 L-24,-106 Z M24,-106 L36,-82 L46,-102.500Z", fill="#fff", stroke="#fff", stroke_width=3, stroke_linejoin="round") +
            ey(-38) + ey(38) + blush(-78, -104) + blush(78, -104) +
            pa("M-58,-164 C-50,-172 -36,-172 -28,-166 M28,-166 C36,-172 50,-172 58,-164", fill="none", stroke=p["o"], stroke_width=6, stroke_linecap="round") +
            hat(-4, -190, -7, .95))
def paws(p, s): return nub(-58, 0, -8, p, 1.0) + nub(58, 0, 8, p, 1.0)
def slime_snowy():
    p = PAL["tang"]
    sp = "M0,0 C3,-5 9,-2 8,4 C6,12 -6,12 -10,4 C-14,-8 -2,-17 9,-13 C22,-8 22,10 12,18"
    return (nub(-100, -52, 70, p) + nub(100, -52, -70, p) + g(body(p), "scale(1.05 .95)") +
            pa(sp, fill="none", stroke="#5b2416", stroke_width=6, stroke_linecap="round", transform="translate(-36 -82) scale(1.15)") +
            pa("M52,-96 L26,-84 L52,-72", fill="none", stroke="#5b2416", stroke_width=8, stroke_linecap="round", stroke_linejoin="round") + blush(-66, -56, "#ff4d4d") + blush(68, -56, "#ff4d4d") +
            pa("M-20,-48 C-14,-58 -8,-58 -2,-49 C4,-41 10,-41 16,-52", fill="none", stroke="#5b2416", stroke_width=6, stroke_linecap="round") +
            scarf("#4a9df0", "#2b78cc", "#1b4c8c", 8) + hat(-10, -138, -20, .8) + splat(50, -118, 1.05, 10) + splat(-84, -30, .95, 40) + splat(72, -20, .8, 100) + splat(-2, -172, .7))

RC = dict(star=("#f2304c", "#8d0f28"), bell=("#12a150", "#07562a"), flake=("#2272f0", "#0c3a94"))
def icon(kind, x, y, r, end=False):
    c, d = RC[kind]; k = r/46; o = ""
    if end:
        o += g(el(0, 8, 78, 36, fill="#fff", fill_opacity=".55", stroke="#fff", stroke_width=15) + el(0, 8, 78, 36, fill="none", stroke=c, stroke_width=8), f"translate({n(x)} {n(y)}) scale({k:.3f})")
    if kind == "flake":
        f = flake_d(44); i = "".join(pa(f, fill="none", stroke=s, stroke_width=w, stroke_linecap="round", stroke_linejoin="round") for s, w in [("#fff", 27), (d, 17), (c, 9)]) + ci(0, 0, 6, fill="#fff")
    else:
        dd = star_d(46) if kind == "star" else BELL
        ex = ci(0, 36, 10, fill=c, stroke="#fff", stroke_width=16) + ci(0, 36, 10, fill=c, stroke=d, stroke_width=6) if kind == "bell" else ""
        i = ex + pa(dd, fill="none", stroke="#fff", stroke_width=22, stroke_linejoin="round") + pa(dd, fill=c, stroke=d, stroke_width=10, stroke_linejoin="round")
        i += (pa("M-31,17 L31,17", stroke="#fff", stroke_width=6, fill="none", stroke_linecap="round") if kind == "bell" else "") + ci(0, 0 if kind == "star" else -8, 10, fill="#fff") + ci(0, 0 if kind == "star" else -8, 4.5, fill=d)
    return o + g(i, f"translate({n(x)} {n(y)}) scale({k:.3f})")
def arcs():
    out = []
    for a in ARCS:
        c, d = RC[a["kind"]]
        s = "".join(ci(x, y, r+2.4, fill="#fff") + ci(x, y, r, fill=c) for x, y, r in arc_dots(a))
        s += "".join(icon(a["kind"], x, y, r, t == 1) for x, y, r, t in reversed(arc_reticles(a)))
        out.append(g(s, id=f"arc-{a['kind']}"))
    return "".join(out)

def pine(x, y, s, c="#3aa27e", d="#26806a"):
    o = ""
    for w, t, b in [(62, -90, -18), (50, -128, -58), (36, -164, -100)]:
        o += pa(f"M0,{t-22} C{w*.35},{t+20} {w*.8},{b-10} {w},{b} C{w*.7},{b+12} {w*.4},{b+4} {w*.3},{b+8} C0,{b+16} {-w*.3},{b+12} {-w*.4},{b+6} C{-w*.7},{b+12} {-w*.9},{b+8} {-w},{b} C{-w*.8},{b-10} {-w*.35},{t+20} 0,{t-22}Z", fill=c)
        o += pa(f"M0,{t-22} C{w*.35},{t+20} {w*.8},{b-10} {w},{b} C{w*.7},{b+12} {w*.4},{b+4} {w*.3},{b+8} C{w*.4},{b-20} {w*.2},{t+10} 0,{t-22}Z", fill=d)
        o += pa(f"M0,{t-24} C{w*.3},{t+10} {w*.5},{t+24} {w*.55},{t+32} C{w*.3},{t+24} {w*.2},{t+40} 0,{t+30} C{-w*.2},{t+42} {-w*.35},{t+26} {-w*.6},{t+36} C{-w*.5},{t+24} {-w*.3},{t+10} 0,{t-24}Z", fill="#fff")
    return g(f'<rect x="-9" y="-20" width="18" height="24" rx="4" fill="#8a5a44"/>' + o + el(0, 6, 40, 9, fill="#fff"), f"translate({n(x)} {n(y)}) scale({s})")

b = [f'<rect width="{W}" height="{H}" fill="url(#aSky)"/>', ci(1530, 130, 260, fill="url(#aSun)"), ci(1530, 130, 58, fill="#fffbe4")]
for x, y, s, o in [(420, 170, 1.3, .95), (930, 110, .9, .85), (1250, 200, .7, .8), (1800, 210, 1.1, .9)]:
    b.append(g(pa("M-90,20 C-120,20 -120,-18 -84,-18 C-80,-52 -30,-58 -14,-34 C6,-64 60,-54 60,-20 C96,-24 104,20 72,20Z", fill="#fff"), f"translate({x} {y}) scale({s})", opacity=o))
b += [pa("M-20,340 L-20,262 C120,170 260,170 400,250 C520,190 660,170 800,262 C940,200 1100,190 1240,262 C1400,160 1560,170 1700,240 C1800,205 1880,200 1940,215 L1940,340Z", fill="url(#aHill1)"),
      pa("M-20,350 L-20,300 C200,236 380,262 560,304 C760,250 980,262 1130,306 C1300,262 1560,240 1940,296 L1940,350Z", fill="url(#aHill2)")]
for x, y, s in [(60, 318, .42), (110, 326, .52), (168, 320, .4), (560, 326, .34), (598, 330, .42), (1118, 326, .36), (1152, 332, .46), (1330, 322, .38), (1376, 330, .5), (1430, 326, .4), (1830, 322, .5), (1880, 332, .6)]: b.append(pine(x, y, s, "#5cb99b", "#459f89"))
# cottage
b.append(g('<rect x="-62" y="-60" width="124" height="66" fill="#e9a06c"/><rect x="20" y="-60" width="42" height="66" fill="#d58756"/><rect x="-14" y="-34" width="26" height="40" rx="12" fill="#a4473f"/>'
           '<rect x="-48" y="-44" width="24" height="22" rx="4" fill="#ffe58a"/><rect x="28" y="-44" width="24" height="22" rx="4" fill="#ffe58a"/><rect x="30" y="-128" width="20" height="36" fill="#c06a55"/>' +
           pa("M-86,-54 C-60,-70 -30,-112 0,-118 C30,-112 60,-70 86,-54 C70,-42 60,-56 46,-48 C30,-42 20,-56 0,-48 C-20,-42 -34,-56 -48,-48 C-64,-42 -74,-44 -86,-54Z", fill="#fff") + el(40, -130, 16, 7, fill="#fff") +
           "".join(ci(44+i*9, -150-i*20, 8+i*4, fill="#fff", opacity=.8-i*.2) for i in range(3)), "translate(1010 338) scale(.86)"))
b.append(f'<rect y="345" width="{W}" height="{H-345}" fill="#d9ecfa"/>')
for i, Z in enumerate([60, 30, 20, 14.6, 11, 8.6, 6.7, 5.4, 4.4]):
    d, e = drift(Z, .10 if Z < 20 else .22, i*1.7); t = i/8
    b.append(pa(d, fill=lerp("#d9ecfa", "#fbfeff", t)))
    if i > 1: b.append(pa(e, fill="none", stroke=lerp("#c3def3", "#cfe5f7", t), stroke_width=n(1.5+t*5), stroke_linecap="round"))
b += [pine(400, 408, .5), pine(452, 420, .6), pine(1560, 420, .6), pine(1505, 408, .46)]
for sx, Z0, Z1 in [(195, 10, 26), (1745, 10.6, 24)]:    # hop tracks
    Z = Z0; X = wx(sx, Z0)
    while Z < Z1:
        X *= .995; x, y = P(X, 0, Z); b.append(el(x, y, 700/Z, 190/Z, fill="#bcd8ef") + el(x, y+50/Z, 560/Z, 120/Z, fill="#d6e9f8")); Z += 2.7
for _ in range(60):
    Z = random.uniform(4, 16); x = random.uniform(0, W); y = P(0, 0, Z)[1]; r = 34/Z
    b.append(pa(f"M{n(x)},{n(y-r)} L{n(x+r*.25)},{n(y-r*.25)} L{n(x+r)},{n(y)} L{n(x+r*.25)},{n(y+r*.25)} L{n(x)},{n(y+r)} L{n(x-r*.25)},{n(y+r*.25)} L{n(x-r)},{n(y)} L{n(x-r*.25)},{n(y-r*.25)}Z", fill="#a9d4f5"))
for _ in range(70):
    b.append(ci(random.uniform(0, W), random.uniform(0, 1000), random.choice([2, 3, 3, 5]), fill="#fff", opacity=random.choice([.7, .9])))
def shadow(s, k=.5, dy=0):
    x, y = ground(s); return el(x, y+dy, s["w"]*F/s["Z"]*k, s["w"]*F/s["Z"]*k*.27, fill="#6f9fd6", opacity=".55")
b += [shadow(POP, .68, 4), at(POP, slime_pop(), "slime-pop"), shadow(MID, .42), at(MID, slime_mid(), "slime-bounce", 6), shadow(SNOWY, .56), at(SNOWY, slime_snowy(), "slime-snowy"),
      shadow(BIG, .55), at(BIG, slime_big(), "slime-chomp", -3)]
GIFT = [("#ff5d6c", "#dc3a52", "#ff8c95", "#fff2c9", "#e8c77a", "#8f1d33"), ("#ffd04a", "#eda828", "#ffe58c", "#e8456b", "#b92c50", "#94600a"),
        ("#46c98f", "#27a272", "#86e6b9", "#ffffff", "#c5ddeb", "#0f6146"), ("#5a9cff", "#3a78de", "#93c1ff", "#ffd75e", "#e0a92e", "#1d438f")]
def gift(sx, c):
    B = Box(sx); f, d, t, r, rd, o = c; q = dict(stroke=o, stroke_width=5, stroke_linejoin="round")
    s = poly(B.side, fill=d, **q) + poly(B.rs, fill=rd) + poly(B.front, fill=f, **q)
    x0, y0 = B.front[3]; w = B.front[2][0]-x0
    for i in range(3):
        for j in range(4):
            px, py = x0+w*(j+.5)/4+(12 if i % 2 else -12), y0+45+i*62
            if abs(px-sx) > 34 and x0+14 < px < x0+w-14: s += ci(px, py, 9, fill=t)
    s += poly(B.rf, fill=r) + poly(B.top, fill=t, **q) + poly(B.rx, fill=r) + poly(B.rt, fill=r)
    bx, by = B.bow; bq = dict(stroke=o, stroke_width=5, stroke_linejoin="round")
    bow = (pa("M-8,2 C-30,24 -44,30 -58,28 L-46,44 L-28,40 C-12,30 0,16 4,6Z M8,2 C30,24 44,30 58,28 L46,44 L28,40 C12,30 0,16 -4,6Z", fill=rd, **bq) +
           pa("M0,0 C-20,-46 -72,-56 -78,-26 C-82,2 -30,14 0,0Z M0,0 C20,-46 72,-56 78,-26 C82,2 30,14 0,0Z", fill=r, **bq) + pa("M-14,-6 C-30,-26 -56,-34 -60,-22 C-60,-10 -34,-4 -14,-6Z M14,-6 C30,-26 56,-34 60,-22 C60,-10 34,-4 14,-6Z", fill=rd) + el(0, -2, 15, 13, fill=r, **bq))
    s += g(bow, f"translate({n(bx)} {n(by)})")
    y = B.front[0][1]
    s = el(sx, y+4, 165, 30, fill="#8fb8e2", opacity=".6") + s
    s += pa(f"M{sx-165},{n(y+26)} C{sx-150},{n(y-14)} {sx-105},{n(y-20)} {sx-80},{n(y-4)} C{sx-50},{n(y-18)} {sx-10},{n(y-12)} {sx+10},{n(y)} C{sx+50},{n(y-18)} {sx+90},{n(y-16)} {sx+110},{n(y-2)} C{sx+145},{n(y-12)} {sx+165},{n(y+8)} {sx+170},{n(y+26)}Z", fill="#fff")
    return g(s, id=f"present-{sx}")
b += [gift(x, c) for x, c in zip(PRESENT_X, GIFT)]
xb, yb = P(wx(BIG["x"], PZ1), PH, PZ1)
b.append(g(paws(PAL["pink"], 1), f"translate({n(xb+4)} {n(yb+2)}) scale(1.75)", id="slime-chomp-paws"))
b.append(pa("M-20,1062 C300,1034 700,1074 1000,1052 C1300,1034 1640,1070 1940,1044 L1940,1100 L-20,1100Z", fill="#fff"))
b.append(arcs())
x, y, Z = arc_pt(ARCS[1], .205); x0, y0, _ = arc_pt(ARCS[1], .585)
b.append(g(pa("M-13,-20 C-40,-12 -70,2 -92,22 C-66,16 -34,20 -10,20Z", fill="#8cc6f2", opacity=".9") + ci(0, 0, 24, fill="#fff", stroke="#4a86c4", stroke_width=5) + pa("M20,-10 C26,10 8,26 -14,18 C6,16 16,6 20,-10Z", fill="#bcdaf3") + ci(-8, -9, 4, fill="#dcecf9"), f"translate({n(x)} {n(y)}) rotate(-52) scale(1.25)", id="snowball"))
b.append(label("A - Mochi Morning", "#ffffff", "#b3336b", "#ff8fb8"))
write("A-mochi-morning", defs, b)
