using Orders.Domain.Entities;

namespace Orders.MessageBroker.Interfaces
{
    /// <summary>
    /// Интерфейс для публикации сообщений в брокер сообщений
    /// </summary>
    public interface IMessagePublisher
    {
        /// <summary>
        /// Публикует событие обновления статуса заказа
        /// </summary>
        /// <param name="order">Заказ</param>
        Task PublishOrderStatusUpdatedAsync(Order order);
    }
}
