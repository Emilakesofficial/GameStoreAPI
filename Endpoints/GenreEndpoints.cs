
using GameStore.API.Data;
using GameStore.API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Endpoints;

public static class GenreEndpoints
{
    public static void MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        // GET /genres
        group.MapGet("/", async (GameStoreDbContext dbContext) => 
        await dbContext.Genres
        .Select(genre => new GenreDto(
            genre.Id,
            genre.Name
        )).AsNoTracking().ToListAsync());
    }
}