using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Domain.Entities;

namespace MyApp.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(Guid id);
        Task<IEnumerable<Order>> GetAllAsync();
        Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId);
        Task CreateAsync(Order order);
        Task UpdateStatusAsync(Guid id, OrderStatus status);
        Task DeleteAsync(Guid id);
    }
}
