using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Dto
{
    public class AvailabilityResponseDto
    {
        public int OfficeId { get; set; }
        public bool IsAvailable { get; set; }
        public List<DateTime> BookedDates { get; set; } = new List<DateTime>();
        //public List<DateTime> BlockedDates { get; set; } = new List<DateTime>();
    }
}
