using Adventure_Guild_API.Data;
using Adventure_Guild_API.Enums;
using Adventure_Guild_API.Models;
using Adventure_Guild_API.Requests.Hero;
using Microsoft.AspNetCore.Mvc;

namespace AdventureGuildApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HeroesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHeroes([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        IEnumerable<Hero> heroes = DataStore.Heroes;

        if (page.HasValue && pageSize.HasValue && page > 0 && pageSize > 0)
        {
            heroes = heroes.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
        }

        return Ok(heroes.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetHeroById(int id)
    {
        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == id);
        if (hero == null)
            return NotFound(new { error = "Hero not found" });

        return Ok(hero);
    }

    [HttpPost]
    public IActionResult CreateHero([FromBody] CreateHeroRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 2)
        {
            return BadRequest(new { error = "Name must be at least 2 characters long" });
        }

        if (!Enum.IsDefined(typeof(HeroClass), request.Class))
        {
            return BadRequest(new { error = "Class must be one of: Warrior, Mage, Archer, Healer" });
        }

        int nextId = DataStore.Heroes.Any() ? DataStore.Heroes.Max(h => h.Id) + 1 : 1;

        var newHero = new Hero
        {
            Id = nextId,
            Name = request.Name.Trim(),
            Class = request.Class,
            Level = 1,
            Xp = 0,
            Gold = 100,
            IsBusy = false
        };

        DataStore.Heroes.Add(newHero);
        return CreatedAtAction(nameof(GetHeroById), new { id = newHero.Id }, newHero);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateHero(int id, [FromBody] UpdateHeroRequest request)
    {
        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == id);
        if (hero == null)
            return NotFound(new { error = "Hero not found" });

        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 2)
        {
            return BadRequest(new { error = "Name must be at least 2 characters long" });
        }

        if (!Enum.IsDefined(typeof(HeroClass), request.Class))
        {
            return BadRequest(new { error = "Class must be one of: Warrior, Mage, Archer, Healer" });
        }

        hero.Name = request.Name.Trim();
        hero.Class = request.Class;

        return Ok(hero);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteHero(int id)
    {
        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == id);
        if (hero == null)
            return NotFound(new { error = "Hero not found" });

        if (hero.IsBusy)
        {
            return StatusCode(409, new { error = "Cannot delete a hero on an active quest" });
        }

        DataStore.Heroes.Remove(hero);
        return NoContent();
    }

    [HttpGet("{id}/quests")]
    public IActionResult GetHeroQuests(int id)
    {
        var hero = DataStore.Heroes.FirstOrDefault(h => h.Id == id);
        if (hero == null)
            return NotFound(new { error = "Hero not found" });

        var quests = DataStore.Quests.Where(q => q.AssignedHeroId == id).ToList();
        return Ok(quests);
    }
}