using Microsoft.EntityFrameworkCore;
using Orders.Domain.Entities;
using Orders.Domain.Interfaces;
using Orders.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Orders.Infrastructure.Repositories
{
    /// <summary>
    /// Реализация репозитория для работы с заказами
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Конструктор репозитория
        /// </summary>
        /// <param name="context">Контекст базы данных</param>
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<(IEnumerable<Order> Orders, int TotalCount)> GetAllAsync(int pageNumber, int pageSize)
        {
            var query = _context.Orders.OrderByDescending(o => o.CreatedAt);
            
            var totalCount = await query.CountAsync();
            
            var orders = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (orders, totalCount);
        }

        /// <inheritdoc/>
        public async Task<Order> CreateAsync(Order order)
        {
            order.Id = Guid.NewGuid();
            order.CreatedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }

        /// <inheritdoc/>
        public async Task<Order> UpdateAsync(Order order)
        {
            order.UpdatedAt = DateTime.UtcNow;
            
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            return order;
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsByOrderNumberAsync(string orderNumber)
        {
            return await _context.Orders
                .AnyAsync(o => o.OrderNumber == orderNumber);
        }
    }
}
