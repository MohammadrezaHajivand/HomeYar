using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class ExpertHomeServiceConfiguration : IEntityTypeConfiguration<ExpertHomeService>
{
    public void Configure(EntityTypeBuilder<ExpertHomeService> builder)
    {
        builder.HasOne(ehs => ehs.Expert)
        .WithMany(e => e.ExpertHomeServices)
        .HasForeignKey(ehs => ehs.ExpertId);
        

        builder.Property(e => e.ExpertId).IsRequired();
        builder.Property(e => e.HomeServiceId).IsRequired();
        builder.HasData(
            new ExpertHomeService { Id = 1, ExpertId = 1, HomeServiceId = 5 });
    }
}
