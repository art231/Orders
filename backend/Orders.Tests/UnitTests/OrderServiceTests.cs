using Moq;
using Orders.Application.DTOs;
using Orders.Application.Services;
using Orders.Domain.Entities;
using Orders.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Orders.Tests.UnitTests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _mockRepository;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _mockRepository = new Mock<IOrderRepository>();
            _orderService = new OrderService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ExistingOrder_ReturnsOrderDto()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new Order
            {
                Id = orderId,
                OrderNumber = "TEST-001",
                Description = "Test order",
                Status = OrderStatus.Created,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _mockRepository.Setup(r => r.GetByIdAsync(orderId))
                .ReturnsAsync(order);

            // Act
            var result = await _orderService.GetOrderByIdAsync(orderId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(orderId, result.Id);
            Assert.Equal("TEST-001", result.OrderNumber);
            Assert.Equal(OrderStatus.Created, result.Status);
        }

        [Fact]
        public async Task GetOrderByIdAsync_NonExistingOrder_ReturnsNull()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(orderId))
                .ReturnsAsync((Order?)null);

            // Act
            var result = await _orderService.GetOrderByIdAsync(orderId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateOrderAsync_ValidData_CreatesOrder()
        {
            // Arrange
            var createOrderDto = new CreateOrderDto
            {
                OrderNumber = "NEW-001",
                Description = "New test order"
            };

            _mockRepository.Setup(r => r.ExistsByOrderNumberAsync("NEW-001"))
                .ReturnsAsync(false);

            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            // Act
            var result = await _orderService.CreateOrderAsync(createOrderDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("NEW-001", result.OrderNumber);
            Assert.Equal("New test order", result.Description);
            Assert.Equal(OrderStatus.Created, result.Status);
            _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Order>()), Times.Once);
        }

        [Fact]
        public async Task CreateOrderAsync_DuplicateOrderNumber_ThrowsException()
        {
            // Arrange
            var createOrderDto = new CreateOrderDto
            {
                OrderNumber = "DUPLICATE-001",
                Description = "Duplicate order"
            };

            _mockRepository.Setup(r => r.ExistsByOrderNumberAsync("DUPLICATE-001"))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _orderService.CreateOrderAsync(createOrderDto));
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_ExistingOrder_UpdatesStatus()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var existingOrder = new Order
            {
                Id = orderId,
                OrderNumber = "TEST-001",
                Description = "Test order",
                Status = OrderStatus.Created,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var updateDto = new UpdateOrderStatusDto
            {
                Status = OrderStatus.Shipped
            };

            _mockRepository.Setup(r => r.GetByIdAsync(orderId))
                .ReturnsAsync(existingOrder);

            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            // Act
            var result = await _orderService.UpdateOrderStatusAsync(orderId, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(OrderStatus.Shipped, result.Status);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Order>()), Times.Once);
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_NonExistingOrder_ReturnsNull()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var updateDto = new UpdateOrderStatusDto
            {
                Status = OrderStatus.Shipped
            };

            _mockRepository.Setup(r => r.GetByIdAsync(orderId))
                .ReturnsAsync((Order?)null);

            // Act
            var result = await _orderService.UpdateOrderStatusAsync(orderId, updateDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllOrdersAsync_ReturnsPaginatedResults()
        {
            // Arrange
            var orders = new List<Order>
            {
                new Order { Id = Guid.NewGuid(), OrderNumber = "TEST-001", Status = OrderStatus.Created },
                new Order { Id = Guid.NewGuid(), OrderNumber = "TEST-002", Status = OrderStatus.Shipped }
            };

            _mockRepository.Setup(r => r.GetAllAsync(1, 10))
                .ReturnsAsync((orders, 2));

            // Act
            var (resultOrders, totalCount) = await _orderService.GetAllOrdersAsync(1, 10);

            // Assert
            Assert.Equal(2, totalCount);
            Assert.Equal(2, resultOrders.Count());
        }
    }
}
