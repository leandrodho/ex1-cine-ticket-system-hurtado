using System;
using System.Collections.Generic;

namespace CineTicket.Domain.Entities
{
    public class Showtime
    {
        public Guid Id { get; set; }

        public Guid MovieId { get; set; }
        public Movie? Movie { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
