using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

/// <summary>
/// Describes a background texture that is a sprite sheet (multiple frames in one image).
/// Terraria stores some backgrounds as 2x2 grids or 1x3 vertical strips.
/// </summary>
public sealed class SpriteSheetTextureData
{
    /// <summary>Background texture index.</summary>
    public int Id { get; init; }

    /// <summary>Number of columns in the sprite sheet.</summary>
    public int Columns { get; init; } = 1;

    /// <summary>Number of rows in the sprite sheet.</summary>
    public int Rows { get; init; } = 1;
}

/// <summary>
/// A single background style entry. All biome types use the same class
/// with optional properties for biome-specific data.
/// </summary>
public sealed class BackgroundStyleData
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    /// <summary>Localization resource key for the display name.</summary>
    public string? Key { get; init; }

    /// <summary>Arguments for format-string keys (e.g. "Variant {0}").</summary>
    public ImmutableArray<string>? Args { get; init; }

    /// <summary>Primary texture indices.</summary>
    public ImmutableArray<int>? Textures { get; init; }

    /// <summary>Secondary textures (e.g., mountain layer for forest/snow).</summary>
    public ImmutableArray<int>? SecondaryTextures { get; init; }

    /// <summary>Cave underground background index offset.</summary>
    public int? UndergroundIndex { get; init; }

    /// <summary>Hell bottom layer texture.</summary>
    public int? BottomTexture { get; init; }

    // Desert biome variants
    public ImmutableArray<int>? CorruptTextures { get; init; }
    public ImmutableArray<int>? HallowTextures { get; init; }
    public ImmutableArray<int>? CrimsonTextures { get; init; }
}

/// <summary>
/// Root configuration for background style mappings from backgroundStyles.json.
/// </summary>
internal sealed class BackgroundStyleCatalogData
{
    public string Version { get; init; } = string.Empty;

    // Surface backgrounds
    public ImmutableArray<BackgroundStyleData> TreeStyles { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> ForestBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> CorruptionBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> JungleBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> SnowBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> HallowBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> CrimsonBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> DesertBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> OceanBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> MushroomBackgrounds { get; init; } = [];

    // Underground backgrounds
    public ImmutableArray<BackgroundStyleData> UnderworldBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> CaveBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> IceBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> JungleUndergroundBackgrounds { get; init; } = [];
    public ImmutableArray<BackgroundStyleData> HellBackgrounds { get; init; } = [];

    /// <summary>
    /// Background textures that are sprite sheets (multiple frames in one image).
    /// Used to determine the correct source rectangle for rendering and previews.
    /// </summary>
    public ImmutableArray<SpriteSheetTextureData> SpriteSheetTextures { get; init; } = [];
}
