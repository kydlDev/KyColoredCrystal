// BrushPage.cs - the data contract of the Brush tab: what BrushTabView draws.

using System;

namespace KyColoredCrystal.Ui;

/// <summary>
///     The data contract of the Brush tab (colour wheel, tint, glass; a Preview and a Save button per section). Filled
///     by the mod's src/Presentation/Hub/ViewModels/BrushPageModel (game) or by MenuPreview (Unity). Plain data +
///     callbacks, no game types. The tab edits a draft; nothing reaches the settings before a Save.
/// </summary>
internal sealed class BrushPage
{
    internal const string Colour = "colour",
        Tint = "tint",
        Glass = "glass",
        Piece = "piece",
        TextureSection = "texture";

    internal string Hex { get; set; } = "#FFFFFF";
    internal bool TintOnly { get; set; }
    internal float TintStrength { get; set; }
    internal float Opacity { get; set; }
    internal float Reflection { get; set; }

    /// The menu of one piece (middle click): one Preview and Save for everything, only for that piece.
    internal bool HasTarget { get; set; }

    internal bool ShowOpacity { get; set; } = true;
    internal bool ShowReflection { get; set; } = true;
    internal bool ShowGlow { get; set; } = true;
    internal bool Glow { get; set; }
    internal Action<bool> OnGlow { get; set; } = _ => { };
    internal bool ShowTexture { get; set; } = true;

    /// The chosen texture and all of them, as names ("None", "Bubbles", ...); the shown text is
    /// kycoloredcrystal_texture_(name in lower case).
    internal string Texture { get; set; } = "None";

    internal string[] Textures { get; set; } = { "None" };
    internal Action<string> OnTexture { get; set; } = _ => { };
    internal Action<string> OnHex { get; set; } = _ => { };
    internal Action<bool> OnTintOnly { get; set; } = _ => { };
    internal Action<float> OnTintStrength { get; set; } = _ => { };
    internal Action<float> OnOpacity { get; set; } = _ => { };
    internal Action<float> OnReflection { get; set; } = _ => { };

    /// Gets the section id ("colour", "tint", "glass"); shows that section's draft on the piece in view.
    internal Action<string> OnPreview { get; set; } = _ => { };

    /// Gets the section id; saves that section's draft into the settings.
    internal Action<string> OnSave { get; set; } = _ => { };
}
