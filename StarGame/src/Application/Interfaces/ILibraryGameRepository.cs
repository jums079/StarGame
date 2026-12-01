using StarGame.Application.DTOs;
using StarGame.Domain.Entities;

namespace StarGame.Application.Interfaces;

public interface ILibraryGameRepository
{
    void Add(LibraryGame favorite);
    IReadOnlyList<LibraryGame> GetAll();
    bool Remove(int gameId);
}