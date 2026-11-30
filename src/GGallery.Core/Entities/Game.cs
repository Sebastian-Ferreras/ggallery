using GGallery.Core.Enums;

namespace GGallery.Core.Entities;

public class Game
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public string Title { get; set; } = string.Empty;

    public Platform Platform { get; set; }

    public Genre Genre { get; set; }

    public GameStatus Status { get; set; } = GameStatus.Backlog;

    public decimal HoursPlayed { get; set; }

    public int? Rating { get; set; }

    public int AchievementsUnlocked { get; set; }

    public int AchievementsTotal { get; set; }

    public string? CoverPath { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
