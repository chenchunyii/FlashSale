using System.ComponentModel;

namespace FlashSale.Domain.Enums
{
    public enum OrderStatusEnum
    {
        [Description("未知")]
        None = 0,
        [Description("付款中")]
        Pending = 1,
        [Description("付款")]
        Paid = 2,
        [Description("取消")]
        Cancel = 3
    }
}