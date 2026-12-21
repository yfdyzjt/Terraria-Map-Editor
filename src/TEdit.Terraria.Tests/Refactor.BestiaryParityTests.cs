extern alias Refactor;

using LegacyBestiary = TEdit.Terraria.Bestiary;
using NewBestiary = Refactor::TEdit.Terraria.IReadOnlyBestiary;

namespace TEdit.Terraria.Tests;

internal static class BestiaryParityTests
{
    internal static void AssertEqual(LegacyBestiary expected, NewBestiary actual)
    {
        var counts = new Dictionary<string, int>(expected.NPCKills, StringComparer.Ordinal);
        var near = expected.NPCNear.ToHashSet(StringComparer.Ordinal);
        var talked = expected.NPCChat.ToHashSet(StringComparer.Ordinal);
        var keys = counts.Keys.Union(near).Union(talked).ToArray();
        if (keys.Length != actual.Count)
            throw new InvalidOperationException($"Bestiary.Count: expected {keys.Length}, got {actual.Count}");

        foreach (string id in keys)
        {
            if (!actual.TryGet(id, out var entry))
                throw new InvalidOperationException($"Bestiary[{id}]: missing record");

            int? kills = counts.TryGetValue(id, out int count) ? count : null;
            Check(kills, entry.Kills, nameof(entry.Kills));
            Check(near.Contains(id), entry.Near, nameof(entry.Near));
            Check(talked.Contains(id), entry.Talked, nameof(entry.Talked));

            void Check<T>(T oldValue, T newValue, string field)
            {
                if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    throw new InvalidOperationException(
                        $"Bestiary[{id}].{field}: expected {oldValue ?? (object)"<null>"}, got {newValue ?? (object)"<null>"}");
            }
        }
    }
}
