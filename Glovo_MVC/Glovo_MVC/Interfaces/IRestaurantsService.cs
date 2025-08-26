using Glovo_MVC.Entities;

namespace Glovo_MVC.Interfaces;

public interface IRestaurantsService
{
    Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync();

    // Отримати ресторан по айді
    Task<Restaurant?> GetRestaurantByIdAsync(Guid id, bool includeDishes = false);

    // Оновити дані про ресторан
    Task<Restaurant> UpdateRestaurantAsync(Restaurant restaurant);
}