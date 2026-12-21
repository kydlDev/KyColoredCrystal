// MaterialRole.cs - which part of the crystal look a material takes.

namespace KyColoredCrystal.Features.Look.Domain;

/// <summary>The part a material plays in a crystal piece (see <see cref="CrystalLookRules.RoleOf" />).</summary>
internal enum MaterialRole
{
    /// <summary>Not a crystal material (snow, effects): left alone.</summary>
    None,

    /// <summary>The near, translucent glass: colour, opacity and reflection.</summary>
    Glass,

    /// <summary>The far (LOD) material, opaque: colour only.</summary>
    Far
}
