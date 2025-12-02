using HubBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Interfaces
{
    public interface IBookingRepository
    {
        Task AddAsync(Booking booking);
        Task UpdateAsync(Booking booking);
        Task<Booking> GetByIdAsync(int id);
        Task<IEnumerable<Booking>> GetBookingsForOfficeAsync(int officeId);
    }
}
