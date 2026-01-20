using Orders.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Orders.Application.DTOs
{
    /// <summary>
    /// DTO для обновления статуса заказа
    /// </summary>
    public class UpdateOrderStatusDto
    {
        /// <summary>
        /// Новый статус заказа
        /// </summary>
        [Required(ErrorMessage = "Статус обязателен")]
        [EnumDataType(typeof(OrderStatus), ErrorMessage = "Недопустимое значение статуса")]
        public OrderStatus Status { get; set; }
    }
}
