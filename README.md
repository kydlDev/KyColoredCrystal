# KyColoredCrystal

Recolour crystal walls with a brush and a colour wheel, and build with more crystal: walls in more sizes and thicknesses, and glass for the vanilla arches.

*Inspired by the mod `ColoredCrystalGlass` by `bid`; it contains no code from it.*

## Features
- **KY Brush** (2 Leather scraps and 2 Wood, no station): paints the vanilla crystal wall and every piece of this mod. Colour, opacity and reflection, with a preview.
- **Replace or Tint:** put your colour on the glass, or tint the original as strong as you like.
- **Eight textures:** Bubbles and Stars (both move), Frosted, Cracked, Chipped, Faceted, Stained crystal and Honeycomb. They run on over neighbouring pieces.

  ![The eight textures](https://raw.githubusercontent.com/kydlDev/KyColoredCrystal/main/KyColoredCrystal-Mod/images/Textures.jpg)

- **Glow** in the crystal's own colour. It is not a light source, so it stays cheap.

  ![Glowing and plain crystal at night](https://raw.githubusercontent.com/kydlDev/KyColoredCrystal/main/KyColoredCrystal-Mod/images/Glow.jpg)

- **Copy a design** from one piece to others, or **copy whole sets**: up to 200 pieces and 10 copies at once, for their normal cost.
- **17 more crystal walls**, from 4 m down to 0.25 m, in full, half and quarter thickness.
- **Arch fillers** for all 8 vanilla arches in three thicknesses.

  ![Glass under two vanilla arches](https://raw.githubusercontent.com/kydlDev/KyColoredCrystal/main/KyColoredCrystal-Mod/images/ArchFillers.jpg)

- **Strong walls:** crystal carries weight like stone and stacks 16 m high.

  ![Crystal towers that hold themselves up](https://raw.githubusercontent.com/kydlDev/KyColoredCrystal/main/KyColoredCrystal-Mod/images/Towers.jpg)

- A broken piece gives back what was paid for it.

## How to paint
1. Craft the KY Brush and take it in hand.
2. Press **F6**, open the Brush tab, choose a colour and press **Save**.
3. Close the menu and click the pieces.

| Key | With the brush | In set copy |
|---|---|---|
| Mouse-1 | Paint the piece | Select a piece, or build the set you carry |
| Mouse-3 | Design only this piece | |
| V | Copy its design into the brush | |
| B | Switch to set copy | Switch back to painting |
| H | | Select every joined piece |
| G | | Carry the selection, or go back |
| Left / Right | | Turn the preview |
| Up / Down | | One copy more or fewer |
| U | | Copies side by side or on top |

On a gamepad hold **LT + LB** and press X (copy design), Y (set copy), A (joined pieces), B (carry), the D-pad (turn, copies) or R3 (direction). Not tested with a real controller yet. All keys and buttons can be changed in F6.

The new pieces are in the hammer's **KY-Items** category. They cost crystal and need a workbench.

## Settings
Press **F6** and pick KyColoredCrystal, or edit `BepInEx/config/com.kydldev.KyColoredCrystal.cfg`.

- **General:** one switch each for the mod, arch fillers, set copy, textures, glow, opacity, reflection and weight bearing.
- **Brush:** colour, opacity, reflection, Replace or Tint, texture and glow.
- **Admin:** whether players may repaint built pieces, and whether the pieces of this mod are free. The server decides both, and the weight bearing.
- **DebugLog:** detailed log lines for bug reports.

The FAQ on the mod page explains every setting and answers the how-to and troubleshooting questions.

## Multiplayer
**The server (or the host) needs the mod** and KydlCore. For the other players it is optional: without it they see the vanilla wall, but the new pieces are invisible to them and can be walked through. So it is best if everybody nearby has it, in the same version as the server.

**Do not open a world without the mod once it has pieces of this mod:** the game then deletes the new pieces near you for good. Make a backup before you remove the mod.

---

![KydlDev](https://raw.githubusercontent.com/kydlDev/.github/main/branding/KydlDev-banner-960x240.png)

## Get help and stay in touch
Questions, bug reports, ideas or mod requests? Come say hi in the **KydlDev Discord**: **https://discord.gg/tX2CcTNC4W**
Everyone is welcome, and it is the quickest way to reach me. Source code and issues: https://github.com/kydlDev