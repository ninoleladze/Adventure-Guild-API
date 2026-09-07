using Adventure_Guild_API.Data;
using Adventure_Guild_API.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AdventureGuildApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuildController : ControllerBase
{
    [HttpGet("leaderboard")]
    public IActionResult GetLeaderboard()
    {
        var leaderboard = DataStore.Heroes
            .OrderByDescending(h => h.Gold)
            .Select(h => new
            {
                Hero = h,
                CompletedQuests = DataStore.Quests.Count(q => q.AssignedHeroId == h.Id && q.Status == QuestStatus.Completed)
            })
            .ToList();

        return Ok(leaderboard);
    }

    [HttpGet("stats")]
    public IActionResult GetGuildStats()
    {
        var stats = new
        {
            TotalHeroes = DataStore.Heroes.Count,
            BusyHeroes = DataStore.Heroes.Count(h => h.IsBusy),
            OpenQuests = DataStore.Quests.Count(q => q.Status == QuestStatus.Open),
            CompletedQuests = DataStore.Quests.Count(q => q.Status == QuestStatus.Completed),
            TotalGoldPaid = DataStore.Quests.Where(q => q.Status == QuestStatus.Completed).Sum(q => q.RewardGold)
        };

        return Ok(stats);
    }
}