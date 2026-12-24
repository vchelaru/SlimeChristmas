"""Shared scene layout + perspective for the three mockups. Art lives in a.py / b.py / c.py."""
import math, random, subprocess, os, sys
W, H, HY, F, CAM = 1920, 1080, 330, 1000, 3.0   # horizon y, focal length, camera height
OUT = os.path.dirname(os.path.abspath(__file__))

def P(X, Y, Z): return 960 + F*X/Z, HY + F*(CAM-Y)/Z
def wx(sx, Z): return (sx-960)*Z/F          # world X that lands on screen x at depth Z
def n(v): return f"{v:.1f}".rstrip('0').rstrip('.')
def pts(ps): return " ".join(f"{n(x)},{n(y)}" for x, y in ps)
def poly(ps, **k): return f'<polygon points="{pts(ps)}" {attrs(k)}/>'
def attrs(k): return " ".join(f'{a.replace("_","-")}="{v}"' for a, v in k.items())
def el(cx, cy, rx, ry, **k): return f'<ellipse cx="{n(cx)}" cy="{n(cy)}" rx="{n(rx)}" ry="{n(ry)}" {attrs(k)}/>'
def ci(cx, cy, r, **k): return f'<circle cx="{n(cx)}" cy="{n(cy)}" r="{n(r)}" {attrs(k)}/>'
def pa(d, **k): return f'<path d="{d}" {attrs(k)}/>'
def g(inner, tf="", **k): return f'<g {attrs(k)}{" " if k else ""}transform="{tf}">{inner}</g>' if tf else f'<g {attrs(k)}>{inner}</g>'

def lerp(c1, c2, t):
    a = [int(c1[i:i+2], 16) for i in (1, 3, 5)]; b = [int(c2[i:i+2], 16) for i in (1, 3, 5)]
    return "#" + "".join(f"{round(x+(y-x)*t):02x}" for x, y in zip(a, b))

def drift(Z, amp, seed):
    """A snow ridge at depth Z, closed down to the bottom of the screen."""
    ps = []
    for i in range(0, 49):
        sx = -20 + i*(W+40)/48; X = wx(sx, Z)
        y = amp*(math.sin(X*0.55+seed)+0.5*math.sin(X*1.3+seed*2.1))
        ps.append((sx, P(X, y, Z)[1]))
    d = f"M{n(ps[0][0])},{n(ps[0][1])}"
    for i in range(1, len(ps)-1):
        mx, my = (ps[i][0]+ps[i+1][0])/2, (ps[i][1]+ps[i+1][1])/2
        d += f" Q{n(ps[i][0])},{n(ps[i][1])} {n(mx)},{n(my)}"
    return d + f" L{W+20},{H+20} L-20,{H+20}Z", d

# ---- the shared moment: (screen x, depth Z, height Y, world width)
POP   = dict(x=1330, Z=13.0, Y=0,    w=2.05)
MID   = dict(x=195,  Z=9.0,  Y=0.95, w=2.0)
SNOWY = dict(x=1745, Z=9.0,  Y=0,    w=2.1)
BIG   = dict(x=705,  Z=5.7,  Y=0.42, w=2.2)
PRESENT_X = [235, 700, 1220, 1690]
PZ0, PZ1, PW, PH = 4.3, 5.2, 1.12, 0.92
ARCS = [dict(kind="star", sx=510, tx=335, tz=8.3, peak=1.95),
        dict(kind="bell", sx=905, tx=1205, tz=11.6, peak=2.1),
        dict(kind="flake", sx=1400, tx=1588, tz=8.1, peak=1.95)]

def at(s, inner, name, rot=0):
    """Place a slime drawn in local units (200 wide, feet at 0,0, y up is negative)."""
    X = wx(s["x"], s["Z"]); x, y = P(X, s["Y"], s["Z"]); k = s["w"]*F/s["Z"]/200
    return g(inner, f"translate({n(x)} {n(y)}) rotate({rot}) scale({k:.3f})", id=name)
def ground(s): return P(wx(s["x"], s["Z"]), 0, s["Z"])

def arc_pt(a, t):
    Z0 = 3.75; X0, X1 = wx(a["sx"], Z0), wx(a["tx"], a["tz"])
    Z = Z0+(a["tz"]-Z0)*t
    return (*P(X0+(X1-X0)*t, 0.35*(1-t)+4*a["peak"]*t*(1-t), Z), Z)
TS = [.12, .30, .52, .77, 1.0]
def arc_reticles(a):
    out = []
    for t in TS:
        x, y, Z = arc_pt(a, t); out.append((x, y, max(20, 190/Z), t))
    return out
def arc_dots(a, skip=1.12):
    out = []; rs = arc_reticles(a)
    last = None
    for i in range(400):
        t = i/400; x, y, Z = arc_pt(a, t); r = max(2.6, 26/Z)
        if last and math.hypot(x-last[0], y-last[1]) < r*4.6: continue
        last = (x, y)
        if any(math.hypot(x-c[0], y-c[1]) < c[2]*skip+r for c in rs): continue
        if y < H+5: out.append((x, y, r))
    return out

def star_d(r, inner=.52, k=5, rot=-90):
    return "M"+" L".join(f"{n(r*(1 if i%2==0 else inner)*math.cos(math.radians(rot+i*180/k)))},{n(r*(1 if i%2==0 else inner)*math.sin(math.radians(rot+i*180/k)))}" for i in range(2*k))+"Z"
BELL = "M0,-42 C25,-42 32,-22 32,-3 C32,14 36,20 44,29 L-44,29 C-36,20 -32,14 -32,-3 C-32,-22 -25,-42 0,-42Z"
def flake_d(r):
    d = ""
    for i in range(6):
        a = math.radians(60*i-90); c, s = math.cos(a), math.sin(a)
        def q(u, v): return f"{n(r*(u*c-v*s))},{n(r*(u*s+v*c))}"
        d += f"M0,0 L{q(1,0)} M{q(.88,.3)} L{q(.58,0)} L{q(.88,-.3)} "
    return d.strip()

class Box:
    """A present in true projection: front, top and (off-centre) one side."""
    def __init__(s, sx, h=PH, w=PW):
        cx = wx(sx, PZ0); s.h = h; s.l, s.r = cx-w/2, cx+w/2; s.sx = sx; s.w = w
        zl, zr = PZ0, PZ1
        q = lambda X, Y, Z: P(X, Y, Z)
        s.front = [q(s.l, 0, zl), q(s.r, 0, zl), q(s.r, h, zl), q(s.l, h, zl)]
        s.top = [q(s.l, h, zl), q(s.r, h, zl), q(s.r, h, zr), q(s.l, h, zr)]
        e = s.r if cx < 0 else s.l
        s.side = [q(e, 0, zl), q(e, 0, zr), q(e, h, zr), q(e, h, zl)]
        m, b = cx, .1
        s.rf = [q(m-b, 0, zl), q(m+b, 0, zl), q(m+b, h, zl), q(m-b, h, zl)]
        s.rt = [q(m-b, h, zl), q(m+b, h, zl), q(m+b, h, zr), q(m-b, h, zr)]
        zm = (zl+zr)/2
        s.rx = [q(s.l, h, zm-b), q(s.r, h, zm-b), q(s.r, h, zm+b), q(s.l, h, zm+b)]
        s.rs = [q(e, 0, zm-b), q(e, 0, zm+b), q(e, h, zm+b), q(e, h, zm-b)]
        s.lid = [q(s.l-.03, h-.2, zl-.02), q(s.r+.03, h-.2, zl-.02), q(s.r+.03, h, zl-.02), q(s.l-.03, h, zl-.02)]
        s.bow = q(m, h, zm)

def label(txt, bg, fg, stroke="none"):
    w = 44+len(txt)*17.2
    return (f'<g id="label"><rect x="28" y="26" width="{n(w)}" height="58" rx="29" fill="{bg}" stroke="{stroke}" stroke-width="3"/>'
            f'<text x="{n(28+w/2)}" y="65" font-family="Segoe UI, Arial, sans-serif" font-weight="700" font-size="30" text-anchor="middle" fill="{fg}">{txt}</text></g>')

def write(name, defs, body):
    svg = f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H}" width="{W}" height="{H}">\n<defs>{defs}</defs>\n' + "\n".join(body) + "\n</svg>\n"
    p = os.path.join(OUT, name+".svg"); open(p, "w", encoding="utf8").write(svg)
    edge = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
    png = os.path.join(OUT, name+".png")
    if os.path.exists(png): os.remove(png)
    html = os.path.join(OUT, "_"+name+".html")
    open(html, "w", encoding="utf8").write(f'<!doctype html><meta charset=utf8><style>*{{margin:0}}body{{overflow:hidden}}svg{{display:block}}</style>{svg}')
    subprocess.run([edge, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--no-first-run", f"--user-data-dir={os.path.join(OUT,'_prof')}",
        f"--window-size={W},{H}", "--force-device-scale-factor=1", f"--screenshot={png}", "file:///"+html.replace("\\", "/").replace(" ", "%20")],
        timeout=60, creationflags=0x4000 | 0x08000000, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    os.remove(html)
    print(png, os.path.getsize(png) if os.path.exists(png) else "MISSING", len(svg))

def lin(i, stops, x1=0, y1=0, x2=0, y2=1):
    return f'<linearGradient id="{i}" x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}">'+"".join(f'<stop offset="{o}" stop-color="{c}"'+(f' stop-opacity="{a[0]}"' if a else "")+"/>" for o, c, *a in stops)+"</linearGradient>"
def rad(i, stops, cx=.5, cy=.5, r=.5):
    return f'<radialGradient id="{i}" cx="{cx}" cy="{cy}" r="{r}">'+"".join(f'<stop offset="{o}" stop-color="{c}"'+(f' stop-opacity="{a[0]}"' if a else "")+"/>" for o, c, *a in stops)+"</radialGradient>"
