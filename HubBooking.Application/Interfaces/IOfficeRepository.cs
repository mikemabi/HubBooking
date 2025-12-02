using HubBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Interfaces
{
    public interface IOfficeRepository
    {
        Task<IEnumerable<Office>> GetAllAsync();
        Task<Office> GetByIdAsync(int id);
    }
}
