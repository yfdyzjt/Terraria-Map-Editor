#nullable enable
using System.Collections;
using System.Reflection;
using Shouldly;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Loaders;
using TEdit.Terraria.Objects;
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

    // Walk each legacy field (including JsonIgnore properties) and every nested entry.
    // ReactiveObject infrastructure is inherited, not part of the JSON model.
    private static void Same(object? expected, object? actual, string path)
    {
        // The old tile enums live in Objects; the new ones live in the root namespace.
        if (expected is Enum left && actual is Enum right)
        {
            Same(left.ToString(), right.ToString(), path + ".Name");
            Same(Convert.ToInt64(left), Convert.ToInt64(right), path + ".Value");
            return;
        }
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
            // Translations are checked for all locales below; background indexes derive from the lists.
            if (property.Name == "LocalizedName" || expected is BackgroundStyleConfiguration && property.Name.EndsWith("ById")) continue;
            var target = actual.GetType().GetProperty(property.Name)
                ?? throw new InvalidOperationException($"{path}: missing {property.Name}");
            Same(property.GetValue(expected), target.GetValue(actual), path + "." + property.Name);
        }
    }

    [Test]
    public void AllDefinitionsAndIdIndexes()
    {
        var c = Load();
        Same(Old.TileProperties, c.Tiles, "Tiles");
        Same(Old.WallProperties, c.Walls, "Walls");
        Same(Old.ItemProperties, c.Items, "Items");
        Same(Old.PaintProperties, c.Paints, "Paints");
        Same(Old.NpcById.Values, c.Npcs, "Npcs");
        Same(JsonDataLoader.LoadListFromResource<PrefixData>("prefixes.json"), c.Prefixes, "Prefixes");
        Same(Old.DyeColorById.Values.Select(x => (x.ItemId, x.Name, x.Color)),
            c.Dyes.Select(x => (x.Id, x.Name, x.Color)), "Dyes");
        Same(Old.ItemLookupTable, c.Items.ToDictionary(x => x.Id), "ItemLookupTable");
        Same(Old.NpcById, c.Npcs.ToDictionary(x => x.Id), "NpcById");
        Same(Old.NpcNames, c.Npcs.ToDictionary(x => x.Id, x => x.Name), "NpcNames");
        foreach (var (name, id) in Old.NpcIds) Same(id, c.GetNpcId(name), name);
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
                ContentDefinition? found = kind switch
                {
                    ContentKind.Tile => c.GetTile(entry.Id),
                    ContentKind.Wall => c.GetWall(entry.Id),
                    ContentKind.Item => c.GetItem(entry.Id),
                    ContentKind.Npc => c.GetNpc(entry.Id),
                    ContentKind.Prefix => c.GetPrefix(entry.Id),
                    ContentKind.Paint => c.GetPaint(entry.Id),
                    ContentKind.Dye => c.GetDye(entry.Id),
                    _ => null
                };
                if (!ReferenceEquals(entry, found) || c.Get(kind, entry.Id)?.Key != entry.Key)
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
            Same(expected, c.Items.Where(filter).ToDictionary(x => x.Id), label);
        Category(Old.ArmorHeadItems, x => x.Head.HasValue, "ArmorHead");
        Category(Old.ArmorBodyItems, x => x.Body.HasValue, "ArmorBody");
        Category(Old.ArmorLegsItems, x => x.Legs.HasValue, "ArmorLegs");
        Category(Old.RackableItems, x => x.IsRackable, "Rackable");
        Category(Old.FoodItems, x => x.IsFood, "Food");
        Category(Old.CritterItems, x => x.IsCritter, "Critter");
        Category(Old.KiteItems, x => x.IsKite, "Kite");
        Category(Old.AccessoryItems, x => x.IsAccessory, "Accessory");
        Category(Old.MountItems, x => x.IsMount, "Mount");
        Category(Old.DyeItems, x => c.GetDye(x.Id) != null, "Dye");
        Same(Old.TallyNames, c.Items.Where(x => x.Tally > 0).GroupBy(x => x.Tally)
            .ToDictionary(g => g.Key, g => g.Last().Name), "Tally");
        foreach (var (id, item) in Old.TileItemLookup) Same(item, c.GetPlaceItem(ContentKind.Tile, id), $"TileItem[{id}]");
        foreach (var (id, item) in Old.WallItemLookup) Same(item, c.GetPlaceItem(ContentKind.Wall, id), $"WallItem[{id}]");
        foreach (var tile in c.Tiles)
            Same(Old.TileItemLookup.ContainsKey(tile.Id), c.GetPlaceItem(ContentKind.Tile, tile.Id).HasValue, $"Tile[{tile.Id}]");
        foreach (var wall in c.Walls)
            Same(Old.WallItemLookup.ContainsKey(wall.Id), c.GetPlaceItem(ContentKind.Wall, wall.Id).HasValue, $"Wall[{wall.Id}]");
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
            // Old.ActiveConfigVersion reports the clamped request, not the row selected by GetData.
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
            Same(data.MaxItemId, profile.MaxItemId, path + ".Items");
            Same(data.MaxBannerTypes, profile.MaxBannerTypes, path + ".Banners");
            Same(data.MaxMoonId, profile.MaxMoonId, path + ".Moon");
            Same(data.FramedTileIds, profile.FramedTileIds, path + ".FramedTileIds");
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
        Same(Old.BackgroundStyles.TreeStyleById, b.TreeStyles.ToDictionary(x => x.Id), "TreeStyleById");
        Same(Old.BackgroundStyles.ForestBackgroundById, b.ForestBackgrounds.ToDictionary(x => x.Id), "ForestBackgroundById");
        Same(Old.BackgroundStyles.CorruptionBackgroundById, b.CorruptionBackgrounds.ToDictionary(x => x.Id), "CorruptionBackgroundById");
        Same(Old.BackgroundStyles.JungleBackgroundById, b.JungleBackgrounds.ToDictionary(x => x.Id), "JungleBackgroundById");
        Same(Old.BackgroundStyles.SnowBackgroundById, b.SnowBackgrounds.ToDictionary(x => x.Id), "SnowBackgroundById");
        Same(Old.BackgroundStyles.HallowBackgroundById, b.HallowBackgrounds.ToDictionary(x => x.Id), "HallowBackgroundById");
        Same(Old.BackgroundStyles.CrimsonBackgroundById, b.CrimsonBackgrounds.ToDictionary(x => x.Id), "CrimsonBackgroundById");
        Same(Old.BackgroundStyles.DesertBackgroundById, b.DesertBackgrounds.ToDictionary(x => x.Id), "DesertBackgroundById");
        Same(Old.BackgroundStyles.OceanBackgroundById, b.OceanBackgrounds.ToDictionary(x => x.Id), "OceanBackgroundById");
        Same(Old.BackgroundStyles.MushroomBackgroundById, b.MushroomBackgrounds.ToDictionary(x => x.Id), "MushroomBackgroundById");
        Same(Old.BackgroundStyles.UnderworldBackgroundById, b.UnderworldBackgrounds.ToDictionary(x => x.Id), "UnderworldBackgroundById");
        Same(Old.BackgroundStyles.CaveBackgroundById, b.CaveBackgrounds.ToDictionary(x => x.Id), "CaveBackgroundById");
        Same(Old.BackgroundStyles.IceBackgroundById, b.IceBackgrounds.ToDictionary(x => x.Id), "IceBackgroundById");
        Same(Old.BackgroundStyles.JungleUndergroundBackgroundById, b.JungleUndergroundBackgrounds.ToDictionary(x => x.Id), "JungleUndergroundBackgroundById");
        Same(Old.BackgroundStyles.HellBackgroundById, b.HellBackgrounds.ToDictionary(x => x.Id), "HellBackgroundById");
        Same(Old.BackgroundStyles.SpriteSheetById, b.SpriteSheetTextures.ToDictionary(x => x.Id), "SpriteSheetById");
        Same(Old.AnglerQuests.Select(x => (x.QuestId, x.ItemId, x.Name)),
            c.AnglerQuests.Select(x => (x.QuestId, x.ItemId, c.GetItem(x.ItemId)?.Name)), "Quests");
        void Decorations(IEnumerable<XmasDecoProperty> expected, IEnumerable<XmasDecoInfo> actual, string name) =>
            Same(expected.Select(x => (x.Value, x.ItemId, x.Name)),
                actual.Select(x => (x.Value, x.ItemId, c.GetItem(x.ItemId)?.Name)), name);
        Decorations(Old.XmasStarToppers, c.XmasStarToppers, "StarToppers");
        Decorations(Old.XmasGarlands, c.XmasGarlands, "Garlands");
        Decorations(Old.XmasBulbs, c.XmasBulbs, "Bulbs");
        Decorations(Old.XmasLights, c.XmasLights, "Lights");
        var old = Old.BestiaryData;
        Same(old.Configuration.NpcData, c.Bestiary.Entries, "Bestiary");
        Same(old.NpcData, c.Bestiary.NpcData, "Bestiary.ByKey");
        Same(old.NpcById, c.Bestiary.NpcById, "Bestiary.ById");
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
            foreach (var id in old.MossTypes.Values)
            {
                Same(old.IsMoss((ushort)id), settings.IsMoss((ushort)id), $"Moss[{id}]");
                Same(old.GetMossColumnIndex(id), settings.GetMossColumnIndex(id), $"Column[{id}]");
            }
        }
        var moss = new Dictionary<string, int> { ["None"] = -1, ["Grass"] = 2 };
        foreach (var (name, id) in c.MorphSettings.MossTypes) moss[name] = id;
        Same(Old.MossTypesWithNone, moss, "MossTypesWithNone");
        Same(MorphConfiguration.NotSolidTiles.Order(), c.Tiles.Where(x => !x.IsSolid).Select(x => (ushort)x.Id).Order(), "NotSolidTiles");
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
                c.GlobalColors.Values.Any(Match) ? null : c.Walls.FirstOrDefault(x => Match(x.Color))?.Id, $"Wall[{color}]");
        }
    }

    [Test]
    public void FrameSizesAndUvConversions()
    {
        var c = Load();
        foreach (var tile in Old.TileProperties)
        {
            var id = (ushort)tile.Id;
            var actual = c.GetTile(id)!;
            foreach (var frame in tile.Frames ?? [])
            {
                var (u, v) = (frame.UV.X, frame.UV.Y);
                var path = Old.GetFrameNameKey(id, u, v);
                Same(tile.GetFrameSize(v), actual.GetFrameSize(v), path + ".Size");
                Same(TileProperty.GetWorldUV(id, (ushort)u, (ushort)v), actual.GetWorldUV((ushort)u, (ushort)v), path + ".WorldUV");
                Same(TileProperty.GetRenderUV(id, u, v), actual.GetRenderUV(u, v), path + ".RenderUV");
                if (c.GetFrame(id, u, v) == null) throw new InvalidOperationException(path);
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
        var platforms = c.GetFrames(19).Where(f => f.Variety == "Flat").DistinctBy(f => f.Name);
        Same(Old.PlatformProperties.Select(x => (x.Id, x.Name, x.Color)),
            platforms.Select(f => (f.UV.Y / 18, f.Name, f.Color)), "Platforms");
        var frames = from tile in c.Tiles from f in c.GetFrames((ushort)tile.Id) select (tile, f);
        Same(Old.ChestProperties.Select(x => (x.ChestId, x.TileType, x.Name, x.UV, x.Size)),
            frames.Where(x => TileTypes.IsChest(x.tile.Id)).Select((x, i) => (i, (ushort)x.tile.Id,
                x.f.Variety == null ? x.f.Name : x.tile.Name == "Dresser" ? $"{x.f.Variety} Dresser" : $"{x.f.Name} {x.f.Variety}",
                x.f.UV, x.f.Size)), "Chests");
        Same(Old.SignProperties.Select(x => (x.SignId, x.TileType, x.Name, x.UV)),
            frames.Where(x => TileTypes.IsSign(x.tile.Id)).Select((x, i) => (i, (ushort)x.tile.Id,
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
        void Name(ContentKind kind, int id, string expected) =>
            Same(expected, c.GetLocalizedName(kind, id), $"{locale}.{kind}[{id}]");
        foreach (var tile in Old.TileProperties)
        {
            Name(ContentKind.Tile, tile.Id, tile.LocalizedName);
            var frames = c.GetFrames((ushort)tile.Id);
            Same(tile.Frames?.Count ?? 0, frames.Count, $"Frames[{tile.Id}]");
            for (int i = 0; i < frames.Count; i++)
            {
                Same(i, frames[i].Style, "Style");
                Same(Old.GetLocalizedFrameName(tile, tile.Frames![i]),
                    c.GetLocalizedFrameName(c.GetTile(tile.Id)!, frames[i]), $"{locale}.Frames[{tile.Id}][{i}]");
            }
        }
        foreach (var x in Old.WallProperties) Name(ContentKind.Wall, x.Id, x.LocalizedName);
        foreach (var x in Old.ItemProperties) Name(ContentKind.Item, x.Id, x.LocalizedName);
        foreach (var x in Old.PaintProperties) Name(ContentKind.Paint, x.Id, x.LocalizedName);
        foreach (var x in Old.NpcById.Values) Name(ContentKind.Npc, x.Id, x.LocalizedName);
        foreach (var (id, text) in Old.ItemPrefix) Name(ContentKind.Prefix, id, text);
        foreach (var x in Old.PlatformProperties) Same(x.LocalizedName, c.GetLocalizedSpriteStyle(x.Name), x.Name);
        foreach (var x in Old.BestiaryData.NpcData.Values)
            Same(x.LocalizedName, c.GetLocalizedBestiaryName(x.BestiaryId), x.BestiaryId);
        foreach (var anchor in Enum.GetValues<FrameAnchor>())
            Same(Old.GetLocalizedAnchor(anchor), c.GetLocalizedAnchor(anchor), anchor.ToString());
        Same(Old.TallyLocalizedNames, c.Items.Where(x => x.Tally > 0).GroupBy(x => x.Tally)
            .ToDictionary(g => g.Key, g => c.GetLocalizedName(ContentKind.Item, g.Last().Id)), "LocalizedTally");
    }
}
