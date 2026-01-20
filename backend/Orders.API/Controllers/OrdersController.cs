using Microsoft.AspNetCore.Mvc;
using Orders.Application.DTOs;
using Orders.Application.Services;
using System;
using System.Threading.Tasks;

namespace Orders.API.Controllers
{
    /// <summary>
    /// Контроллер для управления заказами
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        /// <summary>
        /// Конструктор контроллера
        /// </summary>
        /// <param name="orderService">Сервис заказов</param>
        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Получить все заказы с пагинацией
        /// </summary>
        /// <param name="pageNumber">Номер страницы (начиная с 1)</param>
        /// <param name="pageSize">Размер страницы (по умолчанию 10)</param>
        /// <returns>Список заказов и общее количество</returns>
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest("Номер страницы и размер страницы должны быть положительными числами. Максимальный размер страницы - 100.");
            }

            var (orders, totalCount) = await _orderService.GetAllOrdersAsync(pageNumber, pageSize);
            
            return Ok(new
            {
                Orders = orders,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            });
        }

        /// <summary>
        /// Получить заказ по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <returns>Заказ</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound($"Заказ с идентификатором {id} не найден");
            }

            return Ok(order);
        }

        /// <summary>
        /// Создать новый заказ
        /// </summary>
        /// <param name="createOrderDto">Данные для создания заказа</param>
        /// <returns>Созданный заказ</returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var order = await _orderService.CreateOrderAsync(createOrderDto);
                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>
        /// Обновить статус заказа
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <param name="updateOrderStatusDto">Данные для обновления статуса</param>
        /// <returns>Обновленный заказ</returns>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusDto updateOrderStatusDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var order = await _orderService.UpdateOrderStatusAsync(id, updateOrderStatusDto);
            if (order == null)
            {
                return NotFound($"Заказ с идентификатором {id} не найден");
            }

            return Ok(order);
        }

        /// <summary>
        /// Удалить заказ
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <returns>Результат удаления</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var result = await _orderService.DeleteOrderAsync(id);
            if (!result)
            {
                return NotFound($"Заказ с идентификатором {id} не найден");
            }

            return NoContent();
        }
    }
}
