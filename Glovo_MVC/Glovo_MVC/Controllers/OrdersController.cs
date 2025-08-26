using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Glovo_MVC.Interfaces;
using Glovo_MVC.Models.Orders;
using Glovo_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Glovo_MVC.Controllers;

[Route("Orders")]
public class OrdersController(
    IOrdersService orderService,
    IRestaurantsService restaurantsService
    ) : Controller
{
    private readonly Guid _tempClient = Guid.Parse("8a5b2c3d-4e5f-6a7b-8c9d-0e1f2a3b4c5d");
    
    [Route("history")]
    public async Task<IActionResult> OrderHistory()
    {
        var orders = await orderService.GetOrderByIdAsync(_tempClient);
        
        return View(orders);
    }

    [Route("create")]
    [HttpGet]
    public async Task<IActionResult> CreateOrder([FromQuery, Required] Guid restaurantId)
    {
        var restaurant = await restaurantsService
            .GetRestaurantByIdAsync(restaurantId, includeDishes: true);

        if (restaurant is null)
            return Redirect("/restaurants/list");
        
        return View(new CreateOrderViewModel(restaurant));
    }
    
    [Route("create")]
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderViewModel request)
    {
        await Console.Out.WriteLineAsync("REQUEST");
        await Console.Out.WriteLineAsync(JsonSerializer.Serialize(request));
        
        await orderService.CreateOrderAsync(_tempClient, request.RestaurantId, 
            request.Dishes
                .Where(d => d.Quantity > 0)
                .Select(dish => (dish.Id, dish.Quantity))); 
        
        return View();
    }
    
    [Route("pending")]
    public async Task<IActionResult> PendingOrders()
    {
        var orders = await orderService.GetPendingOrdersAsync();
        return View(new PendingOrdersViewModel(orders));
    }
    
    [Route("{id:guid}")]
    public async Task<IActionResult> Order(Guid id)
    {
        var orders = await orderService.GetOrderByIdAsync(id);
        
        if (orders == null)
            return NotFound(); //       404
        
        return View(orders);
    }
    
    [Route("{id:guid}/accept")]
    [HttpPost]
    public async Task<IActionResult> AcceptOrder(Guid id)
    {
        await Task.Delay(0);
        return View();
    }
    
    [Route("{id:guid}/deliver")]
    [HttpPost]
    public async Task<IActionResult> StartDeliveringOrder(Guid id)
    {
        await Task.Delay(0); 
        return View();
    }
    
    [Route("{id:guid}/complete")]
    [HttpPost]
    public async Task<IActionResult> CompleteOrder(Guid id)
    {
        await Task.Delay(0);
        return View();
    }
}