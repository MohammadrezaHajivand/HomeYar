using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class IdentityRoleConfig : IEntityTypeConfiguration<IdentityRole<int>>
{
    public void Configure(EntityTypeBuilder<IdentityRole<int>> builder)
    {
        builder.HasData(
        new IdentityRole<int>
        {
            Id = 1,
            Name = "Admin",
            NormalizedName = "ADMIN",
            ConcurrencyStamp = "1",
        },
        new IdentityRole<int>
        {
            Id = 2,
            Name = "Expert",
            NormalizedName = "EXPERT",
            ConcurrencyStamp = "2",
        },
        new IdentityRole<int>
        {
            Id = 3,
            Name = "Customer",
            NormalizedName = "CUSTOMER",
            ConcurrencyStamp = "3",
        }
        );
    }
}
