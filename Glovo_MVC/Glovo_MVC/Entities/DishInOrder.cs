namespace Glovo_MVC.Entities;

public class DishInOrder
{
    public required Guid OrderId { get; set; }
    public required Guid DishId { get; set; }
    public required int Amount { get; set; }
    
    public Order? Order { get; set; }
    public Dish? Dish { get; set; }
}