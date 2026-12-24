namespace TEdit.Refactor.Terraria;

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

    public ref Tile this[int x, int y]
    {
        get
        {
            if ((uint)x >= (uint)Width || (uint)y >= (uint)Height)
                throw new IndexOutOfRangeException();

            return ref _tiles[x * Height + y];
        }
    }

    public Span<Tile> GetColumn(int x)
    {
        if ((uint)x >= (uint)Width)
            throw new ArgumentOutOfRangeException(nameof(x));

        return _tiles.AsSpan(x * Height, Height);
    }
}
