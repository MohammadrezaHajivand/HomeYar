using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class CustomerConfig : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.UserId);

        builder.HasOne(c => c.User)
            .WithOne(a => a.Customer)
            .HasForeignKey<Customer>(c => c.UserId);
        builder.HasMany(c => c.ServiceRequests)
            .WithOne(s => s.Customer)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(c => c.comments)
            .WithOne(c => c.Customer)
            .HasForeignKey(c => c.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Customer
        {
            Id = 1,
            UserId = 2,
            CityId = 1,
            Wallet = 100000000,
            Address = "بلوار ابوذر ،پل پنجم،علامه جنوبی",
        });
    }
}
