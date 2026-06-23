using System.Security.Claims;
using FitTrack.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int memberId))
        {
            return Unauthorized(new { Message = "Invalid user identity token." });
        }

        try
        {
            var booking = await _bookingService.CreateBookingAsync(memberId, request.FitnessClassId);
            return Ok(booking);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet("my-bookings")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int memberId))
        {
            return Unauthorized(new { Message = "Invalid user identity token." });
        }

        var bookings = await _bookingService.GetMemberBookingsAsync(memberId);
        return Ok(bookings);
    }
}

public class CreateBookingRequest
{
    public int FitnessClassId { get; set; }
}
