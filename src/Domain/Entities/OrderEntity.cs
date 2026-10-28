using FlashSale.Domain.Enums;

namespace FlashSale.Domain.Entities
{
    public class OrderEntity : BaseEntity
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public OrderStatusEnum Status { get; set; }
        public Guid EventId { get; set; }
    }
}