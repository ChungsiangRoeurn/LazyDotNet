using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDtos> games = [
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

app.MapGet("/games", () => games);

app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id));

app.MapPost("/games", (CreateGameDto newGame) =>
{
    GameDtos game = new (
        games.Count + 1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );
});

app.Run();
