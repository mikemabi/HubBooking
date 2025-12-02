using HubBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Services
{
    public class AvailabilityService
    {
        public bool IsSlotAvailable(IEnumerable<Booking> bookings, DateTime start, DateTime end)
        {
            return !bookings.Any(b =>
                b.Status != "Cancelled" &&
                b.StartDateTime < end &&
                b.EndDateTime > start
            );
        }
    }
}
