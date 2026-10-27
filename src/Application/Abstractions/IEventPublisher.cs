namespace FlashSale.Application.Abstractions
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(string key, T message, CancellationToken ct = default);
    }
}