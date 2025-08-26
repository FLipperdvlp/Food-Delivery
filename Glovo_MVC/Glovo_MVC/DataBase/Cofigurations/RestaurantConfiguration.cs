using Glovo_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Glovo_MVC.DataBase.Cofigurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name).IsRequired().HasMaxLength(150);
        builder.Property(r => r.Address).IsRequired().HasMaxLength(250);
        builder.Property(r => r.OpenAt).IsRequired();
        builder.Property(r => r.CloseAt).IsRequired();

        builder.OwnsOne(r => r.Coordinates, oc =>
        {
            oc.Property(c => c.Latitude).HasColumnName("Latitude");
            oc.Property(c => c.Longitude).HasColumnName("Longitude");
        });

        builder.HasMany(r => r.Dishes)
            .WithOne(d => d.Restaurant)
            .HasForeignKey(d => d.RestaurantId);

        builder.HasMany(r => r.Orders)
            .WithOne(o => o.Restaurant)
            .HasForeignKey(o => o.RestaurantId);
        builder.HasData(
            new Restaurant
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "McDonald's",
                Address = "Київ, Хрещатик 12",
                OpenAt = new TimeSpan(8, 0, 0),
                CloseAt = new TimeSpan(23, 0, 0),
                ImageUrl = ""
            },
            new Restaurant
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Піцца Челентано",
                Address = "Львів, просп. Свободи 15",
                OpenAt = new TimeSpan(10, 0, 0),
                CloseAt = new TimeSpan(22, 0, 0),
                ImageUrl = ""
            },
            new Restaurant
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "СушіЯ",
                Address = "Харків, вул. Сумська 45",
                OpenAt = new TimeSpan(11, 0, 0),
                CloseAt = new TimeSpan(23, 30, 0),
                ImageUrl = ""
            }
        );
    }
}
