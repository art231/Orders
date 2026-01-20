using System.ComponentModel.DataAnnotations;

namespace Orders.Application.DTOs
{
    /// <summary>
    /// DTO для создания заказа
    /// </summary>
    public class CreateOrderDto
    {
        /// <summary>
        /// Номер заказа
        /// </summary>
        [Required(ErrorMessage = "Номер заказа обязателен")]
        [StringLength(50, ErrorMessage = "Номер заказа не должен превышать 50 символов")]
        public string OrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// Описание заказа
        /// </summary>
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string Description { get; set; } = string.Empty;
    }
}
