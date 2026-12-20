namespace TEdit.Terraria;

public enum TileEntityType : short
{
    Chest = -1,
    Sign = -2,
    PressurePlate = -3,
    TrainingDummy = 0,
    ItemFrame = 1,
    LogicSensor = 2,
    DisplayDoll = 3,
    WeaponRack = 4,
    HatRack = 5,
    FoodPlatter = 6,
    TeleportationPylon = 7,
    DeadCellsDisplayJar = 8,
    KiteAnchor = 9,
    CritterAnchor = 10,
    // LeashedEntityAnchorWithItem: abstract - not a tile entity type
}

public enum DisplayDollPoseType : byte
{
    Standing,
    Sitting,
    Jumping,
    Walking,
    Use1,
    Use2,
    Use3,
    Use4,
    Use5,
}
