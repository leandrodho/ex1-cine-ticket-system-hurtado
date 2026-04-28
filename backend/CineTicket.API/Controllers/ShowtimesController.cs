using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CineTicket.Application.Services;

namespace CineTicket.API.Controllers
{
    [ApiController]
    [Route("api/showtimes")]
    public class ShowtimesController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public ShowtimesController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] DateTime? date)
        {
            var target = date ?? DateTime.UtcNow.Date;
            var showtimes = await _bookingService.GetShowtimesByDateAsync(target);
            return Ok(showtimes);
        }

        [HttpGet("{id:guid}/seats")]
        public async Task<IActionResult> GetSeats([FromRoute] Guid id)
        {
            var seats = await _bookingService.GetSeatsByShowtimeAsync(id);
            return Ok(seats);
        }
    }
}
