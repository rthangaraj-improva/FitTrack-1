namespace FitTrack.Core.Entities;


public class BookingRule {
    public int Id { get; set; }

    public int MaxBookingsPerWeek { get; set; }

    public int CancellationHoursLimit { get; set; }
}