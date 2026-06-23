using Microsoft.EntityFrameworkCore;
using FitTrack.Data.Context;
using FitTrack.Core.Entities;
using System;
using System.Linq;

namespace FitTrack.Tests;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void SeedData()
    {
        var optionsBuilder = new DbContextOptionsBuilder<FitTrackDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=FitTrack;Username=postgres;Password=ragul@2004");

        using var context = new FitTrackDbContext(optionsBuilder.Options);

        // 1. Add BookingRule if none exists
        if (!context.BookingRules.Any())
        {
            context.BookingRules.Add(new BookingRule
            {
                MaxBookingsPerWeek = 5,
                CancellationHoursLimit = 2
            });
        }

        // 2. Add FitnessClass if none exists
        if (!context.FitnessClasses.Any())
        {
            context.FitnessClasses.Add(new FitnessClass
            {
                Name = "Spinning",
                IntructorName = "John Doe",
                StartTime = DateTime.UtcNow.AddDays(1),
                Capacity = 10
            });
        }

        context.SaveChanges();
    }
}
