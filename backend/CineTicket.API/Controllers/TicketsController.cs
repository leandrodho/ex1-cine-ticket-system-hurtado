using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CineTicket.Application.Services;
using CineTicket.Application.DTOs;

namespace CineTicket.API.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public TicketsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost("purchase")]
        public async Task<IActionResult> Purchase([FromBody] TicketRequestDto request)
        {
            var ticket = await _bookingService.PurchaseTicketAsync(request);
            return Ok(ticket);
        }
    }
}
