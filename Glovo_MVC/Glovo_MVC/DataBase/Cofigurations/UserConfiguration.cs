using Glovo_MVC.Entities;
using Glovo_MVC.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Glovo_MVC.DataBase.Cofigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(u => u.Phone).IsUnique();

        builder.HasQueryFilter(u => !u.IsDeleted);

builder.HasData(
    new User
    {
        Id = Guid.Parse("a3f1d2c7-8b6e-4c32-b2f0-9e7c1d6b1a01"), Phone = "+380631111111",
        PasswordHash = "hash1", Name = "Іван Петренко", Role = UserRole.Client,
        ImageURL = "/images/users/ivan.png"
    },
    new User
    {
        Id = Guid.Parse("b4a2e9d1-5f2a-43d8-9c17-2d94f0bb0a22"), Phone = "+380632222222",
        PasswordHash = "hash2", Name = "Олена Коваль", Role = UserRole.Client,
        ImageURL = "/images/users/olena.png"
    },
    new User
    {
        Id = Guid.Parse("c8e4f7a6-2d35-4a19-8b02-7f8a5a9a3c33"), Phone = "+380633333333",
        PasswordHash = "hash3", Name = "Сергій Бондар", Role = UserRole.Courier, 
        ImageURL= "/images/users/sergiy.png"
    },
    new User
    {
        Id = Guid.Parse("d9b7c2e1-47f8-41f0-932c-1e72d8b2d444"), Phone = "+380634444444",
        PasswordHash = "hash4", Name = "Марія Шевченко", Role = UserRole.Courier,
        ImageURL = "/images/users/maria.png"
    },
    new User
    {
        Id = Guid.Parse("e1c3f8b9-72a6-4a88-b90f-0f11c2d3e555"), Phone = "+380635555555",
        PasswordHash = "hash5", Name = "Андрій Кравчук", Role = UserRole.Client,
        ImageURL = "/images/users/andriy.png"
    },
    new User
    {
        Id = Guid.Parse("f2d4a7c1-8e9b-4b21-8a1c-9f0b6c4a2666"), Phone = "+380636666666",
        PasswordHash = "hash6", Name = "Катерина Сидоренко", Role = UserRole.Admin,
        ImageURL = "/images/users/kate.png"
    },
    new User
    {
        Id = Guid.Parse("a6e8b1f2-19c3-4e52-9d47-6c8f1a2b3777"), Phone = "+380637777777",
        PasswordHash = "hash7", Name = "Дмитро Гончар", Role = UserRole.Courier,
        ImageURL = "/images/users/dmytro.png"
    },
    new User
    {
        Id = Guid.Parse("b7f9c2d3-25a4-4b63-a8c9-1d0e7f3c4888"), Phone = "+380638888888",
        PasswordHash = "hash8", Name = "Оксана Романюк", Role = UserRole.Client,
        ImageURL = "/images/users/oksana.png"
    },
    new User
    {
        Id = Guid.Parse("c8a1d3e4-36b5-4c74-b9d0-2e1f8a4d5999"), Phone = "+380639999999",
        PasswordHash = "hash9", Name = "Михайло Степаненко", Role = UserRole.Admin,
        ImageURL = "/images/users/mykhailo.png"
    },
    new User
    {
        Id = Guid.Parse("d9b2e4f5-47c6-4d85-ba01-3f2a9b5e6aaa"), Phone = "+380631010101",
        PasswordHash = "hash10", Name = "Юлія Литвин", Role = UserRole.Client,
        ImageURL = "/images/users/yulia.png"
    });
    }
}