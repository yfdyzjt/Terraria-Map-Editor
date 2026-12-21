extern alias Refactor;

using LegacyPowers = TEdit.Terraria.CreativePowers;
using LegacyId = TEdit.Terraria.CreativePowerId;
using NewPowers = Refactor::TEdit.Terraria.CreativePowers;

namespace TEdit.Terraria.Tests;

internal static class CreativePowersParityTests
{
    internal static void AssertEqual(LegacyPowers expected, NewPowers actual)
    {
        Check(expected.GetPowerBool(LegacyId.time_setfrozen), actual.FreezeTime, nameof(actual.FreezeTime));
        Check(expected.GetPowerBool(LegacyId.godmode), actual.GodMode, nameof(actual.GodMode));
        Check(expected.GetPowerFloat(LegacyId.time_setspeed), actual.TimeSpeed, nameof(actual.TimeSpeed));
        Check(expected.GetPowerBool(LegacyId.rain_setfrozen), actual.FreezeRain, nameof(actual.FreezeRain));
        Check(expected.GetPowerBool(LegacyId.wind_setfrozen), actual.FreezeWind, nameof(actual.FreezeWind));
        Check(expected.GetPowerBool(LegacyId.increaseplacementrange), actual.IncreasePlacementRange, nameof(actual.IncreasePlacementRange));
        Check(expected.GetPowerFloat(LegacyId.setdifficulty), actual.Difficulty, nameof(actual.Difficulty));
        Check(expected.GetPowerBool(LegacyId.biomespread_setfrozen), actual.FreezeBiomeSpread, nameof(actual.FreezeBiomeSpread));
        Check(expected.GetPowerFloat(LegacyId.setspawnrate), actual.SpawnRate, nameof(actual.SpawnRate));

        static void Check<T>(T? oldValue, T? newValue, string field) where T : struct
        {
            if (!Nullable.Equals(oldValue, newValue))
                throw new InvalidOperationException(
                    $"CreativePowers.{field}: expected {oldValue?.ToString() ?? "<null>"}, got {newValue?.ToString() ?? "<null>"}");
        }
    }
}
