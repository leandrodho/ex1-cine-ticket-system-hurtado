using System;

namespace CineTicket.Application.DTOs
{
    public class TicketRequestDto
    {
        public Guid UserId { get; set; }
        public Guid ShowtimeId { get; set; }
        public Guid SeatId { get; set; }
        public decimal Price { get; set; }
    }
}
