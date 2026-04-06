using System;
using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;

public static class GameEndPoints
{
    const string GetGameEndpointName = "GetName";

    private static List<GameDtos> games = [
        new (
            1,
            "Street Fighter",
            "Figting",
            19.99M,
            new DateOnly(1987, 12, 1)
        ),
        new (
            2,
            "Mortal Kombat",
            "Figting",
            29.99M,
            new DateOnly(1992, 10, 8)
        ),
        new (
            3,
            "Tekken",
            "Figting",
            39.99M,
            new DateOnly(1994, 12, 9)
        )
    ];

    public static void MapGameEndpoints(this WebApplication app)
    {

        app.MapGet("/games", () => games);

        app.MapGet("/games/{id}", (int id) =>
        {
            var game = games.Find(game => game.Id == id);

            return game is null ? Results.NotFound() : Results.Ok(game);
        })
            .WithName(GetGameEndpointName);

        app.MapPost("/games", (CreateGameDto newGame) =>
        {
            GameDtos game = new(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );

            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
        });

        app.MapPut("/games/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDtos(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        app.MapDelete("/games/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);

            return Results.NoContent();
        });
    }
}
