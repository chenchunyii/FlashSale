using FlashSale.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace FlashSale.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<FirstNameApplication>();
            services.AddScoped<FirstNameDomain>();
            services.AddScoped<LastNameApplication>();
            services.AddScoped<LastNameDomain>();
            services.AddScoped<UserApplication>();
            services.AddScoped<UserDomain>();
            services.AddScoped<OrderApplication>();
            services.AddScoped<OrderDomain>();
            services.AddScoped<ProductApplication>();
            services.AddScoped<ProductDomain>();

            return services;
        }
    }
}