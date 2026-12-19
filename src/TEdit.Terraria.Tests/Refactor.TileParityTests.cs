extern alias Refactor;

using Shouldly;
using LegacyTile = TEdit.Terraria.Tile;
using NewTile = Refactor::TEdit.Terraria.Tile;

namespace TEdit.Terraria.Tests;

public class TileParityTests
{
    internal static void AssertEqual(in LegacyTile expected, in NewTile actual, int x, int y)
    {
        void Check<T>(T oldValue, T newValue, string field)
        {
            if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                throw new InvalidOperationException($"Tiles[{x},{y}].{field}: expected {oldValue}, got {newValue}");
        }

        Check(expected.IsActive, actual.Active, nameof(actual.Active));
        Check(expected.Type, (ushort)actual.Block, nameof(actual.Block));
        Check(expected.Wall, (ushort)actual.Wall, nameof(actual.Wall));
        Check(expected.U, actual.U, nameof(actual.U));
        Check(expected.V, actual.V, nameof(actual.V));
        Check(expected.BrickStyle, actual.BrickStyle, nameof(actual.BrickStyle));
        Check(expected.TileColor, (byte)actual.BlockPaint, nameof(actual.BlockPaint));
        Check(expected.WallColor, (byte)actual.WallPaint, nameof(actual.WallPaint));
        Check(expected.LiquidType, actual.LiquidType, nameof(actual.LiquidType));
        Check(expected.LiquidAmount, actual.LiquidAmount, nameof(actual.LiquidAmount));
        Check(expected.WireRed, actual.WireRed, nameof(actual.WireRed));
        Check(expected.WireGreen, actual.WireGreen, nameof(actual.WireGreen));
        Check(expected.WireBlue, actual.WireBlue, nameof(actual.WireBlue));
        Check(expected.WireYellow, actual.WireYellow, nameof(actual.WireYellow));
        Check(expected.Actuator, actual.Actuator, nameof(actual.Actuator));
        Check(expected.InActive, actual.Actuated, nameof(actual.Actuated));
        Check(expected.InvisibleBlock, actual.InvisibleBlock, nameof(actual.InvisibleBlock));
        Check(expected.InvisibleWall, actual.InvisibleWall, nameof(actual.InvisibleWall));
        Check(expected.FullBrightBlock, actual.FullBrightBlock, nameof(actual.FullBrightBlock));
        Check(expected.FullBrightWall, actual.FullBrightWall, nameof(actual.FullBrightWall));
        Check(expected.v0_Lit, actual.LegacyLit, nameof(actual.LegacyLit));
    }
}
