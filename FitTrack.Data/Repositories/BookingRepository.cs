using FitTrack.Core.Entities;
using FitTrack.Core.Interfaces;
using FitTrack.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace FitTrack.Data.Repositories;

public class BookingRepository
    : Repository<Booking>, IBookingRepository
{
    public BookingRepository(FitTrackDbContext context)
        : base(context)
    {
    }

    public async Task<int> CountBookingsThisWeekAsync(int memberId)
    {
        var todayUtc = DateTime.UtcNow.Date;
        var startOfWeek = DateTime.SpecifyKind(todayUtc.AddDays(-(int)todayUtc.DayOfWeek), DateTimeKind.Utc);

        return await _context.Bookings
            .CountAsync(b =>
                b.MemberId == memberId &&
                b.BookingDate >= startOfWeek);
    }

    public async Task<IEnumerable<Booking>> GetBookingsForMemberAsync(int memberId)
    {
        return await _context.Bookings
            .Where(b => b.MemberId == memberId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsForClassAsync(int classId)
    {
        return await _context.Bookings
            .Where(b => b.FitnessClassId == classId)
            .ToListAsync();
    }
}