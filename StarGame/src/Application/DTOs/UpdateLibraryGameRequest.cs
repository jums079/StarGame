using StarGame.Domain.Enum;

namespace StarGame.Application.DTOs;

public class UpdateLibraryGameRequest
{
    public GameStatusEnum? Status { get; set; }
    public decimal? Rating { get; set; }
    public bool? IsPlatinum { get; set; }
    public string? Comment { get; set; }
}