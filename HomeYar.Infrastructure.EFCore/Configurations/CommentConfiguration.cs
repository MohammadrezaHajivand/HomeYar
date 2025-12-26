using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.Property(c => c.Text).IsRequired().HasMaxLength(1000);
        builder.Property(c => c.CustomerId).IsRequired();
        builder.Property(c => c.ExpertId).IsRequired();
        builder.Property(c => c.HomeServiceId).IsRequired();
        builder.Property(c => c.Rate).IsRequired();
    }
}
