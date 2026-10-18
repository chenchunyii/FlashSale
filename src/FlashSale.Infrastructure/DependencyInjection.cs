using System.Data;
using Dapper;
using FlashSale.Domain.IRepositories;
using FlashSale.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;

namespace FlashSale.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            DefaultTypeMap.MatchNamesWithUnderscores = true;
            var connectionString = config.GetConnectionString("FlashSale")
                ?? throw new InvalidCastException("缺少 Connection String");

            services.AddScoped<IDbConnection>(
                _ => new MySqlConnection(connectionString)
            );
            services.AddScoped<IFirstNameRepository, FirstNameRepository>();
            services.AddScoped<ILastNameRepository, LastNameRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            return services;
        }
    }
}