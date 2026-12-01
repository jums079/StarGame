using StarGame.Application.Interfaces;
using StarGame.Domain.Entities;

namespace StarGame.Infrastructure.Repositories;

public class InMemoryLibraryGameRepository : ILibraryGameRepository
{
    private readonly List<LibraryGame> _favorites = new();
    
    
    public void Add(LibraryGame favorite)
    {
        _favorites.Add(favorite);
    }

    public IReadOnlyList<LibraryGame> GetAll()
    {
        return _favorites.AsReadOnly();
    }

    public bool Remove(int gameId)
    {
        return _favorites.RemoveAll(favorite => favorite.GameId == gameId) > 0;
    }
}