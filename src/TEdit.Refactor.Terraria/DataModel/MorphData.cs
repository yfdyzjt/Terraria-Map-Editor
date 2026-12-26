using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

internal sealed class MorphData
{
    public OrderedDictionary<string, MorphBiomeData> Biomes { get; init; } = new();
    public OrderedDictionary<string, TileType> MossTypes { get; init; } = new();
    public ImmutableArray<MorphGroupData> MorphGroups { get; init; } = [];
}

internal sealed class MorphGroupData
{
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = "tile";
    public OrderedDictionary<string, MorphGroupVariantData> Variants { get; init; } = new();
}

internal sealed class MorphGroupVariantData
{
    public ushort? TileId { get; init; }
    public short? FrameU { get; init; }
    public short? FrameV { get; init; }
    public short? FrameWidth { get; init; }
    public short? FrameHeight { get; init; }
    public bool Delete { get; init; }
}
