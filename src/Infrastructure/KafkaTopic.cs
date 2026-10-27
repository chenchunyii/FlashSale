namespace FlashSale.Infrastructure
{
    public class KafkaTopic
    {
        public string StockCompensation { get; set; } = null!;
        public string OrderCreated { get; set; } = null!;
    }
}