using HomeYar.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeYar.Infrastructure.EFCore.Configurations;

public class HomeServicesConfiguration : IEntityTypeConfiguration<HomeServices>
{
    public void Configure(EntityTypeBuilder<HomeServices> builder)
    {
        builder.Property(h => h.Title).IsRequired().HasMaxLength(500);
        builder.Property(h => h.Description).IsRequired().HasMaxLength(500);
        builder.Property(h => h.BasePrice).IsRequired();
        builder.Property(h => h.CategoryId).IsRequired();
        builder.HasMany(h => h.ServiceRequests).WithOne(s => s.Service).HasForeignKey(s => s.ServiceId).OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(h => h.ExpertServices).WithOne(e => e.HomeService).HasForeignKey(e => e.HomeServiceId).OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(h => h.comments).WithOne(e => e.HomeService).HasForeignKey(e => e.HomeServiceId).OnDelete(DeleteBehavior.NoAction);
        builder.HasData(
new HomeServices
{
    Id = 1,
    Title = "نظافت منزل",
    Description = "نظافت کامل واحد مسکونی شامل اتاق‌ها، آشپزخانه و سرویس بهداشتی",
    BasePrice = 3000000,
    IsActive = true,
    CategoryId = 1
},
new HomeServices
{
    Id = 2,
    Title = "نظافت محل کار",
    Description = "نظافت حرفه‌ای دفاتر اداری و محیط‌های کاری",
    BasePrice = 4500000,
    IsActive = true,
    CategoryId = 1
},

new HomeServices
{
    Id = 3,
    Title = "لوله‌کشی ساختمان",
    Description = "تعمیر و نصب لوله‌های آب و فاضلاب",
    BasePrice = 5000000,
    IsActive = true,
    CategoryId = 2
},
new HomeServices
{
    Id = 4,
    Title = "نصب و تعمیر گاز",
    Description = "نصب، تعمیر و بررسی ایمنی سیستم گاز ساختمان",
    BasePrice = 6000000,
    IsActive = true,
    CategoryId = 2
},

new HomeServices
{
    Id = 5,
    Title = "نقاشی ساختمان",
    Description = "نقاشی داخلی و خارجی ساختمان با رنگ‌های استاندارد",
    BasePrice = 8000000,
    IsActive = true,
    CategoryId = 3
},

new HomeServices
{
    Id = 6,
    Title = "تعمیرات برق",
    Description = "سیم‌کشی و تعمیرات تخصصی برق ساختمان",
    BasePrice = 5500000,
    IsActive = true,
    CategoryId = 4
},

new HomeServices
{
    Id = 7,
    Title = "تعمیر ماشین لباسشویی",
    Description = "عیب‌یابی و تعمیر انواع ماشین لباسشویی",
    BasePrice = 7000000,
    IsActive = true,
    CategoryId = 5
},

new HomeServices
{
    Id = 8,
    Title = "اسباب‌کشی منزل",
    Description = "حمل و جابجایی اثاثیه منزل با نیروهای حرفه‌ای",
    BasePrice = 9000000,
    IsActive = true,
    CategoryId = 6
}
);
    }
}
