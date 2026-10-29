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
            var consumerCount = _options.Value.ConsumerCount.OrderCreated;
            var tasks = Enumerable.Range(0, consumerCount)
                    .Select(i => Task.Run(() => RunConsumerLoopAsync(i, ct), ct));

            await Task.WhenAll(tasks);
        }

        private async Task RunConsumerLoopAsync(int index, CancellationToken ct)
        {
            var config = new ConsumerConfig()
            {
                BootstrapServers = _options.Value.BootstrapServers,
                GroupId = _options.Value.GroupId,
                EnableAutoCommit = false,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                ClientId = $"{_options.Value.GroupId}-{index}"
            };

            using var consumer = new ConsumerBuilder<string, string>(config)
                .SetErrorHandler((_, e) => _logger.LogError("KafkaConsumerSettings 分區[c-{Index}] 錯誤：{Reason}", index, e.Reason))
                .SetPartitionsAssignedHandler((_, ps) =>
                    _logger.LogInformation("分配到分區[c-{Index}]：{P}", index, string.Join(", ", ps)))
                .SetPartitionsRevokedHandler((_, ps) =>
                    _logger.LogInformation("分區[c-{Index}]被收回：{P}", index, string.Join(", ", ps)))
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
                        _logger.LogError(ex, "分區[c-{Index}] 讀取失敗", index);
                        continue;
                    }

                    try
                    {
                        await HandleAsync(result, ct);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogCritical(ex, "分區[c-{Index}]訊息處理失敗，已略過 Offset={Offset} Value={Value}",
                            index, result.TopicPartitionOffset, result.Message.Value);
                    }

                    try
                    {
                        consumer.Commit(result);
                    }
                    catch (KafkaException ex)
                    {
                        _logger.LogWarning(ex, "分區[c-{Index}] Commit 失敗，可能重新消費", index);
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogCritical(ex, "分區[c-{Index}] 發生 Kafka Consumer 關機事件以外的錯誤", index);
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