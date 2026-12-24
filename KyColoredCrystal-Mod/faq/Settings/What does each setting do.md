What does each setting do?

Press **F6** to change them in the game. The names below are the ones in the config file.

**Admin**

| Setting | Default | What it does |
|---|---|---|
| Players can change designs | true | On a server: when off, only admins can change the design (colour, opacity, reflection) of built pieces with the KY Brush. Players still see every design. Decided by the server. |
| Free crafting for everybody | false | Pieces of this mod cost nothing for everybody. |

**Admin - KY Brush recipe**

| Setting | Default | What it does |
|---|---|---|
| Crafting station | empty | The crafting station prefab ('piece_workbench'); empty = no station. |
| Station level | 1 | The station level the recipe needs (1 to 10). |
| Amount | 1 | How many one craft makes (items) (1 to 999). |
| Resources | LeatherScraps:2, Wood:2 | The ingredients: item prefab, amount, optional amount per quality level - 'Wood:10, Stone:5'. |

**Brush**

| Setting | Default | What it does |
|---|---|---|
| Colour | #FFFFFF | The colour the KY Brush paints, as a HEX value #RRGGBB (for example #FF0000 is red). White keeps the vanilla colour. |
| Opacity | 0.376 | How solid the painted glass is: 0 is invisible, 1 is fully solid. Vanilla is 0.38. |
| Reflection | 0.9 | How shiny the painted glass is: 0 is dull, 1 is a mirror. Vanilla is 0.9. |
| Paint Mode | Replace | Replace: the brush puts its colour on the piece. Tint: the brush only moves the piece's own colour towards its colour (a share set by Tint Strength), so strokes build up. |
| Tint Strength | 0.35 | How far one tint stroke moves the piece towards the brush colour: 0 changes nothing, 1 replaces it. Only used in Tint mode. |
| Texture | None | Texture of the painted crystal. |
| Glow | false | Painted crystal glows a little in its own colour. It lights up nothing around it. |

**Controls**

| Setting | Default | What it does |
|---|---|---|
| Brush copy colour key | V | Copies the look of the crystal piece you look at into the brush settings (hold the brush). A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy mode key | B | Switches the brush between painting and copying a set of crystal pieces (hold the brush). A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy connected key | H | Set copy: selects every crystal piece joined to the one you look at. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy carry key | G | Set copy: picks up the selection as a preview; press again to go back to selecting. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy turn left key | LeftArrow | Set copy: turns the preview left. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy turn right key | RightArrow | Set copy: turns the preview right. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy more copies key | UpArrow | Set copy: one more copy in the preview. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy fewer copies key | DownArrow | Set copy: one copy fewer. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |
| Set copy direction key | U | Set copy: copies go side by side or on top of each other. A key, with the keys held with it (for example LeftShift+E). Set it to None for no key. |

**DebugLog**

| Setting | Default | What it does |
|---|---|---|
| Enable | false | Writes detailed lines about everything the mod does to the BepInEx log (for bug reports). Leave off while playing normally. |

**General**

| Setting | Default | What it does |
|---|---|---|
| Enable Mod | true | Switches the whole mod on / off while playing. Off: no effects from this mod; things already built stay in the world. |
| Enable Arch Fillers | true | Shows the arch filler pieces in the hammer. Off: they are hidden there; placed ones stay. |
| Enable Copy-Paste | true | The KY Brush can copy a set of placed crystal pieces and build it again. |
| Enable Textures | true | The KY Brush can paint own textures on crystal pieces. |
| Enable Glow | true | The KY Brush can make crystal glow a little. Off: a stroke keeps the piece as it is, glowing or not. |
| Enable Opacity Adjustments | true | The KY Brush changes how solid the glass is. Off: a stroke keeps the piece's own opacity. |
| Enable Reflection Adjustments | true | The KY Brush changes how shiny the glass is. Off: a stroke keeps the piece's own reflection. |
| Crystal walls bear weight | true | Crystal walls (the vanilla one and this mod's own) hold up a building like stone walls do. Off: they carry nothing, as in vanilla. Pieces already placed change after the world is reloaded. Decided by the server. |
