
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Progetto_Libro.Models;         
using Progetto_Libro;
using Progetto_Libro.Repositories;
namespace Progetto_Libro.Endpoints 
{
    public static class AutoreEndpoints
    {
       
        public static RouteGroupBuilder MapAutoreCrud(this WebApplication app)
        {
            
            var group = app.MapGroup("/api/autori")
                           .WithTags("Autori");



            group.MapGet("/", async (IGenericRepository<Autore> repo) =>
            {
                var autori = await repo.GetAllAsync();
                return Results.Ok(autori);
            })
            .WithOpenApi();

            
            group.MapPost("/", async (Autore nuovoAutore,IGenericRepository<Autore> repo) =>
            {
                await repo.AddAsync(nuovoAutore);
                return Results.Created($"/api/autori/{nuovoAutore.Id}", nuovoAutore);
            })
            .WithOpenApi();

          
            return group; 
        }
    }
}
