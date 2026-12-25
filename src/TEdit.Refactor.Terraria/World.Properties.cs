using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed partial class World
{
    #region File Metadata

    public uint Version { get; internal set; }
    public uint FileRevision { get; internal set; }
    public bool IsFavorite { get; set; }
    public bool IsV0 { get; internal set; }
    public bool IsChinese { get; internal set; }
    public bool IsConsole { get; internal set; }
    public bool IsWinPhone { get; internal set; }
    internal bool[] TileFrameImportant { get; set; } = [];

    #endregion

    #region World

    public string Title { get; set; } = string.Empty;
    public string Seed { get; set; } = string.Empty;
    public ulong WorldGenVersion { get; internal set; }
    public Guid WorldGuid { get; set; }
    public int WorldId { get; set; }

    public float LeftWorld { get; set; }
    public float RightWorld { get; set; }
    public float TopWorld { get; set; }
    public float BottomWorld { get; set; }
    public int GameMode { get; set; }

    #endregion

    #region Secret Seeds

    public bool DrunkWorld { get; set; }
    public bool GoodWorld { get; set; }
    public bool TenthAnniversaryWorld { get; set; }
    public bool DontStarveWorld { get; set; }
    public bool NotTheBeesWorld { get; set; }
    public bool RemixWorld { get; set; }
    public bool NoTrapsWorld { get; set; }
    public bool ZenithWorld { get; set; }
    public bool SkyblockWorld { get; set; }

    public bool VampireSeed { get; set; }
    public bool InfectedSeed { get; set; }
    public bool DualDungeonsSeed { get; set; }
    public bool MoreLightningSeed { get; set; }
    public bool NoLightningSeed { get; set; }
    public bool NoSpidersSeed { get; set; }

    #endregion

    #region World History

    public long CreationTime { get; set; }
    public long LastPlayed { get; set; }

    #endregion

    #region Regional Styles

    public RegionalStyles TreeStyles { get; } = new();
    public RegionalStyles CaveBackStyles { get; } = new();

    public int IceBackStyle { get; set; }
    public int JungleBackStyle { get; set; }
    public int HellBackStyle { get; set; }

    #endregion

    #region Spawn Locations

    public int SpawnX { get; set; }
    public int SpawnY { get; set; }
    public int DungeonX { get; set; }
    public int DungeonY { get; set; }

    public bool TeamBasedSpawnsSeed { get; set; }
    public List<Vector2Int32> TeamSpawns { get; } = [];

    #endregion

    #region World Layers

    public double GroundLevel { get; set; }
    public double RockLevel { get; set; }

    #endregion

    #region Time

    public byte MoonType { get; set; }
    public double Time { get; set; }
    public bool DayTime { get; set; }
    public int MoonPhase { get; set; }
    public bool BloodMoon { get; set; }
    public bool IsEclipse { get; set; }

    public bool FastForwardTime { get; set; }
    public byte SundialCooldown { get; set; }
    public bool FastForwardTimeToDusk { get; set; }
    public byte MoondialCooldown { get; set; }

    #endregion

    #region Bosses

    public bool DownedBoss1EyeofCthulhu { get; set; }
    public bool DownedBoss2EaterofWorlds { get; set; }
    public bool DownedBoss3Skeletron { get; set; }
    public bool DownedQueenBee { get; set; }

    public bool DownedMechBoss1TheDestroyer { get; set; }
    public bool DownedMechBoss2TheTwins { get; set; }
    public bool DownedMechBoss3SkeletronPrime { get; set; }
    public bool DownedMechBossAny =>
        DownedMechBoss1TheDestroyer || DownedMechBoss2TheTwins || DownedMechBoss3SkeletronPrime;

    public bool DownedPlantBoss { get; set; }
    public bool DownedGolemBoss { get; set; }
    public bool DownedSlimeKingBoss { get; set; }
    public bool DownedFishron { get; set; }
    public bool DownedLunaticCultist { get; set; }
    public bool DownedMoonlord { get; set; }
    public bool DownedEmpressOfLight { get; set; }
    public bool DownedQueenSlime { get; set; }
    public bool DownedDeerclops { get; set; }

    #endregion

    #region World Progression

    public bool IsCrimson { get; set; }
    public bool ShadowOrbSmashed { get; set; }
    public bool SpawnMeteor { get; set; }
    public int ShadowOrbCount { get; set; }
    public int AltarCount { get; set; }
    public bool HardMode { get; set; }
    public bool DownedWallOfFlesh { get => HardMode; set => HardMode = value; }
    public bool PartyOfDoom { get; set; }

    #endregion

    #region Invasions

    public bool DownedGoblins { get; set; }
    public bool DownedClown { get; set; }
    public bool DownedFrost { get; set; }
    public bool DownedPirates { get; set; }
    public bool DownedMartians { get; set; }

    public int InvasionDelay { get; set; }
    public int InvasionSize { get; set; }
    public int InvasionType { get; set; }
    public double InvasionX { get; set; }
    public int InvasionSizeStart { get; set; }

    public bool DownedDD2InvasionT1 { get; set; }
    public bool DownedDD2InvasionT2 { get; set; }
    public bool DownedDD2InvasionT3 { get; set; }

    #endregion

    #region Weather

    public double SlimeRainTime { get; set; }
    public bool IsRaining { get; set; }
    public int TempRainTime { get; set; }
    public float TempMaxRain { get; set; }

    public float CloudBgActive { get; set; }
    public short NumClouds { get; set; }
    public float WindSpeedSet { get; set; }

    public bool SandStormHappening { get; set; }
    public int SandStormTimeLeft { get; set; }
    public float SandStormSeverity { get; set; }
    public float SandStormIntendedSeverity { get; set; }

    public int TempMeteorShowerCount { get; set; }
    public int TempCoinRain { get; set; }

    #endregion

    #region Ores

    public int SavedOreTiersCobalt { get; set; }
    public int SavedOreTiersMythril { get; set; }
    public int SavedOreTiersAdamantite { get; set; }

    public int SavedOreTiersCopper { get; set; }
    public int SavedOreTiersIron { get; set; }
    public int SavedOreTiersSilver { get; set; }
    public int SavedOreTiersGold { get; set; }

    #endregion

    #region Backgrounds

    public byte BgTree { get; set; }
    public byte BgTree2 { get; set; }
    public byte BgTree3 { get; set; }
    public byte BgTree4 { get; set; }

    public byte BgCorruption { get; set; }
    public byte BgJungle { get; set; }
    public byte BgSnow { get; set; }
    public byte BgHallow { get; set; }
    public byte BgCrimson { get; set; }
    public byte BgDesert { get; set; }
    public byte BgOcean { get; set; }
    public byte MushroomBg { get; set; }
    public byte UnderworldBg { get; set; }

    public int JungleTreeTop { get; set; }
    internal int[] ExtraTreeTopVariations { get; set; } = [];

    #endregion

    #region Angler

    public List<string> Anglers { get; } = [];
    public bool SavedAngler { get; set; }
    public AnglerQuestType AnglerQuest { get; set; }

    #endregion

    #region Banners

    public BannerCollection Banners { get; } = new();

    #endregion

    #region Events

    public bool DownedHalloweenKing { get; set; }
    public bool DownedHalloweenTree { get; set; }
    public bool DownedChristmasQueen { get; set; }
    public bool DownedSanta { get; set; }
    public bool DownedChristmasTree { get; set; }

    public int CultistDelay { get; set; }
    public bool DownedCelestialSolar { get; set; }
    public bool DownedCelestialVortex { get; set; }
    public bool DownedCelestialNebula { get; set; }
    public bool DownedCelestialStardust { get; set; }
    public bool CelestialSolarActive { get; set; }
    public bool CelestialVortexActive { get; set; }
    public bool CelestialNebulaActive { get; set; }
    public bool CelestialStardustActive { get; set; }
    public bool Apocalypse { get; set; }

    public bool PartyManual { get; set; }
    public bool PartyGenuine { get; set; }
    public int PartyCooldown { get; set; }

    public int LanternNightCooldown { get; set; }
    public bool LanternNightGenuine { get; set; }
    public bool LanternNightManual { get; set; }
    public bool LanternNightNextNightIsGenuine { get; set; }

    public bool ForceHalloweenForToday { get; set; }
    public bool ForceXMasForToday { get; set; }
    public bool ForceHalloweenForever { get; set; }
    public bool ForceXMasForever { get; set; }

    #endregion

    #region Town NPCs

    public bool SavedGoblin { get; set; }
    public bool SavedWizard { get; set; }
    public bool SavedMech { get; set; }
    public bool SavedStylist { get; set; }
    public bool SavedTaxCollector { get; set; }
    public bool SavedGolfer { get; set; }
    public bool SavedBartender { get; set; }

    public bool CombatBookUsed { get; set; }
    public bool CombatBookVolumeTwoWasUsed { get; set; }
    public bool PeddlersSatchelWasUsed { get; set; }

    public bool BoughtCat { get; set; }
    public bool BoughtDog { get; set; }
    public bool BoughtBunny { get; set; }

    public bool UnlockedMerchantSpawn { get; set; }
    public bool UnlockedDemolitionistSpawn { get; set; }
    public bool UnlockedPartyGirlSpawn { get; set; }
    public bool UnlockedDyeTraderSpawn { get; set; }
    public bool UnlockedTruffleSpawn { get; set; }
    public bool UnlockedArmsDealerSpawn { get; set; }
    public bool UnlockedNurseSpawn { get; set; }
    public bool UnlockedPrincessSpawn { get; set; }

    public bool UnlockedSlimeBlueSpawn { get; set; }
    public bool UnlockedSlimeGreenSpawn { get; set; }
    public bool UnlockedSlimeOldSpawn { get; set; }
    public bool UnlockedSlimePurpleSpawn { get; set; }
    public bool UnlockedSlimeRainbowSpawn { get; set; }
    public bool UnlockedSlimeRedSpawn { get; set; }
    public bool UnlockedSlimeYellowSpawn { get; set; }
    public bool UnlockedSlimeCopperSpawn { get; set; }

    #endregion

    #region World Manifest and Extra Data

    public string WorldManifestData { get; internal set; } = string.Empty;
    internal byte[] UnknownData { get; set; } = [];

    #endregion

    #region NPCs

    public NpcCollection Npcs { get; } = new();
    public TownNpcCollection TownNpcs { get; } = new();

    #endregion

    #region Bestiary

    public Bestiary Bestiary { get; } = new();

    #endregion

    #region Creative Powers

    public CreativePowers CreativePowers { get; } = new();

    #endregion
}
