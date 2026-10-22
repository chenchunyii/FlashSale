namespace FlashSale.Domain.Entities
{
    public class UserEntity : BaseEntity
    {
        public long Id { get; set; }
        public string Email { get; set; } = null!;
        public string Name { get; set; } = null!;
    }
}