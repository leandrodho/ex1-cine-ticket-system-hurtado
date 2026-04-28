using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CineTicket.Domain.Entities;
using CineTicket.Domain.Interfaces;
using CineTicket.Infrastructure.Persistence;

namespace CineTicket.Infrastructure.Repositories
{
    public class SeatRepository : ISeatRepository
    {
        private readonly CineTicketDbContext _context;

        public SeatRepository(CineTicketDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Seat seat)
        {
            await _context.Seats.AddAsync(seat);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Seats.FindAsync(id);
            if (entity is null) return;
            _context.Seats.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Seat>> GetAllAsync()
        {
            return await _context.Seats
                                 .Include(s => s.Showtime)
                                 .ToListAsync();
        }

        public async Task<Seat?> GetByIdAsync(Guid id)
        {
            return await _context.Seats
                                 .Include(s => s.Showtime)
                                 .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Seat>> GetSeatsByShowtimeAsync(Guid showtimeId)
        {
            return await _context.Seats
                                 .Where(s => s.ShowtimeId == showtimeId)
                                 .ToListAsync();
        }

        public async Task UpdateAsync(Seat seat)
        {
            _context.Seats.Update(seat);
            await _context.SaveChangesAsync();
        }
    }
}
