using StarGame.Domain.Enum;

namespace StarGame.Domain.Entities;

public class LibraryGame
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set;} = string.Empty;
    public GameStatusEnum Status { get; set; }
    public decimal? Rating { get; set; }
    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
    public bool IsPlatinum { get; set; }
    public bool IsFavorite { get; set; }
    public string Comment { get; set; } = string.Empty;
}