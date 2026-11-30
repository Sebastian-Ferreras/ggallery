using GGallery.Core.Entities;
using GGallery.Core.Enums;
using GGallery.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GGallery.Data.Seed;

public static class DbSeeder
{
    private const string DemoUserName = "demo";
    private const string DemoEmail = "demo@ggallery.local";
    private const string DemoPassword = "Demo1234";

    private sealed record SeedGame(
        string Title,
        Platform Platform,
        Genre Genre,
        GameStatus Status,
        decimal HoursPlayed,
        int? Rating,
        int AchievementsUnlocked,
        int AchievementsTotal);

    private static readonly SeedGame[] SeedGames =
    [
        new("Hollow Knight", Platform.PC, Genre.Action, GameStatus.Completed, 42.5m, 10, 63, 63),
        new("Celeste", Platform.NintendoSwitch, Genre.Adventure, GameStatus.Completed, 18.0m, 9, 32, 32),
        new("Hades", Platform.PC, Genre.Action, GameStatus.Playing, 27.5m, 9, 30, 49),
        new("Elden Ring", Platform.PlayStation, Genre.Rpg, GameStatus.Dropped, 35.0m, 7, 15, 42),
        new("Stardew Valley", Platform.Mobile, Genre.Simulation, GameStatus.Playing, 61.0m, 10, 20, 49),
        new("Forza Horizon 5", Platform.Xbox, Genre.Racing, GameStatus.Backlog, 0m, null, 0, 50),
        new("The Witcher 3", Platform.PC, Genre.Rpg, GameStatus.Completed, 120.5m, 10, 52, 78),
        new("Doom Eternal", Platform.Xbox, Genre.Shooter, GameStatus.Completed, 24.0m, 8, 40, 50),
        new("FIFA 23", Platform.PlayStation, Genre.Sports, GameStatus.Playing, 14.5m, 6, 8, 40),
        new("Civilization VI", Platform.PC, Genre.Strategy, GameStatus.Playing, 88.0m, 9, 80, 216),
        new("Resident Evil Village", Platform.PlayStation, Genre.Horror, GameStatus.Completed, 12.0m, 8, 30, 40),
        new("Portal 2", Platform.PC, Genre.Puzzle, GameStatus.Completed, 9.0m, 10, 51, 51),
        new("Mario Kart 8 Deluxe", Platform.NintendoSwitch, Genre.Racing, GameStatus.Playing, 33.5m, 8, 0, 0),
        new("Tetris", Platform.Other, Genre.Puzzle, GameStatus.Dropped, 6.0m, 5, 0, 0),
        new("Cyberpunk 2077", Platform.Xbox, Genre.Rpg, GameStatus.Backlog, 0m, null, 0, 44)
    ];

    // Inserta el usuario demo y su coleccion solo si no hay datos
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        TimeProvider timeProvider)
    {
        if (await context.Users.AnyAsync() || await context.Games.AnyAsync())
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var user = new User
        {
            UserName = DemoUserName,
            Email = DemoEmail,
            PasswordHash = passwordHasher.Hash(DemoPassword),
            CreatedAt = now
        };

        // Cada juego se crea un minuto antes que el anterior para que el orden por fecha sea estable
        for (var index = 0; index < SeedGames.Length; index++)
        {
            var seed = SeedGames[index];

            user.Games.Add(new Game
            {
                Title = seed.Title,
                Platform = seed.Platform,
                Genre = seed.Genre,
                Status = seed.Status,
                HoursPlayed = seed.HoursPlayed,
                Rating = seed.Rating,
                AchievementsUnlocked = seed.AchievementsUnlocked,
                AchievementsTotal = seed.AchievementsTotal,
                CreatedAt = now.AddMinutes(-index)
            });
        }

        context.Users.Add(user);
        await context.SaveChangesAsync();
    }
}
