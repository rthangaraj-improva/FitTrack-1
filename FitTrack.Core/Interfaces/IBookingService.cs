using FitTrack.Core.Entities;

namespace FitTrack.Core.Interfaces;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(int memberId, int classId);
    Task<IEnumerable<Booking>> GetMemberBookingsAsync(int memberId);
    Task CancelBookingAsync(int bookingId);
}
