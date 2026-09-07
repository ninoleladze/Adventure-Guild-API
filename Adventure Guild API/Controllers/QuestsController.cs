using Adventure_Guild_API.Data;
using Adventure_Guild_API.Enums;
using Adventure_Guild_API.Models;
using Adventure_Guild_API.Requests.Quest;
using Microsoft.AspNetCore.Mvc;
namespace AdventureGuildApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetQuests(
        [FromQuery] QuestStatus? status,
        [FromQuery] int? maxDifficulty,
        [FromQuery] SortType? sortBy)
    {
        IEnumerable<Quest> query = DataStore.Quests;

        if (status.HasValue)
        {
            query = query.Where(q => q.Status == status.Value);
        }

        if (maxDifficulty.HasValue)
        {
            query = query.Where(q => q.Difficulty <= maxDifficulty.Value);
        }

        if (sortBy.HasValue)
        {
            query = sortBy.Value switch
            {
                SortType.Reward => query.OrderByDescending(q => q.RewardGold),
                SortType.Difficulty => query.OrderBy(q => q.Difficulty),
                _ => query
            };
        }

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetQuestById(int id)
    {
        var quest = DataStore.Quests.FirstOrDefault(q => q.Id == id);
        if (quest == null)
            return NotFound(new { error = "Quest not found" });

        return Ok(quest);
    }

    [HttpPost]
    public IActionResult CreateQuest([FromBody] CreateQuestRequest request)
    {
        if (request.Difficulty < 1 || request.Difficulty > 100)
        {
            return BadRequest(new { error = "Difficulty must be between 1 and 100" });
        }

        if (request.RewardGold <= 0 || request.RewardXp <= 0)
        {
            return BadRequest(new { error = "RewardGold and RewardXp must be greater than 0" });
        }

        int nextId = DataStore.Quests.Any() ? DataStore.Quests.Max(q => q.Id) + 1 : 1;

        var newQuest = new Quest
        {
            Id = nextId,
            Title = request.Title,
            Difficulty = request.Difficulty,
            RewardGold = request.RewardGold,
            RewardXp = request.RewardXp,
            Status = QuestStatus.Open,
            AssignedHeroId = null
        };

        DataStore.Quests.Add(newQuest);
        return CreatedAtAction(nameof(GetQuestById), new { id = newQuest.Id }, newQuest);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateQuest(int id, [FromBody] UpdateQuestRequest request)
    {
        var quest = DataStore.Quests.FirstOrDefault(q => q.Id == id);
        if (quest == null)
            return NotFound(new { error = "Quest not found" });

        if (request.Difficulty < 1 || request.Difficulty > 100)
        {
            return BadRequest(new { error = "Difficulty must be between 1 and 100" });
        }

        if (request.RewardGold <= 0 || request.RewardXp <= 0)
        {
            return BadRequest(new { error = "RewardGold and RewardXp must be greater than 0" });
        }

        quest.Title = request.Title;
        quest.Difficulty = request.Difficulty;
        quest.RewardGold = request.RewardGold;
        quest.RewardXp = request.RewardXp;

        return Ok(quest);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteQuest(int id)
    {
        var quest = DataStore.Quests.FirstOrDefault(q => q.Id == id);
        if (quest == null)
            return NotFound(new { error = "Quest not found" });

        if (quest.Status == QuestStatus.InProgress)
        {
            return StatusCode(409, new { error = "Cannot delete a quest that is in progress" });
        }

        DataStore.Quests.Remove(quest);
        return NoContent();
    }

    [HttpPost("{questId}/assign/{heroId}")]
    public IActionResult AssignHero(int questId, int heroId)
    {
        var quest = DataStore.Quests.FirstOrDefault(q => q.Id == questId);
        if (quest == null)
            return NotFound(new { error = "Quest not found" });

        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == heroId);
        if (hero == null)
            return NotFound(new { error = "Hero not found" });

        if (quest.Status != QuestStatus.Open)
        {
            return StatusCode(409, new { error = "Quest is not open" });
        }

        if (hero.IsBusy)
        {
            return StatusCode(409, new { error = "Hero is already on a quest" });
        }

        if (hero.Level < quest.Difficulty)
        {
            return BadRequest(new { error = $"Hero level {hero.Level} is too low for difficulty {quest.Difficulty}" });
        }

        quest.Status = QuestStatus.InProgress;
        quest.AssignedHeroId = hero.Id;
        hero.IsBusy = true;

        return Ok(quest);
    }

    [HttpPost("{questId}/complete")]
    public IActionResult CompleteQuest(int questId)
    {
        var quest = DataStore.Quests.FirstOrDefault(q => q.Id == questId);
        if (quest == null)
            return NotFound(new { error = "Quest not found" });

        if (quest.Status != QuestStatus.InProgress)
        {
            return StatusCode(409, new { error = "Quest is not in progress" });
        }

        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == quest.AssignedHeroId);
        if (hero == null)
            return NotFound(new { error = "Assigned hero not found" });

        hero.Gold += quest.RewardGold;
        hero.Xp += quest.RewardXp;

        int initialLevel = hero.Level;
        while (hero.Xp >= hero.Level * 100)
        {
            hero.Xp -= hero.Level * 100;
            hero.Level++;
        }

        int levelsGained = hero.Level - initialLevel;
        bool leveledUp = levelsGained > 0;

        hero.IsBusy = false;
        quest.Status = QuestStatus.Completed;

        return Ok(new
        {
            quest,
            hero,
            leveledUp,
            levelsGained
        });
    }

    [HttpPost("{id}/abandon")]
    public IActionResult AbandonQuest(int id)
    {
        var quest = DataStore.Quests.FirstOrDefault(q => q.Id == id);
        if (quest == null)
            return NotFound(new { error = "Quest not found" });

        if (quest.Status != QuestStatus.InProgress)
        {
            return StatusCode(409, new { error = "Quest is not in progress" });
        }

        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == quest.AssignedHeroId);
        if (hero != null)
        {
            hero.IsBusy = false;
            hero.Gold = Math.Max(0, hero.Gold - (quest.RewardGold / 2));
        }

        quest.Status = QuestStatus.Open;
        quest.AssignedHeroId = null;

        return Ok(new { message = "Quest abandoned successfully", quest, hero });
    }
}