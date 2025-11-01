namespace BlazorPokeApi.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Height { get; set; }
        public int Weight { get; set; }
        public Sprites Sprites { get; set; } = new Sprites();
    }

    public class Sprites
    {
        public string Front_Default { get; set; } = string.Empty;
    }
}