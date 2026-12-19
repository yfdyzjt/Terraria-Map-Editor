#nullable enable
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record PressurePlate(Vector2Int32 Position) : Entity
{
    public override EntityType Type => EntityType.PressurePlate;
}
