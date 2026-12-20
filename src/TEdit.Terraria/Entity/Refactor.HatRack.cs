#nullable enable
using System.Collections.Immutable;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record HatRack(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.HatRack, Position, TileType.HatRack, SaveId)
{
    public ImmutableArray<Item> Items { get; init; } = HatSlots;
    public ImmutableArray<Item> Dyes { get; init; } = HatSlots;

    private static readonly ImmutableArray<Item> HatSlots = [Item.Empty, Item.Empty];
}
