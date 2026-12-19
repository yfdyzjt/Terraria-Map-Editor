using System.Collections.Immutable;
using System.Linq;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Chest(Vector2Int32 Position, string Name = "") : Entity
{
    public override EntityType Type => EntityType.Chest;
    public int Style { get; init; }
    public int SlotCount { get; init; } = 40;
    public ImmutableArray<Item> Items { get; init; } = [.. Enumerable.Repeat(Item.Empty, 40)];
}
