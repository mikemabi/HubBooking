using HubBooking.Application.Interfaces;
using HubBooking.Core.Entities;
using HubBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace HubBooking.Infrastructure.Repositories
{
    public class OfficeRepository : IOfficeRepository
    {
        private readonly MyDBContext _context;

        public OfficeRepository(MyDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Office>> GetAllAsync()
        {
            return await _context.Offices.AsNoTracking().ToListAsync();
        }

        public async Task<Office> GetByIdAsync(int id)
        {
            return await _context.Offices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
