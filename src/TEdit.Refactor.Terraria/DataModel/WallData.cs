using TEdit.Common;

namespace TEdit.Refactor.Terraria.DataModel;

public sealed class WallData
{
    public required WallType Id { get; init; }
    public string Name { get; init; } = "UNKNOWN";
    public string? Key { get; init; }
    public TEditColor Color { get; init; } = TEditColor.Magenta;
    public byte LargeFrameType { get; init; }
    public int BlendType { get; init; } = -1;
}
