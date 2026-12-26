using TEdit.Common;

namespace TEdit.Refactor.Terraria.DataModel;

public sealed class PaintData
{
    public required PaintType Id { get; init; }
    public string Name { get; init; } = "UNKNOWN";
    public string? Key { get; init; }
    public TEditColor Color { get; init; } = TEditColor.Magenta;
}
