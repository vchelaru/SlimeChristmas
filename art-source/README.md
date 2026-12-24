# Art source

`build_art.py` writes every `.svg` in `SlimeChristmas/Content/Art`. Run it after changing it:

    python art-source/build_art.py

In every file the middle of the viewBox is the point the game places it by (a slime's feet, a hat's brim).

The game draws only `path`, `rect`, `circle`, `ellipse`, `polygon` and `g`, with gradients. `filter`,
`mask`, `pattern`, `text`, `use` and clip paths are ignored. Group opacity is not blended as one layer.

`mockup/` is the approved mockup the art comes from.
