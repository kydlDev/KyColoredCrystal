# Changelog

## 1.0.0
- First release.
- KY Brush: a hand-held brush (leather scraps and wood, no crafting station) that paints crystal walls and arch fillers with any colour. Colour wheel, RGB sliders, brightness and hex field on one Brush tab, with Preview and Save per section.
- Replace mode puts the brush colour on a piece; Tint mode moves the piece's own colour towards the brush colour a little per stroke. Opacity and reflection can be set too.
- Copy key (default V) copies the look of the piece you look at into the brush.
- 17 own crystal walls in the hammer's KY-Items tab: sizes 4x4, 3x3, 2x2, 1x1, 0.5x0.5 and 0.25x0.25 in 100, 50 and 25 percent thickness (the vanilla wall is the 1x1 at 100 percent).
- 24 crystal fillers, one for each vanilla stone and wood arch piece in three thicknesses, fitted to the arch opening.
- Admin options: crystal walls bear weight like stone walls (on by default, applies to newly built pieces and after a world reload), and players can change designs of built pieces (off: only admins repaint).
- Crystal pieces are optional on clients: players without the mod see the vanilla wall.
- Unit tests: 112
- Integration tests: 91
- TestLab tests: 11
- Visual tests: 2
- Tested in game with the full TestLab suite (11 tests, run g16c 2026-12-21: all green, 3 consecutive full runs).