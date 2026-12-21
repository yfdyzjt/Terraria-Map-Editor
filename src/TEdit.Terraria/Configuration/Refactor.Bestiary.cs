using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Terraria.DataModel;

namespace TEdit.Terraria;

public sealed class BestiaryInfo
{
    public IReadOnlyList<BestiaryNpcInfo> Entries { get; }

    // Bestiary-derived lookups
    public IReadOnlyDictionary<NpcType, BestiaryNpcInfo> NpcByType { get; }
    public IReadOnlyDictionary<string, BestiaryNpcInfo> NpcData { get; }
    public IReadOnlyList<string> TalkedIds { get; }
    public IReadOnlyList<string> NearIds { get; }
    public IReadOnlyList<string> KilledIds { get; }

    private static readonly Dictionary<NpcType, NpcType> GoldCritters = new()
    {
        [NpcType.GoldBunny] = NpcType.Bunny,
        [NpcType.GoldBird] = NpcType.Bird,
        [NpcType.GoldGoldfish] = NpcType.Goldfish,
        [NpcType.GoldButterfly] = NpcType.Butterfly,
        [NpcType.GoldDragonfly] = NpcType.RedDragonfly,
        [NpcType.GoldFrog] = NpcType.Frog,
        [NpcType.GoldGrasshopper] = NpcType.Grasshopper,
        [NpcType.GoldLadyBug] = NpcType.LadyBug,
        [NpcType.GoldMouse] = NpcType.Mouse,
        [NpcType.GoldSeahorse] = NpcType.Seahorse,
        [NpcType.GoldWaterStrider] = NpcType.WaterStrider,
        [NpcType.GoldWorm] = NpcType.Worm,
        [NpcType.SquirrelGold] = NpcType.Squirrel,
    };

    internal BestiaryProgress GetProgress(IReadOnlyBestiary book, int worldId)
    {
        BestiaryEntry Record(NpcType type) => book.Get(NpcByType[type].BestiaryId) ?? default;
        bool Seen(NpcType type) => Record(type).Near;
        bool Killed(NpcType type) => Record(type).Kills > 0;

        bool anyGold = GoldCritters.Keys.Any(Seen);
        bool skeletron = Killed(NpcType.SkeletronHead) || Record(NpcType.Clothier).Talked;
        ReadOnlySpan<NpcType> cavern = [NpcType.Crawdad, NpcType.GiantShelly, NpcType.Salamander2];
        var random = new Random(worldId);
        int first = random.Next(cavern.Length);
        int second = random.Next(cavern.Length);
        while (first == second) first = random.Next(cavern.Length);
        var absent = cavern[3 - first - second];
        bool bothFound = Killed(cavern[first]) && Killed(cavern[second]);

        bool Discovered(BestiaryNpcInfo npc)
        {
            if (npc.Type == absent) return bothFound;
            if (npc.CreditBoss is NpcType boss) return Killed(boss);

            var record = book.Get(npc.BestiaryId) ?? default;
            if (GoldCritters.TryGetValue(npc.Type, out var normal))
                return anyGold && (record.Near || Seen(normal) ||
                    (npc.Type == NpcType.SquirrelGold && Seen(NpcType.SquirrelRed)));

            return npc.Type switch
            {
                NpcType.DemonTaxCollector => record.Kills > 0 || Record(NpcType.TaxCollector).Talked,
                NpcType.SkeletronHead => skeletron,
                NpcType.OldMan => record.Talked || skeletron,
                NpcType.DungeonGuardian => record.Kills > 0 || skeletron,
                NpcType.Duck => record.Near || book.Get(nameof(NpcType.Duck2))?.Near == true,
                NpcType.DuckWhite => record.Near || book.Get(nameof(NpcType.DuckWhite2))?.Near == true,
                NpcType.Seagull => record.Near || book.Get(nameof(NpcType.Seagull2))?.Near == true,
                NpcType.Grebe => record.Near || book.Get(nameof(NpcType.Grebe2))?.Near == true,
                _ when npc.CanTalk => record.Talked,
                _ when npc.IsCritter => record.Near,
                _ => record.Kills > 0
            };
        }

        return new BestiaryProgress(Entries.Count(Discovered), Entries.Count);
    }

    internal BestiaryInfo(BestiaryNpcConfiguration source)
    {
        Entries = Configuration.Snapshot(source.NpcData.Select(x => new BestiaryNpcInfo(x)));
        var byType = new Dictionary<NpcType, BestiaryNpcInfo>();
        var byKey = new Dictionary<string, BestiaryNpcInfo>();
        var talked = new List<string>();
        var near = new List<string>();
        var killed = new List<string>();
        foreach (var npc in Entries)
        {
            byType[npc.Type] = npc;
            byKey[npc.BestiaryId] = npc;
            if (npc.CanTalk) talked.Add(npc.BestiaryId);
            if (npc.IsCritter) near.Add(npc.BestiaryId);
            if (npc.IsKillCredit) killed.Add(npc.BestiaryId);
        }
        NpcByType = byType.AsReadOnly();
        NpcData = byKey.AsReadOnly();
        TalkedIds = talked.AsReadOnly();
        NearIds = near.AsReadOnly();
        KilledIds = killed.AsReadOnly();
    }
}

public sealed class BestiaryNpcInfo
{
    public NpcType Type { get; }
    public BannerType BannerType { get; }
    public string FullName { get; }
    public string Name { get; }
    public string BestiaryId { get; }
    public bool CanTalk { get; }
    public bool IsCritter { get; }
    public bool IsTownNpc { get; }
    public bool IsKillCredit { get; }
    public int BestiaryDisplayIndex { get; }
    public int BestiaryStars { get; }
    public string Category { get; }

    internal NpcType? CreditBoss => Type switch
    {
        NpcType.ServantofCthulhu => NpcType.EyeofCthulhu,
        NpcType.Creeper => NpcType.BrainofCthulhu,
        NpcType.TheHungry or NpcType.TheHungryII or NpcType.LeechHead => NpcType.WallofFlesh,
        NpcType.Probe => NpcType.TheDestroyer,
        NpcType.Sharkron => NpcType.DukeFishron,
        NpcType.QueenSlimeMinionBlue or NpcType.QueenSlimeMinionPink or NpcType.QueenSlimeMinionPurple => NpcType.QueenSlimeBoss,
        NpcType.CultistDragonHead or NpcType.AncientCultistSquidhead => NpcType.CultistBoss,
        _ => null
    };

    public int? KillsForCompletion => Type switch
    {
        _ when CanTalk || IsCritter || CreditBoss.HasValue => null,
        NpcType.EyeofCthulhu or NpcType.EaterofWorldsHead or NpcType.SkeletronHead or NpcType.KingSlime or
            NpcType.DungeonGuardian or NpcType.WallofFlesh or NpcType.Retinazer or NpcType.Spazmatism or
            NpcType.SkeletronPrime or NpcType.TheDestroyer or NpcType.QueenBee or NpcType.Golem or
            NpcType.Plantera or NpcType.BrainofCthulhu or NpcType.DukeFishron or NpcType.MartianSaucerCore or
            NpcType.MoonLordCore or NpcType.LunarTowerVortex or NpcType.CultistBoss or NpcType.PirateShip or
            NpcType.LunarTowerStardust or NpcType.LunarTowerNebula or NpcType.LunarTowerSolar or
            NpcType.DD2Betsy or NpcType.DD2DarkMageT3 or NpcType.DD2OgreT3 or NpcType.HallowBoss or
            NpcType.QueenSlimeBoss or NpcType.TorchGod or NpcType.Deerclops => 1,
        _ => BannerType switch
        {
            BannerType.TheGroom or BannerType.TheBride or BannerType.RuneWizard or BannerType.Tim or
                BannerType.DoctorBones or BannerType.BloodNautilus => 10,
            BannerType.ZombieMerman or BannerType.EyeballFlyingFish or BannerType.GoblinShark or
                BannerType.BloodEel or BannerType.BlueCultistArcher or BannerType.BlueCultistCaster or
                BannerType.Clown or BannerType.Devourer or BannerType.Gnome or BannerType.GoblinSummoner or
                BannerType.BigMimicCorruption or BannerType.BigMimicCrimson or BannerType.BigMimicHallow or
                BannerType.IceGolem or BannerType.Moth or BannerType.Nypmh or BannerType.Paladin or
                BannerType.Pinky or BannerType.PirateCaptain or BannerType.SandElemental or BannerType.Mothron or
                BannerType.Nailhead => 25,
            BannerType.DD2Drakin or BannerType.DD2KoboldFlyer or BannerType.Hellhound or
                BannerType.Poltergeist or BannerType.ZombieElf => 100,
            BannerType.DD2Skeleton or BannerType.Scarecrow or BannerType.Splinterling => 150,
            BannerType.DD2JavelinThrower or BannerType.DD2Wyvern or BannerType.DD2Kobold => 200,
            BannerType.DD2GoblinBomber => 500,
            BannerType.DD2Goblin => 1000,
            _ => 50
        }
    };

    internal BestiaryNpcInfo(BestiaryNpcData source)
    {
        Type = (NpcType)source.Id;
        BannerType = (BannerType)source.BannerId;
        FullName = source.FullName;
        Name = source.Name;
        BestiaryId = source.BestiaryId;
        CanTalk = source.CanTalk;
        IsCritter = source.IsCritter;
        IsTownNpc = source.IsTownNpc;
        IsKillCredit = source.IsKillCredit;
        BestiaryDisplayIndex = source.BestiaryDisplayIndex;
        BestiaryStars = source.BestiaryStars;
        Category = source.Category;
    }
}
