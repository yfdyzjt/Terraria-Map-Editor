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
