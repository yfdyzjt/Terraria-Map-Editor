using System.Collections.Generic;
using System.Collections.Immutable;
using TEdit.Geometry;

namespace TEdit.Terraria;

public interface IReadOnlyNpcCollection
{
    Npc? Get(int id);
    IEnumerable<Npc> Query(RectangleInt32 area, NpcType? type = null);
}

public interface INpcCollection : IReadOnlyNpcCollection
{
    int Upsert(Npc npc);
    bool Remove(int id);
}

public sealed record Npc(NpcType Type, Vector2Float Position)
{
    public int Id { get; init; }
    public bool IsMob { get; init; }
    public string? Name { get; init; }
    public string? DisplayName { get; init; }
    public Vector2Int32? Home { get; init; }
    public bool IsHomeless { get; init; }
    public bool HomelessDespawn { get; init; }
    public int TownNpcVariationIndex { get; init; }

    public override string? ToString()
    {
        return Name;
    }
}
