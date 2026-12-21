namespace TEdit.Terraria;

public sealed class CreativePowers
{
    public bool? FreezeTime { get; set; }
    public bool? GodMode { get; set; } // player only
    public bool? FreezeRain { get; set; }
    public bool? FreezeWind { get; set; }
    public bool? IncreasePlacementRange { get; set; } // player only
    public bool? FreezeBiomeSpread { get; set; }

    public float? TimeSpeed { get; set; }
    public float? Difficulty { get; set; }
    public float? SpawnRate { get; set; }
}
