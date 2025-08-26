using Glovo_MVC.Entities;

namespace Glovo_MVC.Models.Restaurants;

public class RestaurantsListViewModel
{
    public IEnumerable<RestaurantModel>? Restaurants { get; set; }

    public RestaurantsListViewModel(IEnumerable<Restaurant> restaurants)
    {
        Restaurants = restaurants.Select(r => new RestaurantModel(r));
    }
    
    public class RestaurantModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public  string Address { get; set; }
        public  TimeSpan OpenAt { get; set; } 
        public  TimeSpan CloseAt { get; set; } 
        public  string ImageUrl { get; set; }

        public RestaurantModel(Restaurant restaurant)
        {
            Id = restaurant.Id;
            Name = restaurant.Name;
            Address = restaurant.Address;
            OpenAt = restaurant.OpenAt;
            CloseAt = restaurant.CloseAt;
            ImageUrl = restaurant.ImageUrl;
        }
    }
}