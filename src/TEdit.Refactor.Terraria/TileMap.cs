namespace TEdit.Refactor.Terraria;

/// <summary>A fixed-size grid of tiles stored in contiguous columns.</summary>
public sealed class TileMap
{
    private readonly Tile[] _tiles;

    public int Width { get; }
    public int Height { get; }

    public TileMap(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(width);
        ArgumentOutOfRangeException.ThrowIfNegative(height);

        Width = width;
        Height = height;

        _tiles = new Tile[checked(width * height)];
    }

    /// <summary>Returns a writable reference to the tile at zero-based coordinates.</summary>
    public ref Tile this[int x, int y]
    {
        get
        {
            if ((uint)x >= (uint)Width || (uint)y >= (uint)Height)
                throw new IndexOutOfRangeException();

            return ref _tiles[x * Height + y];
        }
    }

    /// <summary>Returns a writable view of one column, ordered from top to bottom.</summary>
    public Span<Tile> GetColumn(int x)
    {
        if ((uint)x >= (uint)Width)
            throw new ArgumentOutOfRangeException(nameof(x));

        return _tiles.AsSpan(x * Height, Height);
    }
}
