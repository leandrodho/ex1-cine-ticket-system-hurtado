using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CineTicket.Application.DTOs;
using CineTicket.Domain.Entities;
using CineTicket.Domain.Interfaces;

namespace CineTicket.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IShowtimeRepository _showtimeRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly ITicketRepository _ticketRepository;
        private readonly IUserRepository _userRepository;

        public BookingService(
            IMovieRepository movieRepository,
            IShowtimeRepository showtimeRepository,
            ISeatRepository seatRepository,
            ITicketRepository ticketRepository,
            IUserRepository userRepository)
        {
            _movieRepository = movieRepository;
            _showtimeRepository = showtimeRepository;
            _seatRepository = seatRepository;
            _ticketRepository = ticketRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<MovieDto>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetAllAsync();
            return movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                Duration = m.Duration,
                ReleaseDate = m.ReleaseDate
            });
        }

        public async Task<IEnumerable<ShowtimeDto>> GetShowtimesByDateAsync(DateTime date)
        {
            var showtimes = await _showtimeRepository.GetByDateAsync(date);
            return showtimes.Select(s => new ShowtimeDto
            {
                Id = s.Id,
                MovieId = s.MovieId,
                MovieTitle = s.Movie?.Title,
                StartTime = s.StartTime,
                EndTime = s.EndTime
            });
        }

        public async Task<IEnumerable<SeatDto>> GetSeatsByShowtimeAsync(Guid showtimeId)
        {
            var seats = await _seatRepository.GetSeatsByShowtimeAsync(showtimeId);
            return seats.Select(s => new SeatDto
            {
                Id = s.Id,
                Row = s.Row,
                Number = s.Number,
                IsAvailable = s.IsAvailable
            });
        }

        public async Task<Ticket> PurchaseTicketAsync(TicketRequestDto request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user is null)
                throw new InvalidOperationException("Usuario no encontrado.");

            var showtime = await _showtimeRepository.GetByIdAsync(request.ShowtimeId);
            if (showtime is null)
                throw new InvalidOperationException("Función no encontrada.");

            var seat = await _seatRepository.GetByIdAsync(request.SeatId);
            if (seat is null)
                throw new InvalidOperationException("Asiento no encontrado.");

            if (!seat.IsAvailable)
                throw new InvalidOperationException("El asiento ya no está disponible.");

            // Marcar asiento como ocupado
            seat.IsAvailable = false;
            await _seatRepository.UpdateAsync(seat);

            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                ShowtimeId = request.ShowtimeId,
                SeatId = request.SeatId,
                Price = request.Price,
                PurchasedAt = DateTime.UtcNow
            };

            await _ticketRepository.AddAsync(ticket);

            return ticket;
        }
    }
}
