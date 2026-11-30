using GGallery.Core.Entities;
using GGallery.Core.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GGallery.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    private const string NoCaseCollation = "NOCASE";

    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");

        builder.HasKey(game => game.Id);

        builder.Property(game => game.Title)
            .IsRequired()
            .HasMaxLength(ValidationLimits.TitleMaxLength)
            .UseCollation(NoCaseCollation);

        builder.Property(game => game.Platform)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(game => game.Genre)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(game => game.Status)
            .IsRequired()
            .HasConversion<string>();

        // SQLite guarda decimal como texto y no ordena ni suma bien, por eso se guarda como REAL
        builder.Property(game => game.HoursPlayed)
            .HasConversion<double>();

        builder.Property(game => game.Notes)
            .HasMaxLength(ValidationLimits.NotesMaxLength);

        builder.HasOne(game => game.User)
            .WithMany(user => user.Games)
            .HasForeignKey(game => game.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(game => new { game.UserId, game.Title, game.Platform })
            .IsUnique();

        builder.HasIndex(game => new { game.UserId, game.Status });

        builder.HasIndex(game => new { game.UserId, game.CreatedAt });
    }
}
