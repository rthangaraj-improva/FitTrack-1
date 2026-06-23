using FitTrack.Core.Entities;

namespace FitTrack.Core.Interfaces;


public interface IBookingRepository:IRepository<Booking>{
    Task<int> CountBookingsThisWeekAsync(int memberId);

    Task<IEnumerable<Booking>> GetBookingsForMemberAsync(int memberId);

    Task<IEnumerable<Booking>> GetBookingsForClassAsync(int classId);
   
}