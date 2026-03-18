namespace NugetPokemonAPD.Models
{
    public class Pokemon
    {
        public string Name { get; set; } = string.Empty;
        public string Evolves { get; set; } = string.Empty;
        public string MainType { get; set; } = string.Empty;
        public int Pt { get; set; } = 0;
        public string Rarity { get; set; } = string.Empty;
        public string Imagen { get; set; } = string.Empty;
    }
}
