using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TEdit.Terraria;

public readonly record struct BestiaryEntry(int? Kills = null, bool Near = false, bool Talked = false)
{
    public bool IsEmpty => Kills is null && !Near && !Talked;
}

public readonly record struct BestiaryProgress(int Discovered, int Total)
{
    public float CompletionPercent => Total == 0 ? 1f : (float)Discovered / Total;
}

public interface IReadOnlyBestiary : IReadOnlyCollection<KeyValuePair<string, BestiaryEntry>>
{
    BestiaryEntry? Get(string bestiaryId);
    bool TryGet(string bestiaryId, out BestiaryEntry entry);
    BestiaryProgress GetProgress(int worldId, Configuration? configuration = null);
}

public interface IBestiary : IReadOnlyBestiary
{
    void Set(string bestiaryId, BestiaryEntry entry);
    bool Remove(string bestiaryId);
    void Clear();
}

public sealed class Bestiary : IBestiary
{
    public const int MaxKills = 999_999_999;

    private readonly Dictionary<string, int> _kills = new(StringComparer.Ordinal);
    private readonly HashSet<string> _near = new(StringComparer.Ordinal);
    private readonly HashSet<string> _talked = new(StringComparer.Ordinal);

    private IEnumerable<string> Keys => _kills.Keys.Union(_near).Union(_talked);
    public int Count => Keys.Count();

    public BestiaryEntry? Get(string bestiaryId) =>
        TryGet(bestiaryId, out var entry) ? entry : null;

    public bool TryGet(string bestiaryId, out BestiaryEntry entry)
    {
        ArgumentException.ThrowIfNullOrEmpty(bestiaryId);
        entry = new BestiaryEntry(
            _kills.TryGetValue(bestiaryId, out int count) ? count : null,
            _near.Contains(bestiaryId),
            _talked.Contains(bestiaryId));
        return !entry.IsEmpty;
    }

    public void Set(string bestiaryId, BestiaryEntry entry)
    {
        ArgumentException.ThrowIfNullOrEmpty(bestiaryId);
        if (entry.Kills is int kills)
            _kills[bestiaryId] = Math.Clamp(kills, 0, MaxKills);
        else
            _kills.Remove(bestiaryId);

        if (entry.Near) _near.Add(bestiaryId);
        else _near.Remove(bestiaryId);

        if (entry.Talked) _talked.Add(bestiaryId);
        else _talked.Remove(bestiaryId);
    }

    public bool Remove(string bestiaryId)
    {
        ArgumentException.ThrowIfNullOrEmpty(bestiaryId);
        return _kills.Remove(bestiaryId) | _near.Remove(bestiaryId) | _talked.Remove(bestiaryId);
    }

    public void Clear()
    {
        _kills.Clear();
        _near.Clear();
        _talked.Clear();
    }

    public BestiaryProgress GetProgress(int worldId, Configuration? configuration = null) =>
        (configuration ?? Configuration.Default).Bestiary.GetProgress(this, worldId);

    public IEnumerator<KeyValuePair<string, BestiaryEntry>> GetEnumerator()
    {
        foreach (string id in Keys)
        {
            TryGet(id, out var entry);
            yield return new(id, entry);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
