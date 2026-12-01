using StarGame.Application.DTOs;
using StarGame.Application.Handlers;

namespace StarGame.API.Endpoints;

public static class LibraryGameEndpoints
{
    public static void MapFavoriteEndpoints(this WebApplication app)
    {
        app.MapPost("/api/library/games", (AddLibraryGameRequest request, AddLibraryGameHandler handler) =>
        {
            
            var result = handler.Handle(request);

            if (!result)
            {
                return Results.Conflict("Este jogo já existe nos seus favoritos");
            }

            return Results.Ok(result);
        }).WithSummary("Add favoritos");


        app.MapGet("/api/library/games", (GetLibraryGamesHandler handler) =>
        {
            var favorites = handler.Handle();

            return Results.Ok(favorites);
        }).WithSummary("Listar favoritos");
        
        
        app.MapDelete("/api/library/games{gameId:int}", (int gameId, RemoveLibraryGameHandler handler) => handler.Handle(gameId)
            ? Results.NoContent()
            : Results.NotFound(new { message = "Favorito não encontrado." })).WithSummary("Excluir favorito");
    }
}