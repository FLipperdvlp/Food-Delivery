using Glovo_MVC.Entities;

namespace Glovo_MVC.Models.Restaurants;

public class RestaurantViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public TimeSpan OpensAt { get; set; }
    public TimeSpan ClosesAt { get; set; }
    public string? ImageUrl { get; set; }
    public IEnumerable<DishModel> Dishes { get; set; } = null!;

    public string? NewName { get; set; }
    public string? NewAddress { get; set; }
    public TimeSpan? NewOpensAt { get; set; }
    public TimeSpan? NewClosesAt { get; set; }

    public RestaurantViewModel()
    {
        
    }

    public RestaurantViewModel(Restaurant restaurant)
    {
        Id = restaurant.Id;
        Name = restaurant.Name;
        Address = restaurant.Address;
        OpensAt = restaurant.OpenAt;
        ClosesAt = restaurant.CloseAt;
        ImageUrl = restaurant.ImageUrl;
        Dishes = restaurant.Dishes!.Select(d => new DishModel(d));
    }
    
    public class DishModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }

        public DishModel(Dish dish)
        {
            Id = dish.Id;
            Name = dish.Name;
            Price = dish.Price;
            ImageUrl = dish.ImageUrl;
            IsAvailable = dish.IsAvailable;
        }
    }
}