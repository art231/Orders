using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Orders.MessageBroker.Interfaces;
using Orders.MessageBroker.Services;

namespace Orders.MessageBroker
{
    /// <summary>
    /// Методы расширения для регистрации сервисов брокера сообщений
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Добавляет сервисы брокера сообщений в контейнер зависимостей
        /// </summary>
        /// <param name="services">Коллекция сервисов</param>
        /// <param name="configuration">Конфигурация</param>
        /// <returns>Коллекция сервисов</returns>
        public static IServiceCollection AddMessageBroker(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IMessagePublisher, RabbitMQPublisher>();
            return services;
        }
    }
}
