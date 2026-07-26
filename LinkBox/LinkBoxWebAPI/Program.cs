using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using LinkBox.DataAccess;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories.Interfaces;
using LinkBox.Repositories.Implementations;
using LinkBox.Services.Interfaces;
using LinkBox.Services.Implementations;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBoxWebAPI.Authentication;
using LinkBoxWebAPI.Middleware;
using LinkBoxWebAPI.Security;

var builder = WebApplication.CreateBuilder(args);

// DB Context Setup
builder.Services.AddDbContext<LinkBoxDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI for DAOs
builder.Services.AddScoped<UserDAO>();
builder.Services.AddScoped<LinkDAO>();
builder.Services.AddScoped<CategoryDAO>();
builder.Services.AddScoped<TagDAO>();
builder.Services.AddScoped<LikeDAO>();
builder.Services.AddScoped<SharedBoxDAO>();
builder.Services.AddScoped<DashboardDAO>();

// DI for Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILinkRepository, LinkRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ILikeRepository, LikeRepository>();
builder.Services.AddScoped<ISharedBoxRepository, SharedBoxRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

// DI for Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILinkService, LinkService>();
builder.Services.AddScoped<IDiscoverService, DiscoverService>();
builder.Services.AddScoped<IEmbedService, EmbedService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<ISharedBoxService, SharedBoxService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IBookmarkletService, BookmarkletService>();
builder.Services.AddHttpClient<IGoogleIdentityVerifier, GoogleIdentityVerifier>(
    client =>
    {
        client.BaseAddress = new Uri("https://openidconnect.googleapis.com/");
        client.Timeout = TimeSpan.FromSeconds(10);
    });
builder.Services.AddSingleton(TimeProvider.System);

// CORS Setup for Razor Pages Client
builder.Services.AddCors(options =>
{
    options.AddPolicy("LinkBoxCorsPolicy", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>()
            ?? Array.Empty<string>();

        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    });
});

// JWT Authentication Setup
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = jwtSettings["Key"];
if (string.IsNullOrWhiteSpace(key)
    || Encoding.UTF8.GetByteCount(key) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key must be supplied by user secrets or an environment variable and contain at least 32 bytes.");
}

var issuer = jwtSettings["Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");
var audience = jwtSettings["Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience is not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        var retryAfter = context.Lease.TryGetMetadata(
            MetadataName.RetryAfter,
            out var retryAfterValue)
            ? retryAfterValue
            : TimeSpan.FromMinutes(1);
        var retryAfterSeconds = Math.Max(
            1,
            (int)Math.Ceiling(retryAfter.TotalSeconds));

        context.HttpContext.Response.Headers["Retry-After"] =
            retryAfterSeconds.ToString();
        context.HttpContext.Response.ContentType = "application/json";

        var response = ApiResponse<RateLimitStatusDto>.ErrorResponse(
            "Too many requests. Please wait before trying again.");
        response.Data = new RateLimitStatusDto
        {
            RetryAfterSeconds = retryAfterSeconds
        };

        await context.HttpContext.Response.WriteAsync(
            JsonSerializer.Serialize(
                response,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }),
            cancellationToken);
    };

    options.AddPolicy(
        ApiRateLimitPolicies.Authentication,
        httpContext => RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown-client",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 4,
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            }));

    options.AddPolicy(
        ApiRateLimitPolicies.Interaction,
        httpContext => RateLimitPartition.GetTokenBucketLimiter(
            partitionKey: httpContext.User.FindFirstValue(
                    ClaimTypes.NameIdentifier)
                ?? httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown-client",
            factory: _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 30,
                TokensPerPeriod = 10,
                ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                AutoReplenishment = true,
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            }));
});

// Configure Custom Model Validation Formatting
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(p => p.ErrorMessage))
                .ToList();

            var response = ApiResponse<object>.ErrorResponse("Validation failed", errors);
            return new BadRequestObjectResult(response);
        };
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "LinkBox Web API", 
        Version = "v1",
        Description = "LinkBox Web API for Managing, Categorizing, and Sharing Multi-Platform Links"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1Ni...\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Global Exception Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("LinkBoxCorsPolicy");

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();
