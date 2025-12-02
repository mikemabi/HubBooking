using HubBooking.Application.Interfaces;
using HubBooking.Core.Entities;
using HubBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace HubBooking.Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly MyDBContext _context;

        public BookingRepository(MyDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<Booking> GetByIdAsync(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsForOfficeAsync(int officeId)
        {
            return await _context.Bookings
                .AsNoTracking()
                .Where(b => b.OfficeId == officeId)
                .ToListAsync();
        }
    }
}
