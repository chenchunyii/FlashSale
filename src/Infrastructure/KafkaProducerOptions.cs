namespace FlashSale.Infrastructure
{
    public class KafkaProducerOption
    {
        public string BootstrapServers { get; set; } = null!;
        public KafkaTopic Topics { get; set; } = new();
        public const string SectionName = "KafkaProducerSettings";
    }
}