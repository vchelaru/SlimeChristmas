# Slime Christmas

Stop the slimes from eating the presents. Aim with the mouse, left click to throw a snowball.
Or aim with up to three Wii remotes: B (the trigger) or A throws, and + pauses. Press Start with the mouse to play with the mouse, or with a remote to play with every remote that is connected.

Needs the FlatRedBall2 repo cloned next to this one.

    dotnet run --project SlimeChristmas

To check the Wii remotes, or to find out how to connect them:

    dotnet run --project WiiRemoteTest

Edit `SlimeChristmas/Content/tuning.json` while the game runs to change speeds, hits, gravity, remote aiming, volume and so on. `art-source/build_sounds.py` makes the sound effects.
