using Glovo_MVC.Entities.Owned;
using Glovo_MVC.Enums;

namespace Glovo_MVC.Entities;

public class Order
{
    public Guid Id { get; set; }
    public required Guid ClientId { get; set; }
    public required Guid CourierId { get; set; }
    public required Guid RestaurantId { get; set; }

    public Coordinates Coordinates { get; set; } = null!;
    
    public User? Client { get; set; }
    public User? Courier { get; set; }
    public Restaurant? Restaurant { get; set; }
    
    public ICollection<DishInOrder>? DishesInOrder { get; set; }
    
    public required Coordinates DestinationCoordinates { get; set; }
    public required OrderStatus Status { get; set; }
    
    public ICollection<DishInOrder>?  DishInOrders { get; set; }
    
    public DateTime CreatedAt { get; set; }
}