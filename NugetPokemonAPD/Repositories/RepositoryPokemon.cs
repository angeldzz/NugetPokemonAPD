using NugetPokemonAPD.Models;
using System.Xml.Linq;

namespace NugetPokemonAPD.Repositories
{
    public class RepositoryPokemon
    {
        private XDocument document;
        public RepositoryPokemon()
        {
            //Para leer un recurso incrustado, necesitamos el NAMESAPACE
            //del proyecto y si estuviera en una carpeta el nombre del la carpeta
            // y el filename
            string resourceName = "NugetPokemonAPD.pokemon.xml";
            //LOS DATOS SE RECUPERAN MEDIANTE UN STREAM
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            //El fichero xml se almacena en document mediante load
            this.document = XDocument.Load(stream);
        }
        public async Task<List<Pokemon>> GetPokemonsAsync()
        {
            var consulta = from datos in this.document.Descendants("card")
                           select datos;
            List<Pokemon> pokemons = new List<Pokemon>();
            foreach (var tag in consulta)
            {
                var prop = tag.Element("prop");
                var rarity = tag.Elements("set")
                    .Select(x => x.Attribute("rarity")?.Value)
                    .FirstOrDefault(x => !string.IsNullOrEmpty(x));
                var imagen = tag.Elements("set")
                    .Select(x => x.Attribute("picURL")?.Value)
                    .FirstOrDefault(x => !string.IsNullOrEmpty(x));

                pokemons.Add(new Pokemon
                {
                    Name = tag.Element("name")?.Value ?? string.Empty,
                    Evolves = prop?.Element("Evolves_From")?.Value ?? string.Empty,
                    MainType = prop?.Element("maintype")?.Value ?? string.Empty,
                    Pt = int.TryParse(prop?.Element("pt")?.Value, out int pt) ? pt : 0,
                    Rarity = rarity ?? string.Empty,
                    Imagen = imagen ?? string.Empty
                });
            }
            return pokemons;
        }
        public async Task<Pokemon> FindPokemonAsync(string name)
        {
            var consulta = from datos in this.document.Descendants("card")
                           where (string)datos.Element("name") == name
                           select datos;
            var tag = consulta.FirstOrDefault();
            if (tag != null)
            {
                var prop = tag.Element("prop");
                var rarity = tag.Elements("set")
                    .Select(x => x.Attribute("rarity")?.Value)
                    .FirstOrDefault(x => !string.IsNullOrEmpty(x));
                var imagen = tag.Elements("set")
                    .Select(x => x.Attribute("picURL")?.Value)
                    .FirstOrDefault(x => !string.IsNullOrEmpty(x));
                return new Pokemon
                {
                    Name = tag.Element("name")?.Value ?? string.Empty,
                    Evolves = prop?.Element("Evolves_From")?.Value ?? string.Empty,
                    MainType = prop?.Element("maintype")?.Value ?? string.Empty,
                    Pt = int.TryParse(prop?.Element("pt")?.Value, out int pt) ? pt : 0,
                    Rarity = rarity ?? string.Empty,
                    Imagen = imagen ?? string.Empty
                };
            }
            return null;
        }
    }
}
