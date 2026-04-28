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
    public class ShowtimeRepository : IShowtimeRepository
    {
        private readonly CineTicketDbContext _context;

        public ShowtimeRepository(CineTicketDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Showtime showtime)
        {
            await _context.Showtimes.AddAsync(showtime);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Showtimes.FindAsync(id);
            if (entity is null) return;
            _context.Showtimes.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Showtime>> GetAllAsync()
        {
            return await _context.Showtimes
                                 .Include(s => s.Movie)
                                 .Include(s => s.Seats)
                                 .ToListAsync();
        }

        public async Task<Showtime?> GetByIdAsync(Guid id)
        {
            return await _context.Showtimes
                                 .Include(s => s.Movie)
                                 .Include(s => s.Seats)
                                 .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Showtime>> GetByDateAsync(DateTime date)
        {
            var targetDate = date.Date;
            return await _context.Showtimes
                                 .Include(s => s.Movie)
                                 .Where(s => EF.Functions.DateDiffDay(s.StartTime, targetDate) == 0 || s.StartTime.Date == targetDate)
                                 .ToListAsync();
        }

        public async Task UpdateAsync(Showtime showtime)
        {
            _context.Showtimes.Update(showtime);
            await _context.SaveChangesAsync();
        }
    }
}
