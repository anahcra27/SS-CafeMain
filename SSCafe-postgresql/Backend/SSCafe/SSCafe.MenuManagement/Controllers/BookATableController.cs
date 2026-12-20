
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
        // POST: api/BookATable
        [HttpPost]
        public IActionResult AddBooking([FromBody] BookATableDto bookingDto)
        {
            if (bookingDto == null)
                return BadRequest("Booking details are required.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            _bookATableService.AddBooking(bookingDto);
            return Ok(new
            {
                message = "Booking added successfully."
            });
        }
    }
}
