using System.Collections.Frozen;
using System.Collections.Immutable;
using TEdit.Common;

namespace TEdit.Refactor.Terraria.DataModel;

internal sealed class ConfigurationData
{
    public required FrozenDictionary<string, uint> GameVersionToSaveVersion { get; init; }
    public required ImmutableArray<VersionData> SaveVersions { get; init; }

    public required ImmutableArray<TileData> Tiles { get; init; }
    public required FrozenSet<TileType> NotSolidTiles { get; init; }
    public required ImmutableArray<WallData> Walls { get; init; }
    public required ImmutableArray<PaintData> Paints { get; init; }
    public required FrozenDictionary<ItemType, DyeData> DyeByItemId { get; init; }
    public required FrozenDictionary<string, TEditColor> GlobalColors { get; init; }

    public required ImmutableArray<ItemData> Items { get; init; }
    public required ImmutableArray<ItemData?> ItemById { get; init; }
    public required FrozenDictionary<string, string> ItemKeyByName { get; init; }
    public required FrozenDictionary<TileType, ItemType> ItemByTile { get; init; }
    public required FrozenDictionary<WallType, ItemType> ItemByWall { get; init; }
    public required FrozenDictionary<BannerType, ItemData> ItemByTally { get; init; }
    public required ImmutableArray<PrefixData> Prefixes { get; init; }
    public required ImmutableArray<AnglerQuestData> AnglerQuests { get; init; }
    public required ChristmasTreeData ChristmasTree { get; init; }

    public required ImmutableArray<NpcData> Npcs { get; init; }
    public required FrozenDictionary<NpcType, NpcData> NpcById { get; init; }
    public required FrozenDictionary<string, NpcType> NpcIdByName { get; init; }
    public required ImmutableArray<BestiaryNpcData> BestiaryNpcs { get; init; }
    public required FrozenDictionary<NpcType, BestiaryNpcData> BestiaryNpcById { get; init; }
    public required FrozenDictionary<string, BestiaryNpcData> BestiaryNpcByBestiaryId { get; init; }

    public required BackgroundStyleCatalogData BackgroundStyles { get; init; }
    public required FrozenDictionary<string, string> SecretSeedIdByCode { get; init; }
    public required MorphModeData SafeConvert { get; init; }
    public required MorphModeData GenerateBiome { get; init; }

    public required ImmutableArray<string> SupportedLocales { get; init; }
    public required FrozenDictionary<string, string> CultureMapping { get; init; }
    public required FrozenDictionary<string, string> FrameItemNameAliases { get; init; }
}
