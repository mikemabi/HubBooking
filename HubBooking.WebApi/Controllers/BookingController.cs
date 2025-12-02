using HubBooking.Application.Dto;
using HubBooking.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HubBooking.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookingRequestDto dto)
        {
            var result = await _bookingService.CreateBooking(dto);
            return Ok(result);
        }

        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var success = await _bookingService.CancelBooking(id);
            return success ? Ok() : NotFound();
        }

        [HttpPost("availability")]
        public async Task<IActionResult> CheckAvailability(AvailabilityRequestDto dto)
        {
            return Ok(await _bookingService.CheckAvailability(dto));
        }
    }
}
