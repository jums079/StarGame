using StarGame.Application.DTOs;
using StarGame.Application.Interfaces;

namespace StarGame.Application.Handlers;

public class UpdateLibraryGameHandler(ILibraryGameRepository repository)
{


    public bool Handle(int gameId, UpdateLibraryGameRequest request)
    {
        
        var game = repository.GetAll().FirstOrDefault(game => game.GameId == gameId);
        
        if (game is null)
        {
            return false;
        }

        if (request.Comment is not null)
        {
            game.Comment = request.Comment.Trim();
        }

        if (request.Status is not null)
        {
            game.Status = request.Status.Value;
        }

        if (request.Rating is not null)
        {
            game.Rating = request.Rating;
        }

        if (request.IsPlatinum is not null)
        {
            game.IsPlatinum = request.IsPlatinum.Value;
        }
        
        return true;
        
    }
}