using HubBooking.Core.Entities.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Core.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public int OfficeId { get; set; }
        public int UserId { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public Office Office { get; set; }
        public User User { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
