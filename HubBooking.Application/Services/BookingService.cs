using HubBooking.Application.Dto;
using HubBooking.Application.Interfaces;
using HubBooking.Core.Entities;

namespace HubBooking.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IAvailabilityService _availabilityService;
        private readonly IPricingService _pricingService;
        private readonly INotificationService _notificationService;
        private readonly IUserContext _userContext;

        public BookingService(
            IBookingRepository bookingRepository,
            IAvailabilityService availabilityService,
            IPricingService pricingService,
            INotificationService notificationService,
            IUserContext userContext)
        {
            _bookingRepository = bookingRepository;
            _availabilityService = availabilityService;
            _pricingService = pricingService;
            _notificationService = notificationService;
            _userContext = userContext;
        }


        public async Task<BookingResponseDto> CreateBooking(BookingRequestDto request)
        {
            // 1. Call availability service
            bool isFree = await _availabilityService.IsSlotAvailable(
                request.OfficeId, request.StartDateTime, request.EndDateTime);

            if (!isFree)
                throw new InvalidOperationException("Slot not available");

            // 2. Price calculation via PricingService
            decimal amount = _pricingService.CalculateAmount(
                request.StartDateTime,
                request.EndDateTime);

            // 3. Build domain entity
            var booking = new Booking
            {
                OfficeId = request.OfficeId,
                UserId = _userContext.GetUserId(),
                StartDateTime = request.StartDateTime,
                EndDateTime = request.EndDateTime,
                Status = "Pending",
                TotalAmount = amount
            };

            // 4. Persist booking
            await _bookingRepository.AddAsync(booking);

            // 5. Notify clients
            await _notificationService.NotifyOfficeAsync(
                request.OfficeId,
                "UpdateAvailability",
                "New booking created");

            // 6. Return DTO
            return new BookingResponseDto
            {
                Id = booking.Id,
                OfficeId = booking.OfficeId,
                UserId = booking.UserId,
                StartDateTime = booking.StartDateTime,
                EndDateTime = booking.EndDateTime,
                Status = booking.Status,
                TotalAmount = booking.TotalAmount
            };
        }

        public async Task<bool> CancelBooking(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null || booking.Status == "Cancelled")
                return false;

            booking.Status = "Cancelled";
            await _bookingRepository.UpdateAsync(booking);

            await _notificationService.NotifyOfficeAsync(
                booking.OfficeId,
                "UpdateAvailability",
                "Booking cancelled");

            return true;
        }

        public async Task<AvailabilityResponseDto> CheckAvailability(AvailabilityQueryDto request)
        {
            bool available = await _availabilityService.IsSlotAvailable(
                request.OfficeId,
                request.StartDateTime,
                request.EndDateTime);

            return new AvailabilityResponseDto
            {
                OfficeId = request.OfficeId,
                IsAvailable = available
            };
        }
    }
}



