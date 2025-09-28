using Microsoft.EntityFrameworkCore;
using Progetto_Libro.DataContext;
using Progetto_Libro.Models;
using Progetto_Libro.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibreriaDbContext>();

    if (!context.Autori.Any())
    {
        var autore1 = new Autore { Nome = "Jane", Cognome = "Austen" };
        var autore2 = new Autore { Nome = "J.R.R.", Cognome = "Tolkien" };

        context.Autori.Add(autore1);
        context.Autori.Add(autore2);
        context.SaveChanges();

        context.Libri.Add(new Libro
        {
            Titolo = "Orgoglio e Pregiudizio",
            Prezzo = 10.99m,
            Autore = autore1
        });

        context.Libri.Add(new Libro
        {
            Titolo = "Lo Hobbit",
            Prezzo = 15.50m,
            Autore = autore2
        });
        context.SaveChanges();
    }
}

var autoriApi = app.MapGroup("/api/autori")
    .WithTags("Autori");

autoriApi.MapGet("/", async (GenericRepository<Autore> repo) =>
{
    var autori = await repo.GetAllAsync();
    return Results.Ok(autori);
})
.WithOpenApi();

autoriApi.MapGet("/{id:int}", async (int id, GenericRepository<Autore> repo) =>
{
    var autore = await repo.GetByIdAsync(id);
    return autore != null ? Results.Ok(autore) : Results.NotFound();
})
.WithOpenApi();

autoriApi.MapPost("/", async (Autore nuovoAutore, GenericRepository<Autore> repo) =>
{
    await repo.AddAsync(nuovoAutore);
    return Results.Created($"/api/autori/{nuovoAutore.Id}", nuovoAutore);
})
.WithOpenApi();