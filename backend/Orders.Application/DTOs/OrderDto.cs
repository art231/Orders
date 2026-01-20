using Orders.Domain.Entities;
using System;

namespace Orders.Application.DTOs
{
    /// <summary>
    /// DTO для отображения заказа
    /// </summary>
    public class OrderDto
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

        /// <summary>
        /// Преобразование сущности в DTO
        /// </summary>
        /// <param name="order">Сущность заказа</param>
        /// <returns>DTO заказа</returns>
        public static OrderDto FromEntity(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                Description = order.Description,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt
            };
        }
    }
}
