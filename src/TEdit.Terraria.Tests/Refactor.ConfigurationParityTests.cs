extern alias Refactor;
#nullable enable
using System.Collections;
using System.Reflection;
using Shouldly;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Loaders;
using TEdit.Terraria.Objects;
using NewTileType = Refactor::TEdit.Terraria.TileType;
using Old = TEdit.Terraria.WorldConfiguration;

namespace TEdit.Terraria.Tests;

// TEMPORARY migration tests (b145edd0). Remove with the linked legacy readers after migration.
[NotInParallel]
public class ConfigurationParityTests
{
    private static Configuration Load(string locale = "en-US")
    {
        Old.Reset();
        Old.Initialize(locale);
        return Configuration.Default.WithLocale(locale);
    }

    private static void Same(object? expected, object? actual, string path)
    {
        if (expected is Enum left && actual is Enum right)
        {
            Same(left.ToString(), right.ToString(), path + ".Name");
            Same(Convert.ToInt64(left), Convert.ToInt64(right), path + ".Value");
            return;
        }
        if (actual is Enum enumValue && expected is byte or ushort or int)
            actual = Convert.ChangeType(enumValue, expected.GetType());
        if (expected == null || actual == null || expected is string || expected.GetType().IsValueType)
        {
            if (!Equals(expected, actual))
                throw new InvalidOperationException($"{path}: expected {expected ?? "null"}, got {actual ?? "null"}");
            return;
        }
        if (expected is IDictionary map)
        {
            var other = (IDictionary)actual;
            Same(map.Count, other.Count, path + ".Count");
            foreach (var key in map.Keys)
            {
                if (!other.Contains(key)) throw new InvalidOperationException($"{path}: missing {key}");
                Same(map[key], other[key], $"{path}[{key}]");
            }
            return;
        }
        if (expected is IEnumerable sequence)
        {
            using var it = ((IEnumerable)actual).Cast<object?>().GetEnumerator();
            int i = 0;
            foreach (var entry in sequence)
            {
                if (!it.MoveNext()) throw new InvalidOperationException($"{path}: missing row {i}");
                Same(entry, it.Current, $"{path}[{i++}]");
            }
            if (it.MoveNext()) throw new InvalidOperationException($"{path}: unexpected row {i}");
            return;
        }
        foreach (var property in expected.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (property.Name == "LocalizedName" || expected is BackgroundStyleConfiguration && property.Name.EndsWith("ById")) continue;
            if (expected is TileProperty or WallProperty && !property.CanWrite && property.PropertyType == typeof(string)) continue;
            var name = property.Name switch
            {
                "Id" when actual is ContentDefinition or FrameInfo or BestiaryNpcInfo or BackgroundStyleInfo or SpriteSheetTextureInfo => "Type",
                "TextureId" => nameof(ItemInfo.TextureType),
                "BannerId" => nameof(BestiaryNpcInfo.BannerType),
                "SourceIds" => "SourceTypes",
                "TargetTileId" => nameof(MorphSpriteReplacementInfo.TargetTileType),
                "TileId" => nameof(MorphGroupVariantInfo.TileType),
                "EvilId" or "SkyId" or "DirtId" or "RockId" or "DeepRockId" or "HellId" => property.Name[..^2] + "Type",
                _ => property.Name
            };
            var target = actual.GetType().GetProperty(name)
                ?? throw new InvalidOperationException($"{path}: missing {property.Name}");
            object? value = (actual, name) switch
            {
                (TileInfo tile, nameof(TileInfo.Type)) => tile.Id,
                (TileInfo { MergeWithAll: true }, nameof(TileInfo.MergeWith)) => -1,
                (WallInfo { BlendType: null }, nameof(WallInfo.BlendType)) => -1,
                _ => target.GetValue(actual)
            };
            Same(property.GetValue(expected), value, path + "." + property.Name);
        }
    }

    [Test]
    public void AllDefinitionsAndTypeIndexes()
    {
        var c = Load();
        Same(Old.TileProperties, c.Tiles, "Tiles");
        Same(Old.WallProperties, c.Walls, "Walls");
        Same(Old.ItemProperties, c.Items, "Items");
        Same(Old.PaintProperties, c.Paints, "Paints");
        Same(Old.NpcById.Values, c.Npcs, "Npcs");
        Same(JsonDataLoader.LoadListFromResource<PrefixData>("prefixes.json"), c.Prefixes, "Prefixes");
        Same(Old.DyeColorById.Values.Select(x => (x.ItemId, x.Name, x.Color)),
            c.Dyes.Select(x => ((int)x.Type, x.Name, x.Color)), "Dyes");
        Same(Old.ItemLookupTable, c.Items.ToDictionary(x => (int)x.Type), "ItemLookupTable");
        Same(Old.NpcById, c.Npcs.ToDictionary(x => (int)x.Type), "NpcById");
        Same(Old.NpcNames, c.Npcs.ToDictionary(x => (int)x.Type, x => x.Name), "NpcNames");
        foreach (var (name, npcType) in Old.NpcIds) Same(npcType, c.GetNpcType(name), name);
        foreach (var kind in Enum.GetValues<ContentKind>())
        {
            IEnumerable<ContentDefinition> list = kind switch
            {
                ContentKind.Tile => c.Tiles,
                ContentKind.Wall => c.Walls,
                ContentKind.Item => c.Items,
                ContentKind.Npc => c.Npcs,
                ContentKind.Prefix => c.Prefixes,
                ContentKind.Paint => c.Paints,
                ContentKind.Dye => c.Dyes,
                _ => throw new ArgumentOutOfRangeException()
            };
            foreach (var entry in list)
            {
                ContentDefinition? found = entry switch
                {
                    TileInfo x => c.GetTile(x.Type!.Value),
                    WallInfo x => c.GetWall(x.Type),
                    ItemInfo x => c.GetItem(x.Type),
                    NpcInfo x => c.GetNpc(x.Type),
                    PrefixInfo x => c.GetPrefix(x.Type),
                    PaintInfo x => c.GetPaint(x.Type),
                    DyeInfo x => c.GetDye(x.Type),
                    _ => null
                };
                if (entry.Kind != kind || !ReferenceEquals(entry, found) || c.Get(entry.Kind, entry.Id)?.Key != entry.Key)
                    throw new InvalidOperationException($"{kind}[{entry.Id}]");
            }
            c.Get(kind, int.MaxValue).ShouldBeNull();
        }
    }

    [Test]
    public void ItemFiltersTallyAndPlacement()
    {
        var c = Load();
        void Category(Dictionary<int, ItemProperty> expected, Func<ItemInfo, bool> filter, string label) =>
            Same(expected, c.Items.Where(filter).ToDictionary(x => (int)x.Type), label);
        Category(Old.ArmorHeadItems, x => x.Head.HasValue, "ArmorHead");
        Category(Old.ArmorBodyItems, x => x.Body.HasValue, "ArmorBody");
        Category(Old.ArmorLegsItems, x => x.Legs.HasValue, "ArmorLegs");
        Category(Old.RackableItems, x => x.IsRackable, "Rackable");
        Category(Old.FoodItems, x => x.IsFood, "Food");
        Category(Old.CritterItems, x => x.IsCritter, "Critter");
        Category(Old.KiteItems, x => x.IsKite, "Kite");
        Category(Old.AccessoryItems, x => x.IsAccessory, "Accessory");
        Category(Old.MountItems, x => x.IsMount, "Mount");
        Category(Old.DyeItems, x => c.GetDye(x.Type) != null, "Dye");
        Same(Old.TallyNames, c.Items.Where(x => (int)x.Tally > 0).GroupBy(x => (int)x.Tally)
            .ToDictionary(g => g.Key, g => g.Last().Name), "Tally");
        foreach (var (tileType, item) in Old.TileItemLookup) Same(item, c.GetPlaceItem((NewTileType)tileType), $"TileItem[{tileType}]");
        foreach (var (wallType, item) in Old.WallItemLookup) Same(item, c.GetPlaceItem((WallType)wallType), $"WallItem[{wallType}]");
        foreach (var tile in c.Tiles)
            Same(Old.TileItemLookup.ContainsKey(tile.Id), c.GetPlaceItem(tile.Type!.Value).HasValue, $"Tile[{tile.Type}]");
        foreach (var wall in c.Walls)
            Same(Old.WallItemLookup.ContainsKey((int)wall.Type), c.GetPlaceItem(wall.Type).HasValue, $"Wall[{wall.Type}]");
    }

    [Test]
    public void EverySaveVersionAndGameAlias()
    {
        var c = Load();
        var manager = Old.SaveConfiguration;
        Same(Old.CompatibleVersion, c.LatestSupportedVersion, "Latest");
        Same(Old.DesktopHeader, Configuration.DesktopHeader, "DesktopHeader");
        Same(Old.ChineseHeader, Configuration.ChineseHeader, "ChineseHeader");
        Same(Old.MaxChests, Configuration.DefaultMaxChests, "MaxChests");
        Same(Old.MaxSigns, Configuration.DefaultMaxSigns, "MaxSigns");
        Same(Old.MaxMoons, Configuration.DefaultMaxMoons, "MaxMoons");
        Same(Old.CavernLevelToBottomOfWorld, c.Version.CavernLevelToBottomOfWorld, "Cavern");
        Same(manager.GameVersionToSaveVersion, c.Versions.ToDictionary(x => x.GameVersion, x => x.WorldVersion), "GameVersionToSaveVersion");
        foreach (var data in manager.SaveVersions) Check(data, c.ResolveGameVersion(data.GameVersion));
        foreach (var name in manager.GameVersionToSaveVersion.Keys) Check(manager.GetDataForGameVersion(name), c.ResolveGameVersion(name));
        for (uint version = (uint)manager.SaveVersions.Min(x => x.SaveVersion); version <= c.LatestSupportedVersion + 1; version++)
        {
            Old.ApplyForWorldVersion(version, out _).ShouldBeTrue();
            var current = c.WithVersion(version);
            Check(manager.GetData(version), current.Version);
            Same(Old.ActiveWorldVersion, current.Version.WorldVersion, "ActiveWorldVersion");
            Same(Old.ActiveConfigVersion, Math.Min(current.Version.WorldVersion, c.LatestSupportedVersion), "ActiveConfigVersion");
            Same((int)Old.TileCount, current.Version.TileCount, "TileCount");
            Same((int)Old.WallCount, current.Version.WallCount, "WallCount");
            Same((int)Old.MaxNpcID, current.Version.NpcCount, "MaxNpcID");
            Same(Old.SettingsTileFrameImportant, current.SettingsTileFrameImportant, $"SettingsFrames[{version}]");
        }
        c.Version.WorldVersion.ShouldBe(c.LatestSupportedVersion);
        Should.Throw<ArgumentException>(() => c.ResolveGameVersion("unknown"));
        Should.Throw<ArgumentOutOfRangeException>(() => c.ResolveVersion(0));

        static void Check(SaveVersionData data, VersionProfile profile)
        {
            var path = profile.GameVersion;
            Same((uint)data.SaveVersion, profile.ConfigVersion, path);
            Same(data.GameVersion, profile.ConfigGameVersion, path + ".ConfigGameVersion");
            Same(data.MaxTileId + 1, profile.TileCount, path + ".Tiles");
            Same(data.MaxWallId + 1, profile.WallCount, path + ".Walls");
            Same(data.MaxNpcId + 1, profile.NpcCount, path + ".Npc");
            Same(data.MaxItemId, profile.MaxItemType, path + ".Items");
            Same(data.MaxBannerTypes, profile.MaxBannerTypes, path + ".Banners");
            Same(data.MaxMoonId, profile.MaxMoonType, path + ".Moon");
            Same(data.FramedTileIds, profile.FramedTileTypes, path + ".FramedTileTypes");
            Same(data.GetFrames(), profile.FrameImportantTiles, path + ".FrameImportantTiles");
        }
    }

    [Test]
    public void EnvironmentAndBestiary()
    {
        var c = Load();
        Same(Old.GlobalColors, c.GlobalColors, "Colors");
        Same(Old.SecretSeedByCode, c.SecretSeedByCode, "Seeds");
        Same(Old.BackgroundStyles, c.BackgroundStyles, "Backgrounds");
        var b = c.BackgroundStyles;
        Same(Old.BackgroundStyles.TreeStyleById, b.TreeStyles.ToDictionary(x => x.Type), "TreeStyleById");
        Same(Old.BackgroundStyles.ForestBackgroundById, b.ForestBackgrounds.ToDictionary(x => x.Type), "ForestBackgroundById");
        Same(Old.BackgroundStyles.CorruptionBackgroundById, b.CorruptionBackgrounds.ToDictionary(x => x.Type), "CorruptionBackgroundById");
        Same(Old.BackgroundStyles.JungleBackgroundById, b.JungleBackgrounds.ToDictionary(x => x.Type), "JungleBackgroundById");
        Same(Old.BackgroundStyles.SnowBackgroundById, b.SnowBackgrounds.ToDictionary(x => x.Type), "SnowBackgroundById");
        Same(Old.BackgroundStyles.HallowBackgroundById, b.HallowBackgrounds.ToDictionary(x => x.Type), "HallowBackgroundById");
        Same(Old.BackgroundStyles.CrimsonBackgroundById, b.CrimsonBackgrounds.ToDictionary(x => x.Type), "CrimsonBackgroundById");
        Same(Old.BackgroundStyles.DesertBackgroundById, b.DesertBackgrounds.ToDictionary(x => x.Type), "DesertBackgroundById");
        Same(Old.BackgroundStyles.OceanBackgroundById, b.OceanBackgrounds.ToDictionary(x => x.Type), "OceanBackgroundById");
        Same(Old.BackgroundStyles.MushroomBackgroundById, b.MushroomBackgrounds.ToDictionary(x => x.Type), "MushroomBackgroundById");
        Same(Old.BackgroundStyles.UnderworldBackgroundById, b.UnderworldBackgrounds.ToDictionary(x => x.Type), "UnderworldBackgroundById");
        Same(Old.BackgroundStyles.CaveBackgroundById, b.CaveBackgrounds.ToDictionary(x => x.Type), "CaveBackgroundById");
        Same(Old.BackgroundStyles.IceBackgroundById, b.IceBackgrounds.ToDictionary(x => x.Type), "IceBackgroundById");
        Same(Old.BackgroundStyles.JungleUndergroundBackgroundById, b.JungleUndergroundBackgrounds.ToDictionary(x => x.Type), "JungleUndergroundBackgroundById");
        Same(Old.BackgroundStyles.HellBackgroundById, b.HellBackgrounds.ToDictionary(x => x.Type), "HellBackgroundById");
        Same(Old.BackgroundStyles.SpriteSheetById, b.SpriteSheetTextures.ToDictionary(x => x.Type), "SpriteSheetById");
        Same(Old.AnglerQuests.Select(x => (x.QuestId, x.ItemId, x.Name)),
            c.AnglerQuests.Select(x => ((int)x.QuestType, (int)x.ItemType, c.GetItem(x.ItemType)?.Name)), "Quests");
        void Decorations(IEnumerable<XmasDecoProperty> expected, IEnumerable<XmasDecoInfo> actual, string name) =>
            Same(expected.Select(x => (x.Value, x.ItemId, x.Name)),
                actual.Select(x => (x.Value, (int)x.ItemType, c.GetItem(x.ItemType)?.Name)), name);
        Decorations(Old.XmasStarToppers, c.XmasStarToppers, "StarToppers");
        Decorations(Old.XmasGarlands, c.XmasGarlands, "Garlands");
        Decorations(Old.XmasBulbs, c.XmasBulbs, "Bulbs");
        Decorations(Old.XmasLights, c.XmasLights, "Lights");
        var old = Old.BestiaryData;
        Same(old.Configuration.NpcData, c.Bestiary.Entries, "Bestiary");
        Same(old.NpcData, c.Bestiary.NpcData, "Bestiary.ByKey");
        Same(old.NpcById, c.Bestiary.NpcByType.ToDictionary(x => (int)x.Key, x => x.Value), "Bestiary.ByType");
        Same(old.BestiaryTalkedIDs, c.Bestiary.TalkedIds, "Talked");
        Same(old.BestiaryNearIDs, c.Bestiary.NearIds, "Near");
        Same(old.BestiaryKilledIDs, c.Bestiary.KilledIds, "Killed");
    }

    [Test]
    public void BothMorphTablesIncludingExpandedGroups()
    {
        var c = Load();
        foreach (var mode in Enum.GetValues<MorphMode>())
        {
            var old = Old.GetMorphSettings(mode);
            var settings = c.GetMorphSettings(mode);
            Same(old, settings, mode.ToString());
            Same(old.Biomes.Keys, settings.Biomes.Keys, $"{mode}.Keys");
            foreach (var tileType in old.MossTypes.Values)
            {
                Same(old.IsMoss((ushort)tileType), settings.IsMoss((NewTileType)tileType), $"Moss[{tileType}]");
                Same(old.GetMossColumnIndex(tileType), settings.GetMossColumnIndex((NewTileType)tileType), $"Column[{tileType}]");
            }
        }
        var moss = new Dictionary<string, int> { ["None"] = -1, ["Grass"] = 2 };
        foreach (var (name, tileType) in c.MorphSettings.MossTypes) moss[name] = (int)tileType;
        Same(Old.MossTypesWithNone, moss, "MossTypesWithNone");
        Same(MorphConfiguration.NotSolidTiles.Order(), c.Tiles.Where(x => !x.IsSolid).Select(x => (ushort)x.Type!.Value).Order(), "NotSolidTiles");
    }

    [Test]
    public void CallerCanRecreateColorLookups()
    {
        var c = Load();
        var bricks = c.Tiles.Where(x => !x.IsFramed).Prepend(TileInfo.Air).ToList();
        foreach (var color in bricks.Select(x => x.Color).Concat(c.Walls.Select(x => x.Color)).Concat(c.GlobalColors.Values))
        {
            bool Match(TEdit.Common.TEditColor x) => x.R == color.R && x.G == color.G && x.B == color.B;
            Same(Old.GetBrickFromColor(color.A, color.R, color.G, color.B)?.Id,
                bricks.FirstOrDefault(x => Match(x.Color))?.Id, $"Brick[{color}]");
            Same(Old.GetWallFromColor(color.A, color.R, color.G, color.B)?.Id,
                c.GlobalColors.Values.Any(Match) ? null : c.Walls.FirstOrDefault(x => Match(x.Color))?.Type, $"Wall[{color}]");
        }
    }

    [Test]
    public void FrameSizesAndUvConversions()
    {
        var c = Load();
        foreach (var tile in Old.TileProperties)
        {
            var tileType = (ushort)tile.Id;
            var actual = c.GetTile((NewTileType)tileType)!;
            foreach (var frame in tile.Frames ?? [])
            {
                var (u, v) = (frame.UV.X, frame.UV.Y);
                var path = Old.GetFrameNameKey(tileType, u, v);
                Same(tile.GetFrameSize(v), actual.GetFrameSize(v), path + ".Size");
                Same(TileProperty.GetWorldUV(tileType, (ushort)u, (ushort)v), actual.GetWorldUV((ushort)u, (ushort)v), path + ".WorldUV");
                Same(TileProperty.GetRenderUV(tileType, u, v), actual.GetRenderUV(u, v), path + ".RenderUV");
                if (c.GetFrame((NewTileType)tileType, u, v) == null) throw new InvalidOperationException(path);
            }
        }
    }

    [Test]
    public void CallerCanRecreateBrickMasksPlatformsChestsAndSigns()
    {
        var c = Load();
        var bricks = c.Tiles.Where(x => !x.IsFramed).Prepend(TileInfo.Air);
        Same(Old.TileBricks, bricks, "Bricks");
        Same(Old.TileBricksMask, bricks, "BrickMask");
        Same(Old.WallPropertiesMask, c.Walls, "WallMask");
        var platforms = c.GetFrames(NewTileType.Platforms).Where(f => f.Variety == "Flat").DistinctBy(f => f.Name);
        Same(Old.PlatformProperties.Select(x => (x.Id, x.Name, x.Color)),
            platforms.Select(f => (f.UV.Y / 18, f.Name, f.Color)), "Platforms");
        var frames = from tile in c.Tiles from f in c.GetFrames(tile.Type!.Value) select (tile, f);
        Same(Old.ChestProperties.Select(x => (x.ChestId, x.TileType, x.Name, x.UV, x.Size)),
            frames.Where(x => x.tile.IsChest).Select((x, i) => (i, (ushort)x.tile.Type!.Value,
                x.f.Variety == null ? x.f.Name : x.tile.Name == "Dresser" ? $"{x.f.Variety} Dresser" : $"{x.f.Name} {x.f.Variety}",
                x.f.UV, x.f.Size)), "Chests");
        Same(Old.SignProperties.Select(x => (x.SignId, x.TileType, x.Name, x.UV)),
            frames.Where(x => x.tile.IsSign).Select((x, i) => (i, (ushort)x.tile.Type!.Value,
                $"{x.tile.Name} {x.f.Variety} {x.f.Anchor}", x.f.UV)), "Signs");
    }

    [Test]
    public void EveryLocalizedNameAndFrame()
    {
        foreach (var locale in LocalizationLoader.GetSupportedLocales())
            CompareLocalizedNamesAndFrames(locale);
    }

    private static void CompareLocalizedNamesAndFrames(string locale)
    {
        var c = Load(locale);
        void Name(ContentKind kind, int value, string expected) =>
            Same(expected, c.GetLocalizedName(kind, value), $"{locale}.{kind}[{value}]");
        foreach (var tile in Old.TileProperties)
        {
            Name(ContentKind.Tile, tile.Id, tile.LocalizedName);
            var frames = c.GetFrames((NewTileType)tile.Id);
            Same(tile.Frames?.Count ?? 0, frames.Count, $"Frames[{tile.Id}]");
            for (int i = 0; i < frames.Count; i++)
            {
                Same(i, frames[i].Style, "Style");
                Same(Old.GetLocalizedFrameName(tile, tile.Frames![i]),
                    c.GetLocalizedFrameName(c.GetTile((NewTileType)tile.Id)!, frames[i]), $"{locale}.Frames[{tile.Id}][{i}]");
            }
        }
        foreach (var x in Old.WallProperties) Name(ContentKind.Wall, x.Id, x.LocalizedName);
        foreach (var x in Old.ItemProperties) Name(ContentKind.Item, x.Id, x.LocalizedName);
        foreach (var x in Old.PaintProperties) Name(ContentKind.Paint, x.Id, x.LocalizedName);
        foreach (var x in Old.NpcById.Values) Name(ContentKind.Npc, x.Id, x.LocalizedName);
        foreach (var (prefixType, text) in Old.ItemPrefix) Name(ContentKind.Prefix, prefixType, text);
        foreach (var x in Old.PlatformProperties) Same(x.LocalizedName, c.GetLocalizedSpriteStyle(x.Name), x.Name);
        foreach (var x in Old.BestiaryData.NpcData.Values)
            Same(x.LocalizedName, c.GetLocalizedBestiaryName(x.BestiaryId), x.BestiaryId);
        foreach (var anchor in Enum.GetValues<FrameAnchor>())
            Same(Old.GetLocalizedAnchor(anchor), c.GetLocalizedAnchor(anchor), anchor.ToString());
        Same(Old.TallyLocalizedNames, c.Items.Where(x => (int)x.Tally > 0).GroupBy(x => (int)x.Tally)
            .ToDictionary(g => g.Key, g => c.GetLocalizedName(ContentKind.Item, g.Last().Id)), "LocalizedTally");
    }
}
