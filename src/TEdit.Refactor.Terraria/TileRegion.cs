namespace TEdit.Refactor.Terraria;

public abstract class TileRegion(int width, int height)
{
    public TileMap Tiles { get; } = new TileMap(width, height);
    public TileEntityCollection TileEntities { get; } = new TileEntityCollection();

    public int Width => Tiles.Width;
    public int Height => Tiles.Height;
}
