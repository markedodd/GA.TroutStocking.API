using GA.TroutStocking.Application;
using GA.TroutStocking.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GA.TroutStocking.Api.Controllers;

[ApiController]
[Route("api/weeklytroutstocking")]
public sealed class WeeklyTroutStockingController(
    IWeeklyTroutStockingService service,
    ILogger<WeeklyTroutStockingController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WeeklyTroutStockingDto>>> GetAll(CancellationToken cancellationToken)
    {
        logger.LogInformation("Endpoint GET /api/weeklytroutstocking called");
        var results = await service.GetAllAsync(cancellationToken);
        logger.LogInformation("Endpoint GetAll returned {Count} records", results.Count);
        return Ok(results);
    }

    [HttpGet("latest-report")]
    public async Task<ActionResult<IReadOnlyList<WeeklyTroutStockingDto>>> GetLatestReport(CancellationToken cancellationToken)
    {
        logger.LogInformation("Endpoint GET /api/weeklytroutstocking/latest-report called");
        var results = await service.GetLatestReportAsync(cancellationToken);
        logger.LogInformation("Endpoint GetLatestReport returned {Count} records", results.Count);
        return Ok(results);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<WeeklyTroutStockingDto>>> Search(
        [FromQuery] string? date,
        [FromQuery] string? waterBody,
        [FromQuery] string? county,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Endpoint GET /api/weeklytroutstocking/search called with date={Date}, waterBody={WaterBody}, county={County}",
            date,
            waterBody,
            county);

        DateOnly? parsedDate = null;
        if (!string.IsNullOrWhiteSpace(date))
        {
            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var d))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid date format.",
                    Detail = "The 'date' query parameter must be in YYYY-MM-DD format.",
                    Instance = HttpContext.Request.Path,
                });
            }

            parsedDate = d;
        }

        var query = new WeeklyTroutStockingQuery
        {
            Date = parsedDate,
            County = county,
            WaterBody = waterBody,
        };

        var results = await service.SearchAsync(query, cancellationToken);
        logger.LogInformation("Endpoint Search returned {Count} records", results.Count);
        return Ok(results);
    }

    [HttpGet("dates")]
    public async Task<ActionResult<IReadOnlyList<DateOnly>>> GetDates(CancellationToken cancellationToken)
    {
        logger.LogInformation("Endpoint GET /api/weeklytroutstocking/dates called");
        var results = await service.GetDistinctDatesAsync(cancellationToken);
        logger.LogInformation("Endpoint GetDates returned {Count} items", results.Count);
        return Ok(results);
    }

    [HttpGet("counties")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCounties(CancellationToken cancellationToken)
    {
        logger.LogInformation("Endpoint GET /api/weeklytroutstocking/counties called");
        var results = await service.GetDistinctCountiesAsync(cancellationToken);
        logger.LogInformation("Endpoint GetCounties returned {Count} items", results.Count);
        return Ok(results);
    }

    [HttpGet("waterbodies")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetWaterBodies(CancellationToken cancellationToken)
    {
        logger.LogInformation("Endpoint GET /api/weeklytroutstocking/waterbodies called");
        var results = await service.GetDistinctWaterBodiesAsync(cancellationToken);
        logger.LogInformation("Endpoint GetWaterBodies returned {Count} items", results.Count);
        return Ok(results);
    }
}