using Glovo_MVC.DataBase;
using Glovo_MVC.Interfaces;
using Glovo_MVC.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddDbContext<AppDBContext>(options => 
        options.UseSqlite("Data source = Glovo.db"));

    builder.Services.AddScoped<IRestaurantsService, RestaurantService>();
    builder.Services.AddScoped<IOrdersService, OrderService>();
    
    builder.Services.AddControllersWithViews();
}
var app = builder.Build();
{
    app.UseStaticFiles();
    app.MapControllers();app.MapControllerRoute("default", "{controller}/{action}/{id?}");
    app.Run();
}