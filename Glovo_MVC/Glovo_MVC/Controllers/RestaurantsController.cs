using System.ComponentModel.DataAnnotations;
using Glovo_MVC.Entities;
using Glovo_MVC.Interfaces;
using Glovo_MVC.Models.Restaurants;
using Glovo_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Glovo_MVC.Controllers;
[Route("restaurants")]
public class RestaurantsController(IRestaurantsService restaurantsService) : Controller
{
    [Route("list")]
    public async Task<IActionResult> RestaurantsList()
    {
        var restaurants = await restaurantsService.GetAllRestaurantsAsync();
            
        return View(new RestaurantsListViewModel(restaurants));
    }
    
    [Route("{id:guid}")]
    public async Task<IActionResult> Restaurant(Guid id)
    {
        var restaurant = await restaurantsService.GetRestaurantByIdAsync(id, true);
    
        if (restaurant is null)
            return RedirectToAction(nameof(RestaurantsList));
            
        return View(new RestaurantViewModel(restaurant));
    }
    
    [Route("{id:guid}/edit")]
    [HttpPost]
    public async Task<IActionResult> EditRestaurant(Guid id, [FromForm] RestaurantViewModel request)
    {
        var restaurant = await restaurantsService.GetRestaurantByIdAsync(id);
    
        if (restaurant is null)
            return RedirectToAction(nameof(RestaurantsList));
    
        restaurant.Name = request.NewName!;
        restaurant.Address = request.NewAddress!;
        restaurant.OpenAt = request.NewOpensAt!.Value;
        restaurant.CloseAt = request.NewClosesAt!.Value;
    
        await restaurantsService.UpdateRestaurantAsync(restaurant);
    
        return Redirect($"/restaurants/{id}");
    }
}