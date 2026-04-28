using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTicket.Domain.Entities;

namespace CineTicket.Domain.Interfaces
{
    public interface ITicketRepository
    {
        Task<Ticket?> GetByIdAsync(Guid id);
        Task<IEnumerable<Ticket>> GetAllAsync();
        Task AddAsync(Ticket ticket);
        Task UpdateAsync(Ticket ticket);
        Task DeleteAsync(Guid id);
    }
}
