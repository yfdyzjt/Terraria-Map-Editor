namespace TEdit.Refactor.Terraria.Types;

/// <summary>Combined block shape, including half blocks and slopes.</summary>
public enum BrickStyle : byte
{
    Full = 0,
    HalfBrick = 1,
    SlopeTopRight = 2,
    SlopeTopLeft = 3,
    SlopeBottomRight = 4,
    SlopeBottomLeft = 5,
}
