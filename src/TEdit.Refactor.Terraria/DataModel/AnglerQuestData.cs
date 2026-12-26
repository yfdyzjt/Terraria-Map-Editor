using System.Text.Json.Serialization;

namespace TEdit.Refactor.Terraria.DataModel;

public readonly record struct AnglerQuestData
{
    public required AnglerQuestType QuestId { get; init; }
    public required ItemType ItemId { get; init; }
}
