using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Interfaces.Repositories;
using Shop.Storage;
using Shop.Storage.Repositories;
using Shop.WebApi.Services;

namespace Les10_11.Shop;

public static class DependencyInjection
{
    public static IServiceCollection AddWebApi(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ShopContext>(options =>
            options.UseInMemoryDatabase("Shop"));

        // Repositories
        services.AddScoped<IToyRepository, ToyRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();

        services.AddScoped<ToyService>();

        services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

        return services;
    }
};
