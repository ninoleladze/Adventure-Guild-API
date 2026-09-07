using Adventure_Guild_API.Enums;

namespace Adventure_Guild_API.Models
{
    public class Quest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public int RewardGold { get; set; }
        public int RewardXp { get; set; }
        public QuestStatus Status { get; set; } = QuestStatus.Open;
        public int? AssignedHeroId { get; set; }
    }
}
