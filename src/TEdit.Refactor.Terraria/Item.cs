using TEdit.Refactor.Terraria.Types;

namespace TEdit.Refactor.Terraria;

/// <summary>A mutable item value independent of its storage location.</summary>
/// <remarks>The default value is empty. Changing one property does not adjust the others.</remarks>
public record struct Item(ItemType Type, int Stack, PrefixType Prefix);
