using StarGame.Application.DTOs;
using StarGame.Application.Interfaces;
using StarGame.Domain.Entities;

namespace StarGame.Application.Handlers;

public class GetLibraryGamesHandler(ILibraryGameRepository repository)
{
    public IReadOnlyList<LibraryGame> Handle()
    {
        return repository.GetAll();
    }
}
