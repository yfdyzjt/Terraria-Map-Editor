using System.Collections.Immutable;
using System.Linq;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Chest(Vector2Int32 Position, string Name = "", TileType Block = TileType.Containers)
    : Entity(EntityType.Chest, Position, Block)
{
    public const int LegacyMaxItems = 40;
    public const int LegacyLimit = 1000;
    private static readonly ImmutableArray<Item> EmptySlots = [.. Enumerable.Repeat(Item.Empty, LegacyMaxItems)];

    public int Style { get; init; }
    public int SlotCount { get; init; } = LegacyMaxItems;
    public ImmutableArray<Item> Items { get; init; } = EmptySlots;
}
