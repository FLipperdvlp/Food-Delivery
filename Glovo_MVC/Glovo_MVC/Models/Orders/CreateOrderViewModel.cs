using Glovo_MVC.Entities;
using Glovo_MVC.Entities.Owned;

namespace Glovo_MVC.Models.Orders;

public class CreateOrderViewModel
{
    //TODO: GUID
    public Guid RestaurantId { get; set; }
    
    //TODO: STRING
    public string? RestaurantName { get; set; }
    
    //TODO: LIST
    public List<DishModel>? Dishes { get; set; }
    
    //TODO: CONSTRUCTOR
    public CreateOrderViewModel()
    {
        
    }
    public CreateOrderViewModel(Restaurant restaurant)
    {
        RestaurantId = restaurant.Id;
        RestaurantName = restaurant.Name;
        Dishes = restaurant.Dishes!.Select(d => new DishModel(d)).ToList();
    }
    
    //TODO: REQUEST
    public decimal DestinationX { get; set; }
    public decimal DestinationY { get; set; }
    
    
    //TODO: CLASS
    public class DishModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int Quantity { get; set; }

        public DishModel(Dish dish)
        {
            Id = dish.Id;
            Name = dish.Name;
            Price = dish.Price;
            ImageUrl = dish.ImageUrl;
            IsAvailable = dish.IsAvailable;
            Quantity = 0;
        }
    }
}