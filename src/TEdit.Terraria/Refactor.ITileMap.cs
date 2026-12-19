using System;
using System.Collections.Generic;
using TEdit.Geometry;

namespace TEdit.Terraria;

public interface IReadOnlyTileMap
{
    Tile Get(Vector2Int32 p);
    bool TryGet(Vector2Int32 p, out Tile tile);
    IEnumerable<(Vector2Int32 Position, Tile Tile)> Enumerate(RectangleInt32 area);
    void CopyTo(RectangleInt32 area, Span<Tile> destination);
    Vector2Int32? GetAnchor(Vector2Int32 p);
}

public interface ITileMap : IReadOnlyTileMap
{
    void Set(Vector2Int32 p, Tile tile);
    void Patch(Vector2Int32 p, TilePatch patch);
    void Clear(Vector2Int32 p, TileLayers layers);
    void Write(RectangleInt32 area, ReadOnlySpan<Tile> source);
}
