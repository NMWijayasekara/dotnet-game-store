using GameStore.api.Data;
using GameStore.api.dtos;
using Microsoft.EntityFrameworkCore;

namespace GameStore.api.Endpoints;

public static class GenreEndpoints
{

    public static void MapeGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
        {
            var genres = await dbContext.Genres
                            .Select(genre => new GenreDetailsDto(
                                genre.Id,
                                genre.Name
                            ))
                            .AsNoTracking()
                            .ToListAsync();

            return Results.Ok(genres);
        });

        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var genre = await dbContext.Genres.FindAsync(id);

            return genre is null ? Results.NotFound() : Results.Ok(
                new GenreDetailsDto(
                    genre.Id,
                    genre.Name
                )
            );
        });
    }
}
