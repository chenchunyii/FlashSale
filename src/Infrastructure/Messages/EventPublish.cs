using System.Text.Json;
using Confluent.Kafka;
using FlashSale.Application.Abstractions;
using FlashSale.Application.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FlashSale.Infrastructure.Messages
{
    public class EventPublish : IEventPublisher, IDisposable
    {
        private readonly ILogger<EventPublish> _logger;
        private readonly IProducer<string, string> _producer; // Connection
        private readonly Dictionary<Type, string> _topics;

        public EventPublish
        (
            ILogger<EventPublish> logger,
            IOptions<KafkaProducerOption> options
        )
        {
            _logger = logger;

            var config = new ProducerConfig
            {
                BootstrapServers = options.Value.BootstrapServers,
                Acks = Acks.All,            // 所有副本都寫入才算成功
                EnableIdempotence = true,   // broker 端去重，避免重送造成重複
                MessageTimeoutMs = 10000    // 最多等 10 秒；預設 300 秒太久
            };

            _producer = new ProducerBuilder<string, string>(config).Build();

            var topics = options.Value.Topics;
            _topics = new()
            {
                [typeof(OrderCreatedEvent)] = topics.OrderCreated,
            };
        }
        public async Task PublishAsync<T>(string key, T message, CancellationToken ct = default)
        {
            if (!_topics.TryGetValue(typeof(T), out var topic))
                throw new InvalidOperationException($"{typeof(T).Name} 沒有對應的 Kafka topic");

            var kafkaMessage = new Message<string, string>
            {
                Key = key,
                Value = JsonSerializer.Serialize(message)
            };

            try
            {
                var result = await _producer.ProduceAsync(topic, kafkaMessage, ct);
                _logger.LogInformation("KafkaProducerSettings 訊息已發送 Topic={Topic} Key={Key} Position={Position}",
                    topic, key, result.TopicPartitionOffset);
            }
            catch (ProduceException<string, string> ex)
            {
                _logger.LogError(ex, "KafkaProducerSettings 訊息發送失敗 Topic={Topic} Key={Key} Reason={Reason}",
                    topic, key, ex.Error.Reason);
                throw;
            }
        }

        public void Dispose()
        {
            _producer.Flush(TimeSpan.FromSeconds(5));   // 送出 buffer 裡還沒送的訊息
            _producer.Dispose();
        }
    }
}