using Adventure_Guild_API.Enums;
using Adventure_Guild_API.Models;

namespace Adventure_Guild_API.Data
{
    public static class DataStore
    {
        public static List<Hero> Heroes { get; set; } = new()
    {
        new Hero { Id = 1, Name = "Tariel", Class = HeroClass.Warrior, Level = 12, Gold = 300, Xp = 0, IsBusy = false },
        new Hero { Id = 2, Name = "Nestan", Class = HeroClass.Mage, Level = 20, Gold = 150, Xp = 0, IsBusy = false },
        new Hero { Id = 3, Name = "Avtandil", Class = HeroClass.Archer, Level = 8, Gold = 90, Xp = 0, IsBusy = false },
        new Hero { Id = 4, Name = "Tinatin", Class = HeroClass.Healer, Level = 15, Gold = 500, Xp = 0, IsBusy = false }
    };

        public static List<Quest> Quests { get; set; } = new()
    {
        new Quest { Id = 1, Title = "მგლების განდევნა", Difficulty = 5, RewardGold = 50, RewardXp = 30, Status = QuestStatus.Open, AssignedHeroId = null },
        new Quest { Id = 2, Title = "დაკარგული ქარავანი", Difficulty = 10, RewardGold = 120, RewardXp = 80, Status = QuestStatus.Open, AssignedHeroId = null },
        new Quest { Id = 3, Title = "დრაკონის ბუნაგი", Difficulty = 30, RewardGold = 1000, RewardXp = 500, Status = QuestStatus.Open, AssignedHeroId = null },
        new Quest { Id = 4, Title = "მოჩვენებათა კოშკი", Difficulty = 18, RewardGold = 400, RewardXp = 200, Status = QuestStatus.Open, AssignedHeroId = null },
        new Quest { Id = 5, Title = "ყაჩაღების ბანაკი", Difficulty = 12, RewardGold = 200, RewardXp = 100, Status = QuestStatus.Open, AssignedHeroId = null }
    };
    }
}
