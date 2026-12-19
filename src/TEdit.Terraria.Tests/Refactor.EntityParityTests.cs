extern alias Refactor;

using TEdit.Geometry;
using New = Refactor::TEdit.Terraria;

namespace TEdit.Terraria.Tests;

public class EntityParityTests
{
    private static void Check<T>(T expected, T actual, string path)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"{path}: expected {expected}, got {actual}");
    }

    internal static void AssertEqual(Chest expected, New.Chest actual, int style)
    {
        string path = $"Chest[{expected.X},{expected.Y}]";
        Check(new Vector2Int32(expected.X, expected.Y), actual.Position, path + ".Position");
        Check(expected.Name, actual.Name, path + ".Name");
        Check(style, actual.Style, path + ".Style");
        Check(expected.MaxItems, actual.SlotCount, path + ".SlotCount");
        Check(expected.Items.Count, actual.Items.Length, path + ".Items.Count");
        for (int i = 0; i < expected.Items.Count; i++)
        {
            var item = expected.Items[i];
            CheckItem(item.NetId, item.StackSize, item.Prefix, actual.Items[i], $"{path}.Items[{i}]");
        }
    }

    internal static void AssertEqual(Sign expected, New.Sign actual)
    {
        string path = $"Sign[{expected.X},{expected.Y}]";
        Check(new Vector2Int32(expected.X, expected.Y), actual.Position, path + ".Position");
        Check(expected.Name, actual.Name, path + ".Name");
        Check(expected.Text, actual.Text, path + ".Text");
    }

    internal static void AssertEqual(NPC expected, New.Npc actual, bool isMob)
    {
        string path = $"Npc[{expected.SpriteId},{expected.Position?.X},{expected.Position?.Y}]";
        Check(isMob, actual.IsMob, path + ".IsMob");
        Check(expected.SpriteId, (int)actual.NpcType, path + ".NpcType");
        Check(expected.Name, actual.Name, path + ".Name");
        Check(expected.DisplayName, actual.DisplayName, path + ".DisplayName");
        Check(expected.TownNpcVariationIndex, actual.TownNpcVariationIndex, path + ".TownNpcVariationIndex");
        Check(expected.IsHomeless, actual.IsHomeless, path + ".IsHomeless");
        Check(expected.HomelessDespawn, actual.HomelessDespawn, path + ".HomelessDespawn");
        Check(expected.Home?.ToVector2Int32(), actual.Home, path + ".Home");
        Check(expected.Position?.X, actual.Position.X, path + ".Position.X");
        Check(expected.Position?.Y, actual.Position.Y, path + ".Position.Y");
    }

    internal static void AssertEqual(PressurePlate expected, New.PressurePlate actual) =>
        Check(new Vector2Int32(expected.PosX, expected.PosY), actual.Position,
            $"PressurePlate[{expected.PosX},{expected.PosY}].Position");

    internal static void AssertEqual(TownManager expected, New.Room actual)
    {
        string path = $"Room[{expected.NpcId},{expected.Home}]";
        Check(expected.NpcId, (int)actual.NpcType, path + ".NpcType");
        Check(expected.Home, actual.Home, path + ".Home");
    }

    internal static void AssertEqual(TileEntity expected, New.TileEntity actual)
    {
        string path = $"TileEntity[{expected.Id},{expected.PosX},{expected.PosY}]";
        Check(expected.Id, actual.SaveId, path + ".SaveId");
        Check(new Vector2Int32(expected.PosX, expected.PosY), actual.Position, path + ".Position");
        Check(expected.Type, (byte)actual.EntityType, path + ".EntityType");
        Check((ushort)expected.TileType, (ushort)actual.Block, path + ".Block");
        Check(expected.Npc, actual.Npc, path + ".Npc");
        Check(expected.LogicCheck, actual.LogicCheck, path + ".LogicCheck");
        Check(expected.On, actual.On, path + ".On");
        Check(expected.Pose, (byte)actual.Pose, path + ".Pose");
        CheckItem(expected.NetId, expected.StackSize, expected.Prefix, actual.SingleItem, path + ".SingleItem");
        CheckSlots(expected.Items, actual.Items, path + ".Items");
        CheckSlots(expected.Dyes, actual.Dyes, path + ".Dyes");
        CheckSlots(expected.Misc, actual.Misc, path + ".Misc");
    }

    private static void CheckSlots(IReadOnlyList<TileEntityItem> expected, IReadOnlyList<New.Item> actual, string path)
    {
        Check(expected.Count, actual.Count, path + ".Count");
        for (int i = 0; i < expected.Count; i++)
        {
            var item = expected[i];
            Check(item == null, actual[i] == null, $"{path}[{i}].IsNull");
            if (item == null) continue;
            CheckItem(item.Id, item.StackSize, item.Prefix, actual[i], $"{path}[{i}]");
        }
    }

    private static void CheckItem(int itemType, int stack, byte prefix, New.Item actual, string path)
    {
        Check(itemType, (int)actual.Type, path + ".Type");
        Check(stack, actual.Stack, path + ".Stack");
        Check(prefix, (byte)actual.Prefix, path + ".Prefix");
    }
}
