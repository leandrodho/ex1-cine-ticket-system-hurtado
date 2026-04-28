using System;

namespace CineTicket.Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public Guid ShowtimeId { get; set; }
        public Showtime? Showtime { get; set; }

        public Guid SeatId { get; set; }
        public Seat? Seat { get; set; }

        public decimal Price { get; set; }
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    }
}
