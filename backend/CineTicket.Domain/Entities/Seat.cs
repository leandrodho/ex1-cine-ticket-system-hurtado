using System;

namespace CineTicket.Domain.Entities
{
    public class Seat
    {
        public Guid Id { get; set; }

        public string Row { get; set; } = string.Empty;
        public int Number { get; set; }

        public Guid ShowtimeId { get; set; }
        public Showtime? Showtime { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
