using Orders.Application.DTOs;
using Orders.Domain.Entities;
using Orders.Domain.Interfaces;
using Orders.MessageBroker.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orders.Application.Services
{
    /// <summary>
    /// Сервис для работы с заказами
    /// </summary>
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMessagePublisher _messagePublisher;

        /// <summary>
        /// Конструктор сервиса
        /// </summary>
        /// <param name="orderRepository">Репозиторий заказов</param>
        /// <param name="messagePublisher">Публикатор сообщений</param>
        public OrderService(IOrderRepository orderRepository, IMessagePublisher messagePublisher)
        {
            _orderRepository = orderRepository;
            _messagePublisher = messagePublisher;
        }

        /// <summary>
        /// Получить заказ по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <returns>DTO заказа или null, если не найден</returns>
        public async Task<OrderDto?> GetOrderByIdAsync(Guid id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return order != null ? OrderDto.FromEntity(order) : null;
        }

        /// <summary>
        /// Получить все заказы с пагинацией
        /// </summary>
        /// <param name="pageNumber">Номер страницы (начиная с 1)</param>
        /// <param name="pageSize">Размер страницы</param>
        /// <returns>Список DTO заказов и общее количество</returns>
        public async Task<(IEnumerable<OrderDto> Orders, int TotalCount)> GetAllOrdersAsync(int pageNumber, int pageSize)
        {
            var (orders, totalCount) = await _orderRepository.GetAllAsync(pageNumber, pageSize);
            
            var orderDtos = new List<OrderDto>();
            foreach (var order in orders)
            {
                orderDtos.Add(OrderDto.FromEntity(order));
            }

            return (orderDtos, totalCount);
        }

        /// <summary>
        /// Создать новый заказ
        /// </summary>
        /// <param name="createOrderDto">DTO для создания заказа</param>
        /// <returns>Созданный DTO заказа</returns>
        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            // Проверка уникальности номера заказа
            var exists = await _orderRepository.ExistsByOrderNumberAsync(createOrderDto.OrderNumber);
            if (exists)
            {
                throw new InvalidOperationException($"Заказ с номером '{createOrderDto.OrderNumber}' уже существует");
            }

            var order = new Order
            {
                OrderNumber = createOrderDto.OrderNumber,
                Description = createOrderDto.Description,
                Status = OrderStatus.Created
            };

            var createdOrder = await _orderRepository.CreateAsync(order);
            return OrderDto.FromEntity(createdOrder);
        }

        /// <summary>
        /// Обновить статус заказа
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <param name="updateOrderStatusDto">DTO для обновления статуса</param>
        /// <returns>Обновленный DTO заказа или null, если не найден</returns>
        public async Task<OrderDto?> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusDto updateOrderStatusDto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                return null;

            order.Status = updateOrderStatusDto.Status;
            var updatedOrder = await _orderRepository.UpdateAsync(order);

            // Публикуем событие об обновлении статуса заказа
            await _messagePublisher.PublishOrderStatusUpdatedAsync(updatedOrder);

            return OrderDto.FromEntity(updatedOrder);
        }

        /// <summary>
        /// Удалить заказ
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <returns>True, если удаление успешно</returns>
        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            return await _orderRepository.DeleteAsync(id);
        }
    }
}
