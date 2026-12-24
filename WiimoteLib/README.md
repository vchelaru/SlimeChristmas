# WiimoteLib

The parts of [BrianPeek/WiimoteLib](https://github.com/BrianPeek/WiimoteLib) (commit 34516b5, MIT, see `LICENSE`)
that this game needs, changed for .NET 10 and current Windows:

- Also finds the newer remotes (product id 0x0330, RVL-CNT-01-TR).
- Turns the infrared camera on when it connects, checks that it reports, and restarts it if it stops.
- Writes reports at their exact size, on the interrupt channel only. The newer remotes ignore the control channel.
- Reads and writes in the background and never throws into the game.
- Extensions (Nunchuk, Balance Board and so on), calibration and the other report types are left out.
