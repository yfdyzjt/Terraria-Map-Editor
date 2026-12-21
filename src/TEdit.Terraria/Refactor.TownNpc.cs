using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record TownNpc(NpcType Type)
{
    public Vector2Int32? Home { get; init; }
    public string? Name { get; init; }
    public int Variant { get; init; }
    public bool IsPartying { get; init; }
    public bool IsShimmered { get; init; }
}
