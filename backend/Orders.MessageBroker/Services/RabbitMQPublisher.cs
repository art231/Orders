using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Orders.Domain.Entities;
using Orders.MessageBroker.Interfaces;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Orders.MessageBroker.Services
{
    /// <summary>
    /// Реализация публикатора сообщений через RabbitMQ
    /// </summary>
    public class RabbitMQPublisher : IMessagePublisher, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQPublisher> _logger;
        private const string ExchangeName = "orders.exchange";
        private const string QueueName = "orders.queue";
        private const string RoutingKey = "order.status.updated";

        /// <summary>
        /// Конструктор публикатора RabbitMQ
        /// </summary>
        /// <param name="configuration">Конфигурация</param>
        /// <param name="logger">Логгер</param>
        public RabbitMQPublisher(IConfiguration configuration, ILogger<RabbitMQPublisher> logger)
        {
            _logger = logger;

            var factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMQ:Host"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:Username"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };

            try
            {
                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Объявляем exchange и queue
                _channel.ExchangeDeclare(
                    exchange: ExchangeName,
                    type: ExchangeType.Direct,
                    durable: true,
                    autoDelete: false);

                _channel.QueueDeclare(
                    queue: QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                _channel.QueueBind(
                    queue: QueueName,
                    exchange: ExchangeName,
                    routingKey: RoutingKey);

                _logger.LogInformation("RabbitMQ publisher initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize RabbitMQ publisher");
                throw;
            }
        }

        /// <summary>
        /// Публикует событие обновления статуса заказа
        /// </summary>
        /// <param name="order">Заказ</param>
        public async Task PublishOrderStatusUpdatedAsync(Order order)
        {
            try
            {
                var message = new
                {
                    EventType = "OrderStatusUpdated",
                    OrderId = order.Id,
                    OrderNumber = order.OrderNumber,
                    OldStatus = order.Status.ToString(),
                    NewStatus = order.Status.ToString(), // В реальном сценарии нужно передавать старый и новый статус
                    Timestamp = DateTime.UtcNow
                };

                var jsonMessage = JsonSerializer.Serialize(message);
                var body = Encoding.UTF8.GetBytes(jsonMessage);

                var properties = _channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.ContentType = "application/json";
                properties.MessageId = Guid.NewGuid().ToString();
                properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

                _channel.BasicPublish(
                    exchange: ExchangeName,
                    routingKey: RoutingKey,
                    basicProperties: properties,
                    body: body);

                _logger.LogInformation(
                    "Published order status updated event for order {OrderId} ({OrderNumber}) with status {Status}",
                    order.Id, order.OrderNumber, order.Status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish order status updated event for order {OrderId}", order.Id);
                throw;
            }
        }

        /// <summary>
        /// Освобождает ресурсы
        /// </summary>
        public void Dispose()
        {
            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
