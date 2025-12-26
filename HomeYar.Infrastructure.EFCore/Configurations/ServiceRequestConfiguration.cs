using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.Property(s => s.Description).IsRequired().HasMaxLength(500);
        builder.Property(s => s.BasePrice).IsRequired();
        builder.Property(s => s.Status).IsRequired();
        builder.Property(s => s.ServiceId).IsRequired();
        builder.Property(s => s.CustomerId).IsRequired();
        builder.HasMany(s => s.Offers).WithOne(o => o.ServiceRequest).HasForeignKey(o => o.ServiceRequestId).OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(s => s.ImagesPath).WithOne(i => i.ServiceRequest).HasForeignKey(i => i.ServiceRequestId).OnDelete(DeleteBehavior.NoAction);
    }
}
