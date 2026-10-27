namespace FlashSale.Infrastructure
{
    public class KafkaConsumerOption
    {
        public string BootstrapServers { get; set; } = null!;
        public KafkaTopic Topics { get; set; } = new();
        public string ConsumerGroupId { get; set; } = null!;
        public const string SectionName = "KafkaConsumerSettings";
    }
}