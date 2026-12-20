using System.IO;
using System.Text;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record Sign(Vector2Int32 Position, string Text = "", TileType Block = TileType.Signs)
    : TileEntity(TileEntityType.Sign, Position, Block)
{
    public const int LegacyLimit = 1000;
    public string Name { get; init; } = string.Empty;

    public new static Sign Load(BinaryReader r, uint version = default)
    {
        string text = r.ReadString();
        int x = r.ReadInt32();
        int y = r.ReadInt32();
        return new Sign(new Vector2Int32(x, y), text);
    }

    public override void Save(BinaryWriter bw, uint version = default)
    {
        bw.Write(Text);
        bw.Write(Position.X);
        bw.Write(Position.Y);
    }

    public static Sign LoadWinPhone(BinaryReader r, uint version, out byte textFlags)
    {
        var position = new Vector2Int32(r.ReadInt16(), r.ReadInt16());
        textFlags = version > 57 ? r.ReadByte() : (byte)0;
        long lengthOffset = r.BaseStream.CanSeek ? r.BaseStream.Position : -1;
        int length = r.ReadInt32();
        if (length < 0 || length > 1_000_000)
            throw new InvalidDataException(
                $"Invalid Windows Phone string length {length} at offset {lengthOffset}.");

        int byteLength = checked(length * (version < 50 ? 1 : 2));
        byte[] bytes = r.ReadBytes(byteLength);
        if (bytes.Length != byteLength)
            throw new EndOfStreamException();
        string text = version < 50 ? Encoding.UTF8.GetString(bytes) : Encoding.Unicode.GetString(bytes);
        return new Sign(position, text);
    }

    public void SaveWinPhone(BinaryWriter writer, uint version, byte textFlags)
    {
        writer.Write(checked((short)Position.X));
        writer.Write(checked((short)Position.Y));
        if (version > 57)
            writer.Write(textFlags);
        WriteWinPhoneString(writer, Text, version);
    }

    private static void WriteWinPhoneString(BinaryWriter writer, string value, uint version)
    {
        value ??= string.Empty;
        byte[] bytes = (version < 50 ? Encoding.UTF8 : Encoding.Unicode).GetBytes(value);
        writer.Write(version < 50 ? bytes.Length : value.Length);
        writer.Write(bytes);
    }
}
