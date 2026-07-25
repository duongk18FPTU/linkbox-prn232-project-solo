using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LinkBox.DataAccess;
using LinkBox.BusinessObjects.DTOs.Common;

namespace LinkBoxWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly LinkBoxDbContext _dbContext;

    public HealthController(LinkBoxDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> CheckHealth()
    {
        bool canConnect = false;
        string dbStatus = "Unhealthy";

        try
        {
            canConnect = await _dbContext.Database.CanConnectAsync();
            if (canConnect)
            {
                dbStatus = "Healthy";
            }
        }
        catch (Exception ex)
        {
            dbStatus = $"Unhealthy: {ex.Message}";
        }

        var healthData = new
        {
            Status = canConnect ? "Healthy" : "Degraded",
            Database = dbStatus,
            ServerTime = DateTime.UtcNow
        };

        var response = ApiResponse<object>.SuccessResponse(healthData, "API Health Check Completed");
        return canConnect ? Ok(response) : StatusCode(503, response);
    }
}
