namespace TEdit.Refactor.Terraria.DataModel;

public sealed class ItemData
{
    public ItemType Id { get; init; }
    public string Name { get; init; } = "UNKNOWN";
    public string? Key { get; init; }

    public float Scale { get; init; } = 1f;
    public int MaxStackSize { get; init; }

    // Category flags
    public bool IsFood { get; init; }
    public bool IsKite { get; init; }
    public bool IsCritter { get; init; }
    public bool IsAccessory { get; init; }
    public bool IsRackable { get; init; }
    public bool IsMount { get; init; }

    // Armor slot indexes (null = not an armor piece)
    public int? Head { get; init; }
    public int? Body { get; init; }
    public int? Legs { get; init; }

    // Head armor hair visibility flags (from ArmorIDs.Head.Sets)
    // null = not a head item. When both are false/null, helmet fully covers hair.
    public bool? DrawFullHair { get; init; }
    public bool? DrawHatHair { get; init; }

    // Accessory slot indexes (null = not this accessory type)
    public int? WingSlot { get; init; }
    public int? BackSlot { get; init; }
    public int? BalloonSlot { get; init; }
    public int? ShoeSlot { get; init; }
    public int? WaistSlot { get; init; }
    public int? NeckSlot { get; init; }
    public int? FaceSlot { get; init; }
    public int? ShieldSlot { get; init; }
    public int? HandOnSlot { get; init; }
    public int? HandOffSlot { get; init; }
    public int? FrontSlot { get; init; }

    // Tile/wall placement: which tile or wall this item places (null = none)
    public TileType? CreateTile { get; init; }
    public WallType? CreateWall { get; init; }

    // Texture alias: when set, use Item_{TextureId}.xnb instead of Item_{Id}.xnb
    // From ItemID.Sets.TextureCopyLoad — trapped chests, etc.
    public ItemType? TextureId { get; init; }

    // Kill tally index (0 = none)
    public BannerType Tally { get; init; }

    // Item rarity name (Master, Expert, Quest, Gray, White, Blue, Green, etc.)
    public string Rarity { get; init; } = "White";
}
