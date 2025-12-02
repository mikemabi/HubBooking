using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HubBooking.Application.Dto;


namespace HubBooking.Application.Interfaces
{
    public interface IOfficeService
    {
        Task<IEnumerable<OfficeDto>> GetAllOffices();
        Task<OfficeDto> GetOfficeById(int id);
    }
}
