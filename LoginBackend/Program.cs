
using Microsoft.EntityFrameworkCore;
using LoginBackend.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Connect to SQLite database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=LoginDatabase.db"));

// Build the application// Configure JWT Authentication
var secretKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is missing.");

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],

                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(secretKey))
            };
    });

builder.Services.AddAuthorization();
var app = builder.Build();
// Create the SQLite database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();
}

// Configure HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
// Enable authorization
// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Connect API controllers
app.MapControllers();

// Start the backend
app.Run();
