namespace TEdit.Refactor.Terraria;

public sealed class Bestiary
{
    public Dictionary<string, int> NpcKills { get; } = [with(StringComparer.OrdinalIgnoreCase)];
    public HashSet<string> NpcNear { get; } = [with(StringComparer.OrdinalIgnoreCase)];
    public HashSet<string> NpcChat { get; } = [with(StringComparer.OrdinalIgnoreCase)];
}
