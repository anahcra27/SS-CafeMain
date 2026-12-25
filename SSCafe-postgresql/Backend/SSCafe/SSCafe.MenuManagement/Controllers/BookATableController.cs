
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookATableController : ControllerBase
    {
        private readonly BookATableService _bookATableService;

        public BookATableController(BookATableService bookATableService)
        {
            _bookATableService = bookATableService;
        }

        [HttpPost]
        public async Task<IActionResult> AddBooking(
            [FromBody] BookATableDto bookingDto)
        {
            if (bookingDto == null)
                return BadRequest("Booking details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _bookATableService.AddBookingAsync(bookingDto);

            return Ok(new
            {
                message = "Booking added successfully."
            });
        }
    }
}
