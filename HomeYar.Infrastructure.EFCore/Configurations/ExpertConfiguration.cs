using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class ExpertConfiguration : IEntityTypeConfiguration<Expert>
{
    public void Configure(EntityTypeBuilder<Expert> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.User)
            .WithOne(a => a.Expert)
            .HasForeignKey<Expert>(c => c.UserId);

        builder.HasMany(e => e.ExpertHomeServices)
            .WithOne(e => e.Expert)
            .HasForeignKey(e => e.ExpertId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(e => e.Comments)
            .WithOne(c => c.Expert)
            .HasForeignKey(c => c.ExpertId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(e => e.Offers)
            .WithOne(o => o.Expert)
            .HasForeignKey(o => o.ExpertId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Expert
        {
            Id = 1,
            UserId = 1,
            CityId = 1,
            Wallet = 20000000,

        });
    }
}
