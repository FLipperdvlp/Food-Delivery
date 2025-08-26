using Glovo_MVC.Enums;

namespace Glovo_MVC.Entities;

public class User : BaseEntity
{
    public required string Phone { get; set; }
    public required string Name { get; set; }
    public required string PasswordHash { get; set; }
    public required UserRole Role { get; set; }
    public string? ImageURL { get; set; }
    
    public ICollection<Order>? OrderAsClient { get; set; }
    public ICollection<Order>? OrderAsCourier { get; set; }
}