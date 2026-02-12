namespace API_BaseDeDatos.Models
{
    public class Pokemon
    {
        public string Name { get; set; }
        public string Url { get; set; }
        
        public int Id 
        {
            get
            {
                if (string.IsNullOrEmpty(Url)) return 0;
                var segments = Url.TrimEnd('/').Split('/');
                return int.Parse(segments[segments.Length - 1]);
            }
        }

        public string ImageUrl => $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{Id}.png";
    }

    public class PokemonListResponse
    {
        public int Count { get; set; }
        public List<Pokemon> Results { get; set; } = new List<Pokemon>();
    }
}
