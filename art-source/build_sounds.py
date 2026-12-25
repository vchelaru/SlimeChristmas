# Writes the sound effects: python art-source/build_sounds.py
# 8-bit style, like sfxr: a square wave that slides in pitch, noise, and a volume that fades out.
import os, wave
import numpy as np

RATE = 44100
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../SlimeChristmas/Content/Audio")

def time(seconds): return np.arange(int(RATE * seconds)) / RATE

def slide(start, end, t, speed):
    """Pitch in Hz that falls or rises quickly at first and then levels off."""
    return end + (start - end) * np.exp(-t * speed)

def square(pitch, duty=.5):
    return np.where(np.cumsum(pitch) / RATE % 1 < duty, 1., -1.)

def sine(pitch): return np.sin(2 * np.pi * np.cumsum(pitch) / RATE)

def noise(pitch, seed):
    """Random steps that change this many times per second, so a lower pitch is a duller noise."""
    steps = (np.cumsum(pitch) / RATE).astype(int)
    return np.random.default_rng(seed).uniform(-1, 1, steps[-1] + 1)[steps]

def fade(t, attack, speed): return np.minimum(1, t / attack) * np.exp(-t * speed)

def soften(sound, cutoff):
    """Low-pass filter."""
    share = 1 - np.exp(-2 * np.pi * cutoff / RATE)
    out, last = np.empty_like(sound), 0.
    for i, value in enumerate(sound):
        last += share * (value - last)
        out[i] = last
    return out

def write(name, sound, peak):
    """peak is the loudest point, where 1 is as loud as a file can be."""
    tail = int(RATE * .01)
    sound[-tail:] *= np.linspace(1, 0, tail)
    # Squeezing the spikes makes the rest louder.
    sound = np.tanh(sound / np.abs(sound).max() * 2)
    sound = sound / np.abs(sound).max() * peak
    with wave.open(os.path.join(OUT, name + ".wav"), "wb") as file:
        file.setnchannels(1)
        file.setsampwidth(2)
        file.setframerate(RATE)
        file.writeframes((sound * 32767).astype("<i2").tobytes())

def throw():
    # A short, soft swish.
    t = time(.16)
    return soften(noise(slide(9000, 2500, t, 14), 1), 2600) * fade(t, .03, 22)

def hit():
    # A thump with a crunch of snow on top.
    t = time(.2)
    return .8 * sine(slide(420, 90, t, 32)) * fade(t, .002, 17) + .3 * square(slide(420, 90, t, 32)) * fade(t, .002, 28) + .6 * soften(noise(slide(12000, 2000, t, 25), 2), 5000) * fade(t, .001, 30)

def defeat():
    # The same thump, then a pop that rises in three quick steps.
    t = time(.42)
    notes = np.select([t < .07, t < .14], [392., 523.25], 783.99)
    pop = square(notes, .25) * np.minimum(1, t / .004) * np.exp(-np.maximum(0, t - .14) * 13)
    thump = np.zeros_like(t)
    start = hit()
    thump[:len(start)] = start
    return thump + .38 * soften(pop, 4500)

def chomp():
    # Jaws slam into the box, then cardboard cracks and tears for as long as they close.
    t = time(.3)
    slam = sine(slide(240, 65, t, 22)) * fade(t, .002, 13)
    growl = soften(square(slide(150, 60, t, 14), .35), 900) * fade(t, .002, 16)
    # Many small breaks at random moments, most of them early.
    random = np.random.default_rng(7)
    cracks = np.zeros_like(t)
    for start in np.concatenate([[0., .02], .015 + .2 * random.random(16) ** 1.4]):
        since = t - start
        cracks += random.uniform(.5, 1) * (since >= 0) * np.exp(-np.maximum(0, since) * random.uniform(90, 220))
    tearing = soften(noise(slide(9000, 3000, t, 9), 5), 2400) * cracks * np.exp(-t * 7)
    return .8 * slam + .7 * growl + 2.4 * tearing

def powerup():
    # Five quick notes going up, the last one ringing out.
    t = time(.6)
    step = np.minimum(4, (t / .065).astype(int))
    pitch = np.array([523.25, 659.25, 783.99, 1046.5, 1318.5])[step]
    since = t - step * .065
    return soften(square(pitch, .25) + .5 * sine(pitch), 6000) * np.minimum(1, since / .003) * np.exp(-since * np.where(step < 4, 6, 8))

os.makedirs(OUT, exist_ok=True)
write("throw", throw(), .45)
write("chomp", chomp(), .8)
write("powerup", powerup(), .8)
write("hit", hit(), .95)
write("defeat", defeat(), .95)
