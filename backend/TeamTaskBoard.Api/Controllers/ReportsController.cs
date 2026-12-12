using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTaskBoard.Api.Extensions;
using TeamTaskBoard.Api.Interfaces;

namespace TeamTaskBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // GET: api/reports/overdue-by-user
    [HttpGet("overdue-by-user")]
    public async Task<IActionResult> GetOverdueByUser()
    {
        var firebaseUid = User.GetFirebaseUid();
        if (string.IsNullOrEmpty(firebaseUid))
        {
            return Unauthorized(new { error = "Invalid token: missing user ID." });
        }

        var report = await _reportService.GetOverdueByUserAsync(firebaseUid);

        return Ok(report);
    }
}
