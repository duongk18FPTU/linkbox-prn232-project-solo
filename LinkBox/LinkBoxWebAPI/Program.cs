using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using LinkBox.DataAccess;
using LinkBox.DataAccess.DAOs;
using LinkBox.Repositories;
using LinkBox.Services.Interfaces;
using LinkBox.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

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

// DI for Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILinkRepository, LinkRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ILikeRepository, LikeRepository>();
builder.Services.AddScoped<ISharedBoxRepository, SharedBoxRepository>();

// DI for Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILinkService, LinkService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISharedBoxService, SharedBoxService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// JWT Authentication Setup
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = jwtSettings["Key"] ?? "default_secret_key_that_is_long_enough_for_jwt_32_chars";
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
        ValidIssuer = jwtSettings["Issuer"] ?? "LinkBoxAPI",
        ValidAudience = jwtSettings["Audience"] ?? "LinkBoxClient",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
