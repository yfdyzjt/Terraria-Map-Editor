using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria;

internal sealed class ChristmasTreeInfo
{
    public required ImmutableArray<XmasDecoInfo> StarToppers { get; init; }
    public required ImmutableArray<XmasDecoInfo> Garlands { get; init; }
    public required ImmutableArray<XmasDecoInfo> Bulbs { get; init; }
    public required ImmutableArray<XmasDecoInfo> Lights { get; init; }
}

internal readonly record struct XmasDecoInfo
{
    public required int Value { get; init; }
    public required ItemType ItemId { get; init; }
}
