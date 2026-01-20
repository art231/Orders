using System;

namespace Orders.Domain.Entities
{
    /// <summary>
    /// Сущность заказа
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Уникальный идентификатор заказа
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Номер заказа
        /// </summary>
        public string OrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// Описание заказа
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Статус заказа
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// Дата создания заказа
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Дата последнего обновления заказа
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Статусы заказа
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// Создан
        /// </summary>
        Created = 1,

        /// <summary>
        /// Отправлен
        /// </summary>
        Shipped = 2,

        /// <summary>
        /// Доставлен
        /// </summary>
        Delivered = 3,

        /// <summary>
        /// Отменен
        /// </summary>
        Cancelled = 4
    }
}
