
namespace Demo.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class ReportsController(ReportService reports) : ControllerBase
{
    [HttpGet("monthly")]
    public async Task<ActionResult<IReadOnlyList<MonthlyCategoryReportItem>>> GetMonthly([FromQuery] int year, CancellationToken ct) =>
        Ok(await reports.GetMonthlyAsync(User.GetUserId(), year, ct));
}
