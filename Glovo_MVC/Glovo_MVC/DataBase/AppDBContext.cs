using Glovo_MVC.DataBase.Cofigurations;
using Glovo_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant = Glovo_MVC.Entities.Restaurant;

namespace Glovo_MVC.DataBase;

public class AppDBContext : DbContext
{
    public required DbSet<User> Users { get; set; }
    public required DbSet<Dish> Dishes { get; set; }
    public required DbSet<Order> Orders { get; set; }
    public required DbSet<Restaurant> Restaurants { get; set; }
    public required DbSet<DishInOrder> DishesInOrders { get; set; }
    
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data source = Glovo.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new DishConfiguration());
        modelBuilder.ApplyConfiguration(new DishInOrderConfiguration());
        modelBuilder.ApplyConfiguration(new RestaurantConfiguration());
    }
}