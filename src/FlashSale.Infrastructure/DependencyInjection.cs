using System.Data;
using System.Data.Common;
using Dapper;
using FlashSale.Domain.Repositories;
using FlashSale.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using StackExchange.Redis;

namespace FlashSale.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            DefaultTypeMap.MatchNamesWithUnderscores = true;
            var dbConnectionString = config.GetConnectionString("FlashSale")
                ?? throw new InvalidOperationException("Db 缺少 Connection String");
            var redisConnectionString = config.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Redis 缺少 Connection String");

            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(redisConnectionString)
            );
            services.AddScoped<DbConnection>(
                _ => new MySqlConnection(dbConnectionString)
            );
            services.AddScoped<IFirstNameRepository, FirstNameRepository>();
            services.AddScoped<ILastNameRepository, LastNameRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();

            services.AddScoped<IStockCacheRepository, StockCacheRepository>();

            return services;
        }
    }
}