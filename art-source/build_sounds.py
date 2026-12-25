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
    # Two quick crunches, the teeth going in and then meeting, over a dull bite.
    t = time(.15)
    second = np.maximum(0, t - .045)
    crunch = soften(noise(slide(7000, 1500, t, 20), 3), 3200)
    return crunch * (.7 * fade(t, .001, 90) + (t >= .045) * fade(second, .001, 45)) + .5 * square(slide(260, 110, t, 30), .3) * fade(t, .002, 40)

os.makedirs(OUT, exist_ok=True)
write("throw", throw(), .45)
write("chomp", chomp(), .55)
write("hit", hit(), .95)
write("defeat", defeat(), .95)
