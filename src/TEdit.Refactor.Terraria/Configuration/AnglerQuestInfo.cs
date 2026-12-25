using System.Text.Json.Serialization;

namespace TEdit.Refactor.Terraria;

internal readonly record struct AnglerQuestInfo
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required AnglerQuestType QuestId { get; init; }
    public required ItemType ItemId { get; init; }
}
