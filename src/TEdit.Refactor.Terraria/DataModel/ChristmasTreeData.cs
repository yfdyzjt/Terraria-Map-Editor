using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

internal sealed class ChristmasTreeData
{
    public required ImmutableArray<XmasDecoData> StarToppers { get; init; }
    public required ImmutableArray<XmasDecoData> Garlands { get; init; }
    public required ImmutableArray<XmasDecoData> Bulbs { get; init; }
    public required ImmutableArray<XmasDecoData> Lights { get; init; }
}

internal readonly record struct XmasDecoData
{
    public required int Value { get; init; }
    public required ItemType ItemId { get; init; }
}
