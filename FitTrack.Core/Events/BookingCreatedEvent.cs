namespace FitTrack.Core.Events;

public record BookingCreatedEvent(
    int BookingId,
    int MemberId,
    DateTime BookingDate
) : IDomainEvent;