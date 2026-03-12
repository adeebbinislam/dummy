using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PricingEngine.Application.Interfaces;
using PricingEngine.Application.Services;
using PricingEngine.Domain.Repositories;
using PricingEngine.Infrastructure.Persistence;
using PricingEngine.Infrastructure.Repositories;

namespace PricingEngine.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PricingDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IPricingRepository, PricingRepository>();
        services.AddScoped<ICartRepository, CartRepository>();

        return services;
    }
}
