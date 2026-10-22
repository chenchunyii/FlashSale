using FlashSale.Domain.Enums;

namespace FlashSale.Domain.Models
{
    public class FlashSaleDetail
    {
        public string Email { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public OrderStatusEnum Status { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}