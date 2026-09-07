namespace Adventure_Guild_API.Requests.Quest
{
    public class CreateQuestRequest
    {
        public string Title { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public int RewardGold { get; set; }
        public int RewardXp { get; set; }
    }
}
