using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Common;
using TEdit.Terraria.DataModel;

namespace TEdit.Terraria;

public sealed partial class Configuration
{
    public IReadOnlyDictionary<string, TEditColor> GlobalColors { get; } = Data.GlobalColors.AsReadOnly();
    public IReadOnlyDictionary<string, SecretSeedInfo> SecretSeedByCode { get; } = Data.SecretSeedByCode
        .ToDictionary(x => x.Key, x => new SecretSeedInfo(x.Value.Id, x.Value.Code)).AsReadOnly();

    public BackgroundStylesInfo BackgroundStyles { get; } = new(Data.BackgroundStyles);
    public IReadOnlyList<AnglerQuestInfo> AnglerQuests { get; } =
        Snapshot(Data.AnglerQuests.Select(q => new AnglerQuestInfo(q.QuestId, q.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasStarToppers { get; } =
        Snapshot(Data.XmasStarToppers.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasGarlands { get; } =
        Snapshot(Data.XmasGarlands.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasBulbs { get; } =
        Snapshot(Data.XmasBulbs.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasLights { get; } =
        Snapshot(Data.XmasLights.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
}

public sealed record SecretSeedInfo(string Id, string Code);
public sealed record AnglerQuestInfo(int QuestId, int ItemId);

/// <summary>
/// One entry of a Christmas tree decoration list. <see cref="Value"/> is the
/// bit-field value packed into the tree tile's V coordinate, not an item ID.
/// </summary>
public sealed record XmasDecoInfo(int Value, int ItemId);

/// <summary>
/// Describes a background texture that is a sprite sheet (multiple frames in one image).
/// Terraria stores some backgrounds as 2x2 grids or 1x3 vertical strips.
/// </summary>
public sealed record SpriteSheetTextureInfo(int Id, int Columns, int Rows);

/// <summary>
/// A single background style entry. All biome types use the same class
/// with optional properties for biome-specific data.
/// </summary>
public sealed class BackgroundStyleInfo
{
    public int Id { get; }
    public string Name { get; }

    /// <summary>Localization resource key for the display name.</summary>
    public string? Key { get; }

    /// <summary>Arguments for format-string keys (e.g. "Variant {0}").</summary>
    public IReadOnlyList<string>? Args { get; }

    /// <summary>Primary texture indices.</summary>
    public IReadOnlyList<int>? Textures { get; }

    /// <summary>Secondary textures (e.g., mountain layer for forest/snow).</summary>
    public IReadOnlyList<int>? SecondaryTextures { get; }

    /// <summary>Cave underground background index offset.</summary>
    public int? UndergroundIndex { get; }

    /// <summary>Hell bottom layer texture.</summary>
    public int? BottomTexture { get; }

    // Desert biome variants
    public IReadOnlyList<int>? CorruptTextures { get; }
    public IReadOnlyList<int>? HallowTextures { get; }
    public IReadOnlyList<int>? CrimsonTextures { get; }

    internal BackgroundStyleInfo(BackgroundStyle source)
    {
        Id = source.Id;
        Name = source.Name;
        Key = source.Key;
        Args = source.Args?.AsReadOnly();
        Textures = source.Textures?.AsReadOnly();
        SecondaryTextures = source.SecondaryTextures?.AsReadOnly();
        UndergroundIndex = source.UndergroundIndex;
        BottomTexture = source.BottomTexture;
        CorruptTextures = source.CorruptTextures?.AsReadOnly();
        HallowTextures = source.HallowTextures?.AsReadOnly();
        CrimsonTextures = source.CrimsonTextures?.AsReadOnly();
    }
}

/// <summary>
/// Root configuration for background style mappings from backgroundStyles.json.
/// </summary>
public sealed class BackgroundStylesInfo
{
    public string Version { get; }

    // Surface backgrounds
    public IReadOnlyList<BackgroundStyleInfo> TreeStyles { get; }
    public IReadOnlyList<BackgroundStyleInfo> ForestBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> CorruptionBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> JungleBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> SnowBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> HallowBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> CrimsonBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> DesertBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> OceanBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> MushroomBackgrounds { get; }

    // Underground backgrounds
    public IReadOnlyList<BackgroundStyleInfo> UnderworldBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> CaveBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> IceBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> JungleUndergroundBackgrounds { get; }
    public IReadOnlyList<BackgroundStyleInfo> HellBackgrounds { get; }

    /// <summary>
    /// Background textures that are sprite sheets (multiple frames in one image).
    /// Used to determine the correct source rectangle for rendering and previews.
    /// </summary>
    public IReadOnlyList<SpriteSheetTextureInfo> SpriteSheetTextures { get; }

    internal BackgroundStylesInfo(BackgroundStyleConfiguration source)
    {
        Version = source.Version;
        TreeStyles = Configuration.Snapshot(source.TreeStyles.Select(x => new BackgroundStyleInfo(x)));
        ForestBackgrounds = Configuration.Snapshot(source.ForestBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        CorruptionBackgrounds = Configuration.Snapshot(source.CorruptionBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        JungleBackgrounds = Configuration.Snapshot(source.JungleBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        SnowBackgrounds = Configuration.Snapshot(source.SnowBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        HallowBackgrounds = Configuration.Snapshot(source.HallowBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        CrimsonBackgrounds = Configuration.Snapshot(source.CrimsonBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        DesertBackgrounds = Configuration.Snapshot(source.DesertBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        OceanBackgrounds = Configuration.Snapshot(source.OceanBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        MushroomBackgrounds = Configuration.Snapshot(source.MushroomBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        UnderworldBackgrounds = Configuration.Snapshot(source.UnderworldBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        CaveBackgrounds = Configuration.Snapshot(source.CaveBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        IceBackgrounds = Configuration.Snapshot(source.IceBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        JungleUndergroundBackgrounds = Configuration.Snapshot(source.JungleUndergroundBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        HellBackgrounds = Configuration.Snapshot(source.HellBackgrounds.Select(x => new BackgroundStyleInfo(x)));
        SpriteSheetTextures = Configuration.Snapshot(source.SpriteSheetTextures.Select(x => new SpriteSheetTextureInfo(x.Id, x.Columns, x.Rows)));
    }
}
