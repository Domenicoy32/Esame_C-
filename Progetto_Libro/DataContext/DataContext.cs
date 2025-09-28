using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Progetto_Libro.Models;

namespace Progetto_Libro.DataContext
{
    // Questo DataContext è vuoto e probabilmente non serve se usi LibreriaDbContext.
    // L'ho lasciato come nell'originale, ma suggerisco di rimuoverlo se non ha uno scopo specifico.
    public class DataContext
    {
    }
}

public class LibreriaDbContext : DbContext
{
    public LibreriaDbContext(DbContextOptions<LibreriaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Libro> Libri { get; set; }
    public DbSet<Autore> Autori { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
  
        modelBuilder.Entity<Libro>()
            .HasOne(l => l.Autore)
            .WithMany(a => a.Libri)
            .HasForeignKey(l => l.AutoreId);


       
        var autoreAusten = new Autore { Id = 1, Nome = "Jane", Cognome = "Austen" };
        var autoreTolkien = new Autore { Id = 2, Nome = "J.R.R.", Cognome = "Tolkien" };
        var autoreKing = new Autore { Id = 3, Nome = "Stephen", Cognome = "King" };
        var autoreMarquez = new Autore { Id = 4, Nome = "Gabriel", Cognome = "García Márquez" };

      
        modelBuilder.Entity<Autore>().HasData(autoreAusten, autoreTolkien, autoreKing, autoreMarquez);
        
     
        modelBuilder.Entity<Libro>().HasData(
           
            new Libro { Id = 101, Titolo = "Orgoglio e Pregiudizio",  AutoreId = autoreAusten.Id },
            
            new Libro { Id = 102, Titolo = "Il Signore degli Anelli", AutoreId = autoreTolkien.Id },
           
            new Libro { Id = 103, Titolo = "IT", AutoreId = autoreKing.Id },
           
            new Libro { Id = 104, Titolo = "Cent'anni di solitudine", AutoreId = autoreMarquez.Id }
        );
    }
}