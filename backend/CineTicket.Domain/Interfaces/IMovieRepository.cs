using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTicket.Domain.Entities;

namespace CineTicket.Domain.Interfaces
{
    public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(Guid id);
        Task<IEnumerable<Movie>> GetAllAsync();
        Task AddAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(Guid id);
    }
}
