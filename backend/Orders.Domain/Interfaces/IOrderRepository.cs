using Orders.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orders.Domain.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с заказами
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Получить заказ по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <returns>Заказ или null, если не найден</returns>
        Task<Order?> GetByIdAsync(Guid id);

        /// <summary>
        /// Получить все заказы с пагинацией
        /// </summary>
        /// <param name="pageNumber">Номер страницы (начиная с 1)</param>
        /// <param name="pageSize">Размер страницы</param>
        /// <returns>Список заказов и общее количество</returns>
        Task<(IEnumerable<Order> Orders, int TotalCount)> GetAllAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Создать новый заказ
        /// </summary>
        /// <param name="order">Заказ для создания</param>
        /// <returns>Созданный заказ</returns>
        Task<Order> CreateAsync(Order order);

        /// <summary>
        /// Обновить существующий заказ
        /// </summary>
        /// <param name="order">Заказ для обновления</param>
        /// <returns>Обновленный заказ</returns>
        Task<Order> UpdateAsync(Order order);

        /// <summary>
        /// Удалить заказ по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор заказа</param>
        /// <returns>True, если удаление успешно</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// Проверить существование заказа по номеру
        /// </summary>
        /// <param name="orderNumber">Номер заказа</param>
        /// <returns>True, если заказ существует</returns>
        Task<bool> ExistsByOrderNumberAsync(string orderNumber);
    }
}
