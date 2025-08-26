using Glovo_MVC.DataBase;
using Glovo_MVC.Entities;
using Glovo_MVC.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Glovo_MVC.Services;

public class RestaurantService(AppDBContext dbContext) : IRestaurantsService
{
    public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
    {
        return await dbContext.Restaurants.ToListAsync();
    }

    public async Task<Restaurant?> GetRestaurantByIdAsync(Guid id, bool includeDishes = false)
    {
        var restaurants = dbContext.Restaurants;

        if (includeDishes)
            return await dbContext.Restaurants
                .Include(r => r.Dishes)
                .FirstOrDefaultAsync(r => r.Id == id);

        return await dbContext.Restaurants
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Restaurant> UpdateRestaurantAsync(Restaurant restaurant)
    {
        dbContext.Restaurants.Update(restaurant);
        await dbContext.SaveChangesAsync();

        return restaurant;
    }
}