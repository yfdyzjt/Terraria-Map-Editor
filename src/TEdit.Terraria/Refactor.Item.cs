#nullable enable
using System;
using System.Linq;

namespace TEdit.Terraria;

public sealed record Item(ItemType Type, int Stack, PrefixType Prefix = PrefixType.None)
{
    public static Item Empty { get; } = new(ItemType.None, 0);

    public bool IsValid => Stack > 0 && (int)Type > 0;

    public static Item FromName(string name, Configuration? configuration = null)
    {
        var item = (configuration ?? Configuration.Default).Items.First(x => x.Name == name);
        return item.Type == ItemType.None ? Empty : new Item(item.Type, 1);
    }

    public Item WithType(ItemType type)
    {
        return new Item(type, type == ItemType.None ? 0 : Stack == 0 ? 1 : Stack, Prefix);
    }

    public Item WithStack(int stack, Configuration? configuration = null)
    {
        var item = (configuration ?? Configuration.Default).GetItem(Type);
        int max = Int16.MaxValue;
        if (item != null && item.MaxStackSize > 0)
        {
            max = item.MaxStackSize;
        }

        int validValue = stack;
        if (validValue > max)
            validValue = max;
        if (validValue < 0)
            validValue = 0;

        return this with { Stack = validValue };
    }

    /// <summary>Display name for the UI: localized item name, empty for an empty slot.</summary>
    public string GetLocalizedName(Configuration? configuration = null)
    {
        var name = (configuration ?? Configuration.Default).GetLocalizedName(ContentKind.Item, (int)Type);
        return name ?? (Type != ItemType.None ? $"[unknown:{(int)Type}]" : string.Empty);
    }

    public string GetPrefixName(Configuration? configuration = null)
    {
        return (configuration ?? Configuration.Default).GetLocalizedName(ContentKind.Prefix, (int)Prefix) ?? "Unknown " + ((byte)Prefix).ToString();
    }

    /// <summary>Stable English identity used by scripts and search; "[empty]" for an empty slot.</summary>
    public string GetName(Configuration? configuration = null)
    {
        var item = (configuration ?? Configuration.Default).GetItem(Type);
        if (item != null)
            return item.Name;

        return Type != ItemType.None ? $"[unknown:{(int)Type}]" : "[empty]";
    }
}
