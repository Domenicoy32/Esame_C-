using Progetto_Libro.Models;

namespace Progetto_Libro.Models
{
    public class Autore
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Cognome { get; set; }



        public ICollection<Libro> Libri { get; set; } = new List<Libro>();
    }   
    }