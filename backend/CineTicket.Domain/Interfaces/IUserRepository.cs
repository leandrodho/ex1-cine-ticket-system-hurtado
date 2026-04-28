using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTicket.Domain.Entities;

namespace CineTicket.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<IEnumerable<User>> GetAllAsync();
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(Guid id);
    }
}
