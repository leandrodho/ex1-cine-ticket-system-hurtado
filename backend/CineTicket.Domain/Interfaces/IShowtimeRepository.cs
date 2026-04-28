using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTicket.Domain.Entities;

namespace CineTicket.Domain.Interfaces
{
    public interface IShowtimeRepository
    {
        Task<Showtime?> GetByIdAsync(Guid id);
        Task<IEnumerable<Showtime>> GetAllAsync();
        Task AddAsync(Showtime showtime);
        Task UpdateAsync(Showtime showtime);
        Task DeleteAsync(Guid id);

        // Obtener funciones filtradas por fecha (fecha completa, sin horario)
        Task<IEnumerable<Showtime>> GetByDateAsync(DateTime date);
    }
}
