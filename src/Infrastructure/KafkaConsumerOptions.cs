namespace FlashSale.Infrastructure
{
    public class KafkaConsumerOption
    {
        public string BootstrapServers { get; set; } = null!;
        public KafkaTopic Topics { get; set; } = new();
        public string GroupId { get; set; } = null!;
        public const string SectionName = "KafkaConsumerSettings";
        public KafkaConsumerCount ConsumerCount { get; set; } = new();
    }
}