using Adventure_Guild_API.Enums;

namespace Adventure_Guild_API.Models
{
    public class Hero
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public HeroClass Class { get; set; }
        public int Level { get; set; }
        public int Xp { get; set; }
        public int Gold { get; set; }
        public bool IsBusy { get; set; }
    }
}
