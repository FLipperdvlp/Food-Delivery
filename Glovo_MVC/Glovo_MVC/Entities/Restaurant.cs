using Glovo_MVC.Entities.Owned;

namespace Glovo_MVC.Entities;

public class Restaurant : BaseEntity
{
    public required string Name { get; set; }
    public required string Address { get; set; }
    
    public required TimeSpan OpenAt { get; set; } 
    public required TimeSpan CloseAt { get; set; } 
    public required string ImageUrl { get; set; }
    
    public Coordinates?  Coordinates { get; set; }
    
    public ICollection<Order>? Orders { get; set; }
    public ICollection<Dish>? Dishes { get; set; }
}