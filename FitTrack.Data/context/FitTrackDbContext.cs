using Microsoft.EntityFrameworkCore;
using FitTrack.Core.Entities;

namespace FitTrack.Data.Context;

public class FitTrackDbContext : DbContext
{
    public FitTrackDbContext(
        DbContextOptions<FitTrackDbContext> options)
        : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<FitnessClass> FitnessClasses => Set<FitnessClass>();

    public DbSet<BookingRule> BookingRules => Set<BookingRule>();
}