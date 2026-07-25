using Microsoft.AspNetCore.Mvc;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.Enums;
using LinkBoxWebAPI.Extensions;

namespace LinkBoxWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected int CurrentUserId => User.GetUserId();
    protected string CurrentUserEmail => User.GetUserEmail();
    protected UserRole CurrentUserRole => User.GetUserRole();

    protected IActionResult OkResponse<T>(T data, string message = "Success")
    {
        return Ok(ApiResponse<T>.SuccessResponse(data, message));
    }

    protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data, string message = "Created successfully")
    {
        var response = ApiResponse<T>.SuccessResponse(data, message);
        return CreatedAtAction(actionName, routeValues, response);
    }

    protected IActionResult ErrorResponse(string message, int statusCode = 400, List<string>? errors = null)
    {
        return StatusCode(statusCode, ApiResponse<object>.ErrorResponse(message, errors));
    }
}
