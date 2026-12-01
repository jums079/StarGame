using StarGame.Application.DTOs;
using StarGame.Application.Interfaces;

namespace StarGame.Application.Handlers;

public class RemoveLibraryGameHandler(ILibraryGameRepository repository)
{
    public bool Handle(int gameId)
    {
        return repository.Remove(gameId);
    }
}