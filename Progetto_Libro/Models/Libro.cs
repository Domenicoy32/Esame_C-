using Progetto_Libro.Models;


namespace Progetto_Libro.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string? Titolo { get; set; }
        public decimal Prezzo { get; set; } 

        public int AutoreId { get; set; }

        public Autore? Autore { get; set; }
    }
}