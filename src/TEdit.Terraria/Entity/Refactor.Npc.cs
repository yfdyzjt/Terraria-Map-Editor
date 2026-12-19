#nullable enable
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Npc(NpcType NpcType, Vector2Float Position, bool IsMob = false) : Entity
{
    public override EntityType Type => EntityType.Npc;
    public string? Name { get; init; }
    public string? DisplayName { get; init; }
    public Vector2Int32? Home { get; init; }
    public bool IsHomeless { get; init; }
    public bool HomelessDespawn { get; init; }
    public int TownNpcVariationIndex { get; init; }
}
