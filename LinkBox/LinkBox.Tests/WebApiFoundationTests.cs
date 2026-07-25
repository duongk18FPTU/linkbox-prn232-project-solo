using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Services.Exceptions;
using LinkBoxWebAPI.Extensions;
using Xunit;

namespace LinkBox.Tests;

public class WebApiFoundationTests
{
    [Fact]
    public void ApiResponse_SuccessResponse_FormatsCorrectly()
    {
        var response = ApiResponse<string>.SuccessResponse("test data", "Operation succeeded");

        Assert.True(response.Success);
        Assert.Equal("Operation succeeded", response.Message);
        Assert.Equal("test data", response.Data);
        Assert.Null(response.Errors);
    }

    [Fact]
    public void ApiResponse_ErrorResponse_FormatsCorrectly()
    {
        var errors = new List<string> { "Error 1", "Error 2" };
        var response = ApiResponse<object>.ErrorResponse("Validation failed", errors);

        Assert.False(response.Success);
        Assert.Equal("Validation failed", response.Message);
        Assert.Null(response.Data);
        Assert.Equal(2, response.Errors?.Count);
    }

    [Fact]
    public void PagedResponse_CalculatesPagesAndFlagsCorrectly()
    {
        var items = new List<int> { 1, 2, 3, 4, 5 };
        var paged = new PagedResponse<int>(items, 25, 2, 5);

        Assert.Equal(5, paged.TotalPages);
        Assert.True(paged.HasPreviousPage);
        Assert.True(paged.HasNextPage);
        Assert.Equal(5, paged.Items.Count);
    }

    [Fact]
    public void PaginationFilter_EnforcesBounds()
    {
        var filter = new PaginationFilter
        {
            PageIndex = -5,
            PageSize = 500
        };

        Assert.Equal(1, filter.PageIndex);
        Assert.Equal(100, filter.PageSize);
    }

    [Fact]
    public void ClaimsPrincipalExtensions_ExtractsUserIdAndRole()
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "42"),
            new Claim(ClaimTypes.Email, "test@linkbox.com"),
            new Claim(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        Assert.Equal(42, user.GetUserId());
        Assert.Equal("test@linkbox.com", user.GetUserEmail());
        Assert.Equal(UserRole.Admin, user.GetUserRole());
    }

    [Fact]
    public void ClaimsPrincipalExtensions_Unauthenticated_ThrowsUnauthorizedException()
    {
        var unauthPrincipal = new ClaimsPrincipal();

        Assert.Throws<UnauthorizedException>(() => unauthPrincipal.GetUserId());
    }
}
