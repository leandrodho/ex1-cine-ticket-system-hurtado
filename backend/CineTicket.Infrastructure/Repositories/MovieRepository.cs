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
    public class MovieRepository : IMovieRepository
    {
        private readonly CineTicketDbContext _context;

        public MovieRepository(CineTicketDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Movie movie)
        {
            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Movies.FindAsync(id);
            if (entity is null) return;
            _context.Movies.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies
                                 .Include(m => m.Showtimes)
                                 .ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(Guid id)
        {
            return await _context.Movies
                                 .Include(m => m.Showtimes)
                                 .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task UpdateAsync(Movie movie)
        {
            _context.Movies.Update(movie);
            await _context.SaveChangesAsync();
        }
    }
}
