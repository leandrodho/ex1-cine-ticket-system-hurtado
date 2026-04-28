using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTicket.Domain.Entities;

namespace CineTicket.Domain.Interfaces
{
    public interface ISeatRepository
    {
        Task<Seat?> GetByIdAsync(Guid id);
        Task<IEnumerable<Seat>> GetAllAsync();
        Task AddAsync(Seat seat);
        Task UpdateAsync(Seat seat);
        Task DeleteAsync(Guid id);

        // Obtener asientos de una función específica
        Task<IEnumerable<Seat>> GetSeatsByShowtimeAsync(Guid showtimeId);
    }
}
