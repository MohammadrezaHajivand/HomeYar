using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Title).IsRequired().HasMaxLength(500);
        builder.Property(c => c.ImagePath).IsRequired();
        builder.HasMany(c => c.HomeServices)
            .WithOne(h => h.Category)
            .HasForeignKey(h => h.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(
            new Category
            {
                Id = 1,
                Title = "خدمات نظافتی",
                ImagePath = "/File/نظافت.jpg"
            },
            new Category
            {
                Id = 2,
                Title = "خدمات فنی و تاسیسات",
                ImagePath = "/File/فنی.jpg"
            },
            new Category
            {
                Id = 3,
                Title = "خدمات ساختمانی",
                ImagePath = "/File/ساختمان.png"
            },
            new Category
            {
                Id = 4,
                Title = "خدمات برق",
                ImagePath = "/File/برق.jpg"
            },
            new Category
            {
                Id = 5,
                Title = "تعمیر لوازم خانگی",
                ImagePath = "/File/لوازم خانگی.jpg"
            },
            new Category
            {
                Id = 6,
                Title = "اسباب‌کشی و حمل‌ونقل",
                ImagePath = "/File/اسبابکشی.jpg"
            }
            );
                }
            }


