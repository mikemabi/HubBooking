using HubBooking.Application.Interfaces;
using HubBooking.WebApi.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace HubBooking.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeService _officeService;
        private readonly IHubContext<OfficeHub> _hubContext;

        public OfficeController(IOfficeService officeService, IHubContext<OfficeHub> hubContext)
        {
            _officeService = officeService;
            _hubContext = hubContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var offices = await _officeService.GetAllOffices();
            return Ok(offices);
        }

        [HttpPost("notify")]
        public async Task<IActionResult> NotifyChange()
        {
            await _hubContext.Clients.All.SendAsync("OfficeUpdated", "Office list changed");
            return Ok();
        }
    }
}
 