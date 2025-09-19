using F1Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace F1Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LapTimesController : ControllerBase
{
    private readonly OpenF1Service _openF1Service;

    public LapTimesController(OpenF1Service openF1Service)
    {
        _openF1Service = openF1Service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LapTimeDto>>> GetLapTimes()
    {
        var lapTimes = await _openF1Service.GetLatestLapTimesAsync();
        return Ok(lapTimes);
    }
}