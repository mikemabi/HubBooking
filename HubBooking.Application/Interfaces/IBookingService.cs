using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HubBooking.Application.Dto;


namespace HubBooking.Application.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBooking(BookingRequestDto request);
        Task<bool> CancelBooking(int id);

        Task<AvailabilityResponseDto> CheckAvailability(AvailabilityRequestDto request);

        //Task CreateBlock(BlockRequestDto request);
    }
}
