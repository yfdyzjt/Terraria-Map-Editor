namespace TEdit.Refactor.Terraria.DataModel;

public sealed class PrefixData
{
    public PrefixType Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Key { get; init; }
}
