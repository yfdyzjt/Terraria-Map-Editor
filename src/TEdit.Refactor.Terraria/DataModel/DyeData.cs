using TEdit.Common;

namespace TEdit.Refactor.Terraria.DataModel;

public sealed class DyeData
{
    public ItemType ItemId { get; init; }
    public string Name { get; init; } = string.Empty;
    public TEditColor Color { get; init; } = TEditColor.White;
}
