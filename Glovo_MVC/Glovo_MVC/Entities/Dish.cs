namespace Glovo_MVC.Entities;

public class Dish : BaseEntity
{
    public required Guid RestaurantId { get; set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    
    public Restaurant? Restaurant { get; set; }
    
    public ICollection<DishInOrder>? DishInOrders { get; set; }
}