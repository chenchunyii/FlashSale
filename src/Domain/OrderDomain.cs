using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
namespace FlashSale.Domain
{
    public class OrderDomain
    {
        public OrderEntity CreateFlashSale(long id, long productId)
        {
            return new OrderEntity()
            {
                UserId = id,
                ProductId = productId,
                Quantity = 1,
                Status = OrderStatusEnum.Pending
            };
        }
    }
}