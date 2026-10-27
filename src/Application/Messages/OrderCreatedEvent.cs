namespace FlashSale.Application.Messages
{
    public class OrderCreatedEvent
    {
        public Guid EventId { get; set; }
        public long UserId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}