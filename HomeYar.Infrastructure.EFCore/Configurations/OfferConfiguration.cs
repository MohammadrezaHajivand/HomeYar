using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.Property(o => o.Description).IsRequired().HasMaxLength(500);
        builder.Property(o => o.ExpertId).IsRequired();
        builder.Property(o => o.ServiceRequestId).IsRequired();
    }
}
