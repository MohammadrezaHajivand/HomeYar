using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.CityName)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.HasMany(c => c.Customers)
            .WithOne(c => c.City)
            .HasForeignKey(c => c.CityId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.Experts)
            .WithOne(e => e.City)
            .HasForeignKey(e => e.CityId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(
            new City { Id = 1, CityName = "Tehran" },
            new City { Id = 2, CityName = "Isfahan" },
            new City { Id = 3, CityName = "Mashhad" },
            new City { Id = 4, CityName = "Shiraz" },
            new City { Id = 5, CityName = "Tabriz" },
            new City { Id = 6, CityName = "Karaj" },
            new City { Id = 7, CityName = "Ahvaz" },
            new City { Id = 8, CityName = "Qom" },
            new City { Id = 9, CityName = "Kerman" },
            new City { Id = 10, CityName = "Rasht" },
            new City { Id = 11, CityName = "Sari" },
            new City { Id = 12, CityName = "Gorgan" },
            new City { Id = 13, CityName = "Urmia" },
            new City { Id = 14, CityName = "Zanjan" },
            new City { Id = 15, CityName = "Qazvin" },
            new City { Id = 16, CityName = "Sanandaj" },
            new City { Id = 17, CityName = "Hamedan" },
            new City { Id = 18, CityName = "Yasuj" },
            new City { Id = 19, CityName = "Bushehr" },
            new City { Id = 20, CityName = "BandarAbbas" },
            new City { Id = 21, CityName = "Khorramabad" },
            new City { Id = 22, CityName = "Ilam" },
            new City { Id = 23, CityName = "Shahrekord" },
            new City { Id = 24, CityName = "Bojnurd" },
            new City { Id = 25, CityName = "Birjand" },
            new City { Id = 26, CityName = "Zahedan" },
            new City { Id = 27, CityName = "Kermanshah" },
            new City { Id = 28, CityName = "Ardabil" },
            new City { Id = 29, CityName = "Arak" },
            new City { Id = 30, CityName = "Semnan" },
            new City { Id = 31, CityName = "Yazd" }
            );

    }
}


