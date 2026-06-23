namespace FitTrack.Core.Entities;

public class Member
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string HashPassword { get; set; } = string.Empty;

    public int WeeklyBookingCount { get; set; }

    public bool IsAtOrNearLimit { get; set; }
}