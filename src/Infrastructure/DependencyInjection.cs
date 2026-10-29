using System.Data.Common;
using Dapper;
using FlashSale.Application.Abstractions;
using FlashSale.Domain.Repositories;
using FlashSale.Infrastructure.Messages;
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

            services.AddOptions<KafkaProducerOption>()
                .Bind(config.GetSection(KafkaProducerOption.SectionName))
                .Validate(o => !string.IsNullOrWhiteSpace(o.BootstrapServers), "Kafka:BootstrapServers 未設定")
                .Validate(o => !string.IsNullOrWhiteSpace(o.Topics.StockCompensation), "Kafka:Topic.StockCompensation 未設定")
                .Validate(o => !string.IsNullOrWhiteSpace(o.Topics.OrderCreated), "Kafka:Topic.OrderCreated 未設定")
                .ValidateOnStart();
            services.AddOptions<KafkaConsumerOption>()
                .Bind(config.GetSection(KafkaConsumerOption.SectionName))
                .Validate(o => !string.IsNullOrWhiteSpace(o.BootstrapServers), "Kafka:BootstrapServers 未設定")
                .Validate(o => !string.IsNullOrWhiteSpace(o.GroupId), "Kafka:GroupId 未設定")
                .Validate(o => !string.IsNullOrWhiteSpace(o.Topics.StockCompensation), "Kafka:Topic.StockCompensation 未設定")
                .Validate(o => !string.IsNullOrWhiteSpace(o.Topics.OrderCreated), "Kafka:Topic.OrderCreated 未設定")
                .Validate(o => o.ConsumerCount.StockCompensation > 0, "Kafka:ConsumerCount.StockCompensation 分區有誤")
                .Validate(o => o.ConsumerCount.OrderCreated > 0, "Kafka:ConsumerCount.OrderCreated 分區有誤")
                .ValidateOnStart();

            services.AddHostedService<OrderCreatedConsumer>();

            services.AddSingleton<IEventPublisher, EventPublish>();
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