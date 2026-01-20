using Microsoft.AspNetCore.Mvc;
using Orders.Application.DTOs;
using Orders.Application.Services;
using Orders.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace Orders.API.Controllers
{
    /// <summary>
    /// Контроллер для Server-Sent Events (SSE) уведомлений о заказах
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrderEventsController : ControllerBase
    {
        private static readonly ConcurrentDictionary<Guid, OrderEventStream> _eventStreams = new();
        private readonly OrderService _orderService;

        /// <summary>
        /// Конструктор контроллера
        /// </summary>
        /// <param name="orderService">Сервис заказов</param>
        public OrderEventsController(OrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Подписаться на события изменения статуса заказа
        /// </summary>
        /// <param name="orderId">Идентификатор заказа</param>
        /// <returns>Поток событий SSE</returns>
        [HttpGet("{orderId}")]
        public async Task SubscribeToOrderEvents(Guid orderId)
        {
            Response.Headers.Add("Content-Type", "text/event-stream");
            Response.Headers.Add("Cache-Control", "no-cache");
            Response.Headers.Add("Connection", "keep-alive");

            // Проверяем существование заказа
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                await SendEventAsync("error", new { message = $"Заказ с идентификатором {orderId} не найден" });
                return;
            }

            var streamId = Guid.NewGuid();
            var eventStream = new OrderEventStream(streamId, orderId, Response.BodyWriter);
            _eventStreams.TryAdd(streamId, eventStream);

            // Отправляем начальное состояние заказа
            await SendEventAsync("order-updated", order);

            try
            {
                // Держим соединение открытым
                var cancellationTokenSource = new CancellationTokenSource();
                while (!cancellationTokenSource.Token.IsCancellationRequested)
                {
                    await Task.Delay(30000, cancellationTokenSource.Token); // Keep-alive каждые 30 секунд
                    await SendEventAsync("ping", new { timestamp = DateTime.UtcNow });
                }
            }
            catch (TaskCanceledException)
            {
                // Клиент закрыл соединение
            }
            finally
            {
                _eventStreams.TryRemove(streamId, out _);
            }
        }

        /// <summary>
        /// Отправить событие обновления статуса заказа (для внутреннего использования)
        /// </summary>
        /// <param name="orderId">Идентификатор заказа</param>
        /// <param name="orderDto">Обновленный заказ</param>
        [HttpPost("{orderId}/notify")]
        public async Task<IActionResult> NotifyOrderUpdate(Guid orderId, [FromBody] OrderDto orderDto)
        {
            // Находим все потоки, подписанные на этот заказ
            var streams = _eventStreams.Values.Where(s => s.OrderId == orderId).ToList();
            
            foreach (var stream in streams)
            {
                try
                {
                    await stream.SendEventAsync("order-updated", orderDto);
                }
                catch
                {
                    // Если отправка не удалась, удаляем поток
                    _eventStreams.TryRemove(stream.Id, out _);
                }
            }

            return Ok(new { notifiedStreams = streams.Count });
        }

        private async Task SendEventAsync(string eventType, object data)
        {
            var jsonData = System.Text.Json.JsonSerializer.Serialize(data);
            var eventMessage = $"event: {eventType}\ndata: {jsonData}\n\n";
            
            await Response.WriteAsync(eventMessage);
            await Response.Body.FlushAsync();
        }

        private class OrderEventStream
        {
            public Guid Id { get; }
            public Guid OrderId { get; }
            private readonly System.IO.Pipelines.PipeWriter _writer;

            public OrderEventStream(Guid id, Guid orderId, System.IO.Pipelines.PipeWriter writer)
            {
                Id = id;
                OrderId = orderId;
                _writer = writer;
            }

            public async Task SendEventAsync(string eventType, object data)
            {
                var jsonData = System.Text.Json.JsonSerializer.Serialize(data);
                var eventMessage = $"event: {eventType}\ndata: {jsonData}\n\n";
                
                var bytes = System.Text.Encoding.UTF8.GetBytes(eventMessage);
                await _writer.WriteAsync(bytes);
                await _writer.FlushAsync();
            }
        }
    }
}
