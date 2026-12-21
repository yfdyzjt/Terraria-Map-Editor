extern alias Refactor;

using LegacyNpc = TEdit.Terraria.NPC;
using NewNpc = Refactor::TEdit.Terraria.Npc;

namespace TEdit.Terraria.Tests;

internal static class NpcParityTests
{
    internal static void AssertEqual(LegacyNpc expected, NewNpc actual, bool isMob = false)
    {
        void Check<T>(T oldValue, T newValue, string field)
        {
            if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                throw new InvalidOperationException(
                    $"Npc[{actual.Id}].{field}: expected {oldValue ?? (object)"<null>"}, got {newValue ?? (object)"<null>"}");
        }

        Check(isMob, actual.IsMob, nameof(actual.IsMob));
        Check(expected.SpriteId, (int)actual.Type, nameof(actual.Type));
        Check(expected.Name, actual.Name, nameof(actual.Name));
        Check(expected.DisplayName, actual.DisplayName, nameof(actual.DisplayName));
        Check(expected.Position?.X, actual.Position.X, "Position.X");
        Check(expected.Position?.Y, actual.Position.Y, "Position.Y");
        Check(expected.Home?.X, actual.Home?.X, "Home.X");
        Check(expected.Home?.Y, actual.Home?.Y, "Home.Y");
        Check(expected.IsHomeless, actual.IsHomeless, nameof(actual.IsHomeless));
        Check(expected.HomelessDespawn, actual.HomelessDespawn, nameof(actual.HomelessDespawn));
        Check(expected.TownNpcVariationIndex, actual.TownNpcVariationIndex, nameof(actual.TownNpcVariationIndex));
    }
}
