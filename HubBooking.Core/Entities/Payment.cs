using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Core.Entities
{

    namespace Core.Entities
    {
        public class Payment
        {
            public int Id { get; set; }
            public int BookingId { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; }
            public string PaymentMethod { get; set; }
            public string TransactionRef { get; set; }
            public DateTime ProcessedAt { get; set; }
            public Booking Booking { get; set; }
        }
    }
}
