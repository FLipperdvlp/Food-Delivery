using Glovo_MVC.DataBase;
using Glovo_MVC.Entities;
using Glovo_MVC.Enums;
using Glovo_MVC.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Glovo_MVC.Services;

public class OrderService(AppDBContext dbContext) : IOrdersService
{
    public async Task<IEnumerable<Order>> GetOrdersAsync(Guid clientId)
    {
        return await dbContext.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.Courier)
            .Where(o => o.ClientId == clientId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
    {
        return await dbContext.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.Courier)
            .Where(o => o.Status == OrderStatus.Pending)
            .ToListAsync();
    }


    public async Task<Order?> GetOrderByIdAsync(Guid id)
    {
        return await dbContext.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.Courier)
            .FirstOrDefaultAsync(o => o.ClientId == id);
    }


    public async Task<Order> SetCourierToOrderAsync(Guid orderId, Guid courierId)
    {
        var order = await dbContext.Orders.FindAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        order.CourierId = courierId;
        await dbContext.SaveChangesAsync();

        return order;
    }

    public async Task<Order> ChangeOrderStatusAsync(Guid orderId, OrderStatus status)
    {
        var order = await dbContext.Orders.FindAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        order.Status = status;
        await dbContext.SaveChangesAsync();

        return order;
    }

    public async Task<Order> CreateOrderAsync(Guid clientId, Guid restaurantId, //Картеж
        IEnumerable<(Guid, int)> dishesIdWithAmount)
    {
        var orderId = Guid.NewGuid();
 
        var newOrder = new Order
        {
            Id = orderId,
            ClientId = clientId,
            CourierId = Guid.Empty,
            DestinationCoordinates = new Entities.Owned.Coordinates(0, 0),
            RestaurantId = restaurantId,
            Status = OrderStatus.Pending,
            DishesInOrder = dishesIdWithAmount.Select(item => new DishInOrder
            {
                OrderId = orderId,
                DishId = item.Item1,
                Amount = item.Item2
            }).ToList()
        };
 
        dbContext.Orders.Add(newOrder);
        await dbContext.SaveChangesAsync();
 
        return newOrder;
    }
}