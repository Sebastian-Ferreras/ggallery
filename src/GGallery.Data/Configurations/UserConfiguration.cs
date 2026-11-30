using GGallery.Core.Entities;
using GGallery.Core.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GGallery.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string NoCaseCollation = "NOCASE";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.UserName)
            .IsRequired()
            .HasMaxLength(ValidationLimits.UserNameMaxLength)
            .UseCollation(NoCaseCollation);

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(ValidationLimits.EmailMaxLength)
            .UseCollation(NoCaseCollation);

        builder.Property(user => user.PasswordHash)
            .IsRequired();

        builder.HasIndex(user => user.UserName)
            .IsUnique();

        builder.HasIndex(user => user.Email)
            .IsUnique();
    }
}
