using FitTrack.Core.Entities;
using FitTrack.Core.Events;
using FitTrack.Core.Interfaces;

namespace FitTrack.Core.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRepository<FitnessClass> _classRepository;
    private readonly IRepository<BookingRule> _ruleRepository;
    private readonly IDomainEventPublisher _eventPublisher;

    public BookingService(
        IBookingRepository bookingRepository,
        IRepository<FitnessClass> classRepository,
        IRepository<BookingRule> ruleRepository,
        IDomainEventPublisher eventPublisher)
    {
        _bookingRepository = bookingRepository;
        _classRepository = classRepository;
        _ruleRepository = ruleRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<Booking> CreateBookingAsync(int memberId, int classId)
    {
        var fitnessClass = await _classRepository.GetByIdAsync(classId);
        if (fitnessClass == null)
        {
            throw new KeyNotFoundException("Fitness class not found.");
        }

        var currentBookings = await _bookingRepository.GetBookingsForClassAsync(classId);
        if (currentBookings.Count() >= fitnessClass.Capacity)
        {
            throw new InvalidOperationException("Class capacity has been reached.");
        }

        var rules = await _ruleRepository.GetAllAsync();
        var activeRule = rules.FirstOrDefault();
        if (activeRule != null)
        {
            int weeklyBookings = await _bookingRepository.CountBookingsThisWeekAsync(memberId);
            if (weeklyBookings >= activeRule.MaxBookingsPerWeek)
            {
                throw new InvalidOperationException($"Weekly booking quota limit of {activeRule.MaxBookingsPerWeek} reached.");
            }
        }

        var booking = new Booking
        {
            MemberId = memberId,
            FitnessClassId = classId,
            BookingDate = DateTime.UtcNow,
            Status = "Booked"
        };

        await _bookingRepository.AddAsync(booking);

        var domainEvent = new BookingCreatedEvent(booking.Id, memberId, booking.BookingDate);
        await _eventPublisher.PublishAsync(domainEvent);

        return booking;
    }

    public async Task<IEnumerable<Booking>> GetMemberBookingsAsync(int memberId)
    {
        return await _bookingRepository.GetBookingsForMemberAsync(memberId);
    }

    public async Task CancelBookingAsync(int bookingId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            throw new KeyNotFoundException("Booking not found.");
        }

        var rules = await _ruleRepository.GetAllAsync();
        var activeRule = rules.FirstOrDefault();
        if (activeRule != null)
        {
            var fitnessClass = await _classRepository.GetByIdAsync(booking.FitnessClassId);
            if (fitnessClass != null)
            {
                var timeDifference = fitnessClass.StartTime - DateTime.UtcNow;
                if (timeDifference.TotalHours < activeRule.CancellationHoursLimit)
                {
                    throw new InvalidOperationException($"Cannot cancel within {activeRule.CancellationHoursLimit} hours of the start time.");
                }
            }
        }

        booking.Status = "Cancelled";
        await _bookingRepository.UpdateAsync(booking);
    }
}
