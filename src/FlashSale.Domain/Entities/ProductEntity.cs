namespace FlashSale.Domain.Entities
{
    public class ProductEntity : BaseEntity
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stack { get; set; }
        public DateTime SaleStartAt { get; set; }
        public DateTime SaleEndAt { get; set; }
    }
}