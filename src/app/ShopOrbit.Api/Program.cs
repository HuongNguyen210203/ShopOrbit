using Microsoft.EntityFrameworkCore;
using ShopOrbit.Application.Categories;
using ShopOrbit.Application.Products;
using ShopOrbit.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;


services.AddControllers();

services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("Default")));


services.AddScoped<IProductService, ProductService>();
services.AddScoped<ICategoryService, CategoryService>();


services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/swagger"));
app.Run();