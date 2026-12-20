using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record TeleportationPylon(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.TeleportationPylon, Position, TileType.TeleportationPylon, SaveId)
{
    internal static TeleportationPylon LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId);

    private protected override void SavePayload(BinaryWriter bw, uint version) // teleportation pylon
    {
    }
}
