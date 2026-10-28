using System.ComponentModel;

namespace FlashSale.Domain.Enums
{
    public enum CreateOrderResultEnum
    {
        [Description("未知")]
        None = 0,
        [Description("建立成功")]
        Created = 1,
        [Description("重複")]
        Duplicate = 2,
        [Description("庫存不足")]
        OutOfStock = 3
    }
}