using System.Text.Json;
using Confluent.Kafka;
using FlashSale.Application;
using FlashSale.Application.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FlashSale.Infrastructure.Messages
{
    public class OrderCreatedConsumer : BackgroundService
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IOptions<KafkaConsumerOption> _options;

        public OrderCreatedConsumer
        (
            ILogger<OrderCreatedConsumer> logger,
            IServiceScopeFactory serviceScopeFactory,
            IOptions<KafkaConsumerOption> options
        )
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
            _options = options;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            await Task.Yield();

            var config = new ConsumerConfig()
            {
                BootstrapServers = _options.Value.BootstrapServers,
                GroupId = _options.Value.GroupId,
                EnableAutoCommit = false,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<string, string>(config)
                .SetErrorHandler((_, e) => _logger.LogError("KafkaConsumerSettings 錯誤：{Reason}", e.Reason))
                .SetPartitionsAssignedHandler((_, ps) =>
                    _logger.LogInformation("分配到分區：{P}", string.Join(", ", ps)))
                .SetPartitionsRevokedHandler((_, ps) =>
                    _logger.LogInformation("分區被收回：{P}", string.Join(", ", ps)))
                .Build();

            consumer.Subscribe(_options.Value.Topics.OrderCreated);

            try
            {
                while (!ct.IsCancellationRequested)
                {
                    ConsumeResult<string, string> result;

                    try
                    {
                        result = consumer.Consume(ct);
                    }
                    catch (ConsumeException ex) when (!ex.Error.IsFatal)
                    {
                        _logger.LogError(ex, "讀取失敗");
                        continue;
                    }

                    try
                    {
                        await HandleAsync(result, ct);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogCritical(ex, "訊息處理失敗，已略過 Offset={Offset} Value={Value}",
                            result.TopicPartitionOffset, result.Message.Value);
                    }

                    try
                    {
                        consumer.Commit(result);
                    }
                    catch (KafkaException ex)
                    {
                        _logger.LogWarning(ex, "Commit 失敗，可能重新消費");
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogCritical(ex, "發生 Kafka Consumer 關機事件以外的錯誤");
            }
            finally
            {
                consumer.Close();
            }
        }

        private async Task HandleAsync
        (
            ConsumeResult<string, string> cr,
            CancellationToken ct
        )
        {
            OrderCreatedEvent? message;
            try
            {
                message = JsonSerializer.Deserialize<OrderCreatedEvent>(cr.Message.Value);
            }
            catch (JsonException ex)
            {
                _logger.LogCritical(ex, "反序列化時發生問題，已略過 Offset={Offset} Value={Value}",
                    cr.TopicPartitionOffset, cr.Message.Value);
                return;
            }

            if (message is null)
            {
                _logger.LogCritical("訊息內容為空，已略過 Offset={Offset} Value={Value}",
                    cr.TopicPartitionOffset, cr.Message.Value);
                return;
            }

            const int maxAttempts = 3;

            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var orderApplication = scope.ServiceProvider.GetRequiredService<OrderApplication>();
                    await orderApplication.ProcessOrderCreatedAsync(message, ct);
                    return;
                }
                catch (Exception ex) when (!ct.IsCancellationRequested && attempt < maxAttempts)
                {
                    _logger.LogWarning(ex, "EventId: {EventId} 第 {Attempt} 次失敗", message.EventId, attempt);

                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), ct);
                }
            }
        }
    }
}