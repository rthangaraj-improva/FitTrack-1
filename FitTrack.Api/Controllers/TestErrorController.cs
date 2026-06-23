using System;
using Microsoft.AspNetCore.Mvc;

namespace FitTrack.Api.Controllers;

[ApiController]
[Route("api/test-error")]
public class TestErrorController : ControllerBase
{
    [HttpGet("error")]
    public IActionResult ThrowError()
    {
        // Deliberately trigger an unhandled exception for testing
        throw new NullReferenceException("Deliberate NullReferenceException for Day 7 error handling demo.");
    }
}
