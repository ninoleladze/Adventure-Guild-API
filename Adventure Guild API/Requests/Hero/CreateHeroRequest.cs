using Adventure_Guild_API.Enums;

namespace Adventure_Guild_API.Requests.Hero
{
    public class CreateHeroRequest
    {
        public string Name { get; set; } = string.Empty;
        public HeroClass Class { get; set; }
    }
}
