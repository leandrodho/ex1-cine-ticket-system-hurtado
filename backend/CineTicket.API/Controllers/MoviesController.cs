using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CineTicket.Application.Services;

namespace CineTicket.API.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public MoviesController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var movies = await _bookingService.GetMoviesAsync();
            return Ok(movies);
        }
    }
}
