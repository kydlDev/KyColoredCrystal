# Changelog

## 1.0.0
- First release.
- KY Brush: a hand-held brush (leather scraps and wood, no crafting station) that paints the vanilla crystal wall and every piece of this mod. Colour wheel, RGB sliders, brightness and hex field, opacity and reflection on one Brush tab, with Preview and Save.
- Mouse-1 paints piece after piece with the design saved in F6; Mouse-3 opens a menu for only the piece you look at.
- Replace mode puts the brush colour on a piece; Tint mode colours the original glass as strong as you set, and painting again adds nothing.
- Eight textures: Bubbles and Stars (both move), Frosted, Cracked, Chipped, Faceted, Stained crystal and Honeycomb.
- Glow: crystal can shine a little in its own colour, on or off per piece, without a light source.
- Copy key (default V) copies the whole design of the piece you look at into the brush.
- Set copy (default B): select placed crystal pieces, carry them as a preview, turn and multiply them, and build them again for their normal cost.
- 17 crystal walls in the hammer's KY-Items tab: sizes 4x4, 3x3, 2x2, 1x1, 0.5x0.5 and 0.25x0.25 in 100, 50 and 25 percent thickness (the vanilla wall is the 1x1 at 100 percent).
- 24 crystal fillers, one for each of the 8 vanilla arch pieces in three thicknesses, fitted to the arch opening.
- Crystal walls bear weight like stone walls and can be stacked 16 m high in every size and thickness (setting, on by default; pieces already built change after a world reload).
- A broken crystal piece returns what was paid when it was built.
- Switches in the config for arch fillers, set copy, textures, glow, opacity and reflection; all keys can be changed.
- Gamepad support: every action of the brush has a gamepad combo (hold LT + LB and press a button), in its own config category and F6 tab. Not tested with a real controller yet.
- Admin options: players can change designs (off: only admins repaint) and free crafting of this mod's pieces for everybody.
- The mod has to be on the server or host and is optional for the other players: those without it see the vanilla wall.
- Unit tests: 204
- Integration tests: 100
- TestLab tests: 21
- Visual tests: 4

### Changed
- The code that starts the mod, adds its F6 page and reads the settings of older versions comes from KydlCore 1.3.0 instead of an own copy. Nothing changes while you play.
