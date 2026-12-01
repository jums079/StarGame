using StarGame.Application.DTOs;
using StarGame.Application.Interfaces;
using StarGame.Domain.Entities;

namespace StarGame.Application.Handlers;

public class AddLibraryGameHandler(ILibraryGameRepository repository)
{
  
    public bool Handle(AddLibraryGameRequest request)
    {
        var favorites = repository.GetAll();
        bool exists = favorites.Any(favorite => favorite.GameId == request.GameId);

        if (!exists)
        {
            
            var libraryGame = new LibraryGame
            {
                GameId = request.GameId,
                Title = request.GameName,
                ImageUrl = request.GameImage,
            };
            
            repository.Add(libraryGame);
        }

        return !exists;
    }
}