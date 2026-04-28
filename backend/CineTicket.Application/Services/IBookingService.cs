using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CineTicket.Application.DTOs;
using CineTicket.Domain.Entities;

namespace CineTicket.Application.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<MovieDto>> GetMoviesAsync();
        Task<IEnumerable<ShowtimeDto>> GetShowtimesByDateAsync(DateTime date);
        Task<IEnumerable<SeatDto>> GetSeatsByShowtimeAsync(Guid showtimeId);

        // Realiza la compra: valida disponibilidad, marca asiento y crea ticket
        Task<Ticket> PurchaseTicketAsync(TicketRequestDto request);
    }
}
