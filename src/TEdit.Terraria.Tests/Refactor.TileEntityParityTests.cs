extern alias Refactor;

using TEdit.Geometry;
using New = Refactor::TEdit.Terraria;

namespace TEdit.Terraria.Tests;

internal static class TileEntityParityTests
{
    private static void Check<T>(T expected, T actual, string path)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"{path}: expected {expected}, got {actual}");
    }

    internal static void AssertEqual(Chest expected, New.Chest actual, int style, ushort block)
    {
        string path = $"Chest[{expected.X},{expected.Y}]";
        Check(New.TileEntityType.Chest, actual.Type, path + ".Type");
        Check(block, (ushort)actual.Block, path + ".Block");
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

    internal static void AssertEqual(Sign expected, New.Sign actual, ushort block)
    {
        string path = $"Sign[{expected.X},{expected.Y}]";
        Check(New.TileEntityType.Sign, actual.Type, path + ".Type");
        Check(block, (ushort)actual.Block, path + ".Block");
        Check(new Vector2Int32(expected.X, expected.Y), actual.Position, path + ".Position");
        Check(expected.Name, actual.Name, path + ".Name");
        Check(expected.Text, actual.Text, path + ".Text");
    }

    internal static void AssertEqual(PressurePlate expected, New.PressurePlate actual)
    {
        string path = $"PressurePlate[{expected.PosX},{expected.PosY}]";
        Check(New.TileEntityType.PressurePlate, actual.Type, path + ".Type");
        Check(New.TileType.WeightedPressurePlate, actual.Block, path + ".Block");
        Check(new Vector2Int32(expected.PosX, expected.PosY), actual.Position, path + ".Position");
    }

    internal static void AssertEqual(TileEntity expected, New.TileEntity actual)
    {
        string path = $"TileEntity[{expected.Id},{expected.PosX},{expected.PosY}]";
        Check(expected.Id, actual.SaveId, path + ".SaveId");
        Check(new Vector2Int32(expected.PosX, expected.PosY), actual.Position, path + ".Position");
        Check((New.TileEntityType)expected.Type, actual.Type, path + ".Type");
        Check((ushort)expected.TileType, (ushort)actual.Block, path + ".Block");
        var sensor = actual as New.LogicSensor;
        var doll = actual as New.DisplayDoll;
        var rack = actual as New.HatRack;
        Check(expected.Npc, (actual as New.TrainingDummy)?.Npc ?? 0, path + ".Npc");
        Check(expected.LogicCheck, sensor?.LogicCheck ?? 0, path + ".LogicCheck");
        Check(expected.On, sensor?.On ?? false, path + ".On");
        Check(expected.Pose, (byte)(doll?.Pose ?? default), path + ".Pose");
        var singleItem = actual switch
        {
            New.ItemFrame entity => entity.SingleItem,
            New.WeaponRack entity => entity.SingleItem,
            New.FoodPlatter entity => entity.SingleItem,
            New.DeadCellsDisplayJar entity => entity.SingleItem,
            New.KiteAnchor entity => entity.SingleItem,
            New.CritterAnchor entity => entity.SingleItem,
            _ => New.Item.Empty
        };
        CheckItem(expected.NetId, expected.StackSize, expected.Prefix, singleItem, path + ".SingleItem");
        CheckSlots(expected.Items, doll?.Items ?? rack?.Items ?? [], path + ".Items");
        CheckSlots(expected.Dyes, doll?.Dyes ?? rack?.Dyes ?? [], path + ".Dyes");
        CheckSlots(expected.Misc, doll?.Misc ?? [], path + ".Misc");
        CheckSlot(expected.Mount, doll?.Mount, path + ".Mount");
        CheckSlot(expected.WeaponDye, doll?.WeaponDye, path + ".WeaponDye");
        CheckSlot(expected.Weapon, doll?.Weapon, path + ".Weapon");
    }

    private static void CheckSlots(IReadOnlyList<TileEntityItem> expected, IReadOnlyList<New.Item> actual, string path)
    {
        Check(expected.Count, actual.Count, path + ".Count");
        for (int i = 0; i < expected.Count; i++)
            CheckSlot(expected[i], actual[i], $"{path}[{i}]");
    }

    private static void CheckSlot(TileEntityItem? expected, New.Item? actual, string path)
    {
        if (expected == null)
            Check(true, actual == null, path + ".IsNull");
        else
            CheckItem(expected.Id, expected.StackSize, expected.Prefix, actual, path);
    }

    private static void CheckItem(int itemType, int stack, byte prefix, New.Item actual, string path)
    {
        Check(false, actual == null, path + ".IsNull");
        Check(itemType, (int)actual.Type, path + ".Type");
        Check(stack, actual.Stack, path + ".Stack");
        Check(prefix, (byte)actual.Prefix, path + ".Prefix");
    }
}
