#nullable enable
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Room(NpcType NpcType, Vector2Int32 Home) : Entity
{
    public override EntityType Type => EntityType.Room;
}
