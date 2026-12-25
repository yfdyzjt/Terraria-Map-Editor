using System.Collections;
using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class TileEntityCollection : IReadOnlyCollection<TileEntity>
{
    private readonly OrderedDictionary<Vector2Int32, Chest> _chests = new();
    private readonly OrderedDictionary<Vector2Int32, Sign> _signs = new();
    private readonly OrderedDictionary<Vector2Int32, (int Id, TileEntity Entity)> _entities = new();
    private readonly OrderedDictionary<Vector2Int32, PressurePlate> _pressurePlates = new();

    public int Count => _chests.Count + _signs.Count + _entities.Count + _pressurePlates.Count;

    public IEnumerator<TileEntity> GetEnumerator()
    {
        foreach (var chest in _chests.Values)
            yield return chest;

        foreach (var sign in _signs.Values)
            yield return sign;

        foreach (var (_, entity) in _entities.Values)
            yield return entity;

        foreach (var plate in _pressurePlates.Values)
            yield return plate;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
