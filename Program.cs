using Microsoft.EntityFrameworkCore;
using ShoppingCart.Data;
using ShoppingCart.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession();

var app = builder.Build();

app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();



app.UseStaticFiles();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Seed sample products
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product
            {
                Name = "Laptop",
                Description = "High performance laptop",
                Price = 15000,
                ImageUrl = "/images/products/laptop.jpg"
            },
            new Product
            {
                Name = "Phone",
                Description = "Smartphone with great camera",
                Price = 8000,
                ImageUrl = "/images/products/phone.jpg"
            },
            new Product
            {
                Name = "Headphones",
                Description = "Wireless headphones",
                Price = 1200,
                ImageUrl = "/images/products/headphones.jpg"
            }
        );

        context.SaveChanges();
    }
}

app.Run();