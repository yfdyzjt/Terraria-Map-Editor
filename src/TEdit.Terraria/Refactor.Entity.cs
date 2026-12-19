namespace TEdit.Terraria;

public abstract record Entity
{
    public int Id { get; init; }
    public abstract EntityType Type { get; }
}
