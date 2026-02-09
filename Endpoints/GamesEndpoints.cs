using GameStore.API.Data;
using GameStore.API.Dtos;
using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        // GET /games
        group.MapGet("/", async (GameStoreDbContext dbContext) 
        => await dbContext.Games
        .Include(game => game.Genre)
        .Select(game => new GameSummaryDTO(
            game.Id,
            game.Name,
            game.Genre!.Name,
            game.Price,
            game.ReleaseDate
        )).AsNoTracking().ToListAsync());

        // GET /games/{id}
        group.MapGet("/{id}", async (int id, GameStoreDbContext dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id);
            return game is null ? Results.NotFound() : Results.Ok(
                new GameDetailsDTO(
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.ReleaseDate
                )
            );
        })
        .WithName(GetGameEndpointName);

        // POST /games
        group.MapPost("/", async (CreateGameDTO newGame, GameStoreDbContext dbContext) =>
        {
            Game game = new ()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync(); 

            GameDetailsDTO gameDto = new (
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );
            return Results.CreatedAtRoute(GetGameEndpointName, new { id = gameDto.Id }, gameDto);
        });

        // PUT /games/{id}
        group.MapPut("/{id}", async (int id, UpdateGameDTO updatedGame, GameStoreDbContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);
             if (existingGame is null)             {
                return Results.NotFound();
             }
            existingGame.Name = updatedGame.Name;
            existingGame.GenreId = updatedGame.GenreId;
            existingGame.Price = updatedGame.Price;
            existingGame.ReleaseDate = updatedGame.ReleaseDate;

            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        }); 


        // DELETE /games/{id}
        group.MapDelete("/{id}", async(int id, GameStoreDbContext dbContext) =>
        {
           await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();
           return Results.NoContent();
        });

    }

}
