namespace MovieApi.Models
{
    public class Director
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Nationality { get; set; }

        public List<Movie> Movies { get; set; } = new();
    }
}
