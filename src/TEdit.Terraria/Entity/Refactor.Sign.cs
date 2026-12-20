using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Sign(Vector2Int32 Position, string Text = "", TileType Block = TileType.Signs)
    : Entity(EntityType.Sign, Position, Block)
{
    public const int LegacyLimit = 1000;
    public string Name { get; init; } = string.Empty;
}
