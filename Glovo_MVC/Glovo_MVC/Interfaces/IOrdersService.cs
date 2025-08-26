using Glovo_MVC.DataBase;
using Glovo_MVC.Entities;
using Glovo_MVC.Enums;
using Glovo_MVC.Models.Orders;
using Microsoft.EntityFrameworkCore;

namespace Glovo_MVC.Interfaces;

public interface IOrdersService
{
    Task<IEnumerable<Order>> GetOrdersAsync(Guid clientId);

    Task<IEnumerable<Order>> GetPendingOrdersAsync();

    Task<Order?> GetOrderByIdAsync(Guid id);

    Task<Order> SetCourierToOrderAsync(Guid orderId, Guid courierId);

    Task<Order> ChangeOrderStatusAsync(Guid orderId, OrderStatus status);
    
    Task<Order> CreateOrderAsync(Guid clientId, Guid restaurantId, IEnumerable<(Guid, int)> dishesIdWithAmount);
}