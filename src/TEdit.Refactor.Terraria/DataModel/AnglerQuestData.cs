using System.Text.Json.Serialization;

namespace TEdit.Refactor.Terraria.DataModel;

internal readonly record struct AnglerQuestData
{
    public required AnglerQuestType QuestId { get; init; }
    public required ItemType ItemId { get; init; }
}
