using System;
using System.Linq;
using System.Threading.Tasks;
using FitTrack.Core.Entities;
using FitTrack.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitTrack.Api.Jobs;

public class WeeklyBookingResetsJob
{
    private readonly FitTrackDbContext _context;
    private readonly ILogger<WeeklyBookingResetsJob> _logger;

    public WeeklyBookingResetsJob(FitTrackDbContext context, ILogger<WeeklyBookingResetsJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        _logger.LogInformation("Starting WeeklyBookingResetsJob execution...");

        // 1. Retrieve the active booking rule to determine the limit
        var activeRule = await _context.BookingRules.FirstOrDefaultAsync();
        int maxBookings = activeRule?.MaxBookingsPerWeek ?? 5; // Default to 5 if no rule exists

        // 2. Fetch all members
        var members = await _context.Members.ToListAsync();

        var todayUtc = DateTime.UtcNow.Date;
        // Start of week (Sunday)
        var startOfWeek = DateTime.SpecifyKind(todayUtc.AddDays(-(int)todayUtc.DayOfWeek), DateTimeKind.Utc);

        foreach (var member in members)
        {
            // 3. Count active (non-cancelled) bookings this week
            int weeklyBookings = await _context.Bookings
                .CountAsync(b => b.MemberId == member.Id && b.BookingDate >= startOfWeek && b.Status != "Cancelled");

            // 4. Update the weekly booking count property
            member.WeeklyBookingCount = weeklyBookings;

            // 5. Flag the member if they are at or near their cap
            // "at or near" -> count is equal to or greater than cap - 1
            if (weeklyBookings >= maxBookings - 1)
            {
                member.IsAtOrNearLimit = true;
                _logger.LogInformation("Member ID {MemberId} is at or near the booking limit (Cap: {Cap}, Booked: {Booked}). Flagged.",
                    member.Id, maxBookings, weeklyBookings);
            }
            else
            {
                member.IsAtOrNearLimit = false;
            }
        }

        // Save progress to database so that flags and computed counts are recorded first
        await _context.SaveChangesAsync();

        // 6. Reset all members' weekly booking counter to 0 for the upcoming period
        foreach (var member in members)
        {
            member.WeeklyBookingCount = 0;
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("WeeklyBookingResetsJob completed. Resets processed for {Count} members.", members.Count);
    }
}
