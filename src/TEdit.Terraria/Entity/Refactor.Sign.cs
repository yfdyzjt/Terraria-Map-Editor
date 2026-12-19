#nullable enable
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Sign(Vector2Int32 Position, string Text = "") : Entity
{
    public override EntityType Type => EntityType.Sign;
    public string Name { get; init; } = string.Empty;
}
