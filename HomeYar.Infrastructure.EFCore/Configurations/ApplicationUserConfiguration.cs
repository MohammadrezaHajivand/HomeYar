using HomeYar.Domain.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(a => a.UserName).IsRequired().HasMaxLength(50);
        builder.Property(a => a.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(a => a.LastName).IsRequired().HasMaxLength(50);
        var hasher = new PasswordHasher<ApplicationUser>();

        builder.HasData(
        new ApplicationUser
        {
            Id = 1,
            FirstName = "mohammadreza",
            LastName = "hajivand",
            IsActive = true,
            UserName = "mmdhd",
            NormalizedUserName = "MMDHD",
            Email = "gwynbleidd2019@gmail.com",
            NormalizedEmail = "GWYNBLEIDD2019@GMAIL.COM",
            EmailConfirmed = false,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = hasher.HashPassword(null, "123456"),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            CreatedAt = new DateTime(2025, 11, 25),
        },
        new ApplicationUser
        {
            Id = 2,
            FirstName = "mohammadreza2",
            LastName = "hajivand2",
            IsActive = true,
            UserName = "mmdhd2",
            NormalizedUserName = "MMDHD2",
            Email = "gwynbleidd20192@gmail.com",
            NormalizedEmail = "GWYNBLEIDD20192@GMAIL.COM",
            EmailConfirmed = false,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = hasher.HashPassword(null, "123456"),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            CreatedAt = new DateTime(2025, 11, 25),
        }
    );

    }
}
