using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Services
{
    public class PricingService
    {
        public decimal CalculateAmount(DateTime start, DateTime end)
        {
            var hours = (decimal)(end - start).TotalHours;
            return hours * 1000m; // Example: N1000 per hour
        }
    }
}
