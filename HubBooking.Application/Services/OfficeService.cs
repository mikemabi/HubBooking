using HubBooking.Application.Interfaces;
using HubBooking.Application.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HubBooking.Application.Services
{
    public class OfficeService : IOfficeService
    {
        private readonly IOfficeRepository _officeRepository;

        public OfficeService(IOfficeRepository officeRepository)
        {
            _officeRepository = officeRepository;
        }

        public async Task<IEnumerable<OfficeDto>> GetAllOffices()
        {
            var offices = await _officeRepository.GetAllAsync();

            return offices.Select(o => new OfficeDto
            {
                Id = o.Id,
                Name = o.Name,
                Location = o.Location,
                Capacity = o.Capacity
            });
        }

        public async Task<OfficeDto> GetOfficeById(int id)
        {
            var office = await _officeRepository.GetByIdAsync(id);

            if (office == null)
                return null;

            return new OfficeDto
            {
                Id = office.Id,
                Name = office.Name,
                Location = office.Location,
                Capacity = office.Capacity
            };
        }
    }
}
