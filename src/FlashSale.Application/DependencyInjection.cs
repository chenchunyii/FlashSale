using FlashSale.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace FlashSale.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<FirstNameApplication>();
            services.AddScoped<FirstNameDomain>();
            services.AddScoped<LastNameApplication>();
            services.AddScoped<LastNameDoman>();
            services.AddScoped<UserApplication>();
            services.AddScoped<UserDomain>();
            return services;
        }
    }
}