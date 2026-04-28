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
    public class TicketRepository : ITicketRepository
    {
        private readonly CineTicketDbContext _context;

        public TicketRepository(CineTicketDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Ticket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Tickets.FindAsync(id);
            if (entity is null) return;
            _context.Tickets.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Ticket>> GetAllAsync()
        {
            return await _context.Tickets
                                 .Include(t => t.User)
                                 .Include(t => t.Showtime)
                                 .Include(t => t.Seat)
                                 .ToListAsync();
        }

        public async Task<Ticket?> GetByIdAsync(Guid id)
        {
            return await _context.Tickets
                                 .Include(t => t.User)
                                 .Include(t => t.Showtime)
                                 .Include(t => t.Seat)
                                 .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateAsync(Ticket ticket)
        {
            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();
        }
    }
}
