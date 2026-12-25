using System.Collections;
using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class Npc(int id, NpcType type, Vector2Float position)
{
    public int Id { get; } = id;
    public NpcType Type { get; } = type;
    public Vector2Float Position { get; set; } = position;
    public string? Name { get; set; }
    public string? DisplayName { get; set; }
    public Vector2Int32? Home { get; set; }
    public bool IsHomeless { get; set; }
    public bool HomelessDespawn { get; set; }
    public int VariationIndex { get; set; }
    public bool IsMob { get; set; }
}

public sealed class TownNpc(NpcType type)
{
    public NpcType Type { get; } = type;
    public Vector2Int32? Home { get; set; }
    public string? Name { get; set; }
    public int VariationIndex { get; set; }
    public bool IsPartying { get; set; }
    public bool IsShimmered { get; set; }
}

public sealed class NpcCollection : IReadOnlyCollection<Npc>
{
    private readonly OrderedDictionary<int, Npc> _npcs = [];

    public int Count => _npcs.Count;

    public IEnumerator<Npc> GetEnumerator() => _npcs.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class TownNpcCollection : IReadOnlyCollection<TownNpc>
{
    private readonly OrderedDictionary<NpcType, TownNpc> _townNpcs = [];

    public int Count => _townNpcs.Count;

    public IEnumerator<TownNpc> GetEnumerator() => _townNpcs.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
