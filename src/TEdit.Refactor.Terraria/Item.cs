using TEdit.Refactor.Terraria.Types;

namespace TEdit.Refactor.Terraria;

public record struct Item(ItemType Type, int Stack, PrefixType Prefix);
