namespace TEdit.Refactor.Terraria.DataModel;

public sealed class BestiaryNpcData
{
    public NpcType Id { get; init; }
    public BannerType BannerId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string BestiaryId { get; init; } = string.Empty;
    public bool CanTalk { get; init; }
    public bool IsCritter { get; init; }
    public bool IsTownNpc { get; init; }
    public bool IsKillCredit { get; init; }
    public int BestiaryDisplayIndex { get; init; }
    public int BestiaryStars { get; init; }
    public string Category { get; init; } = string.Empty;
}
