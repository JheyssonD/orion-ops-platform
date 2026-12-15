using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Orion.Api.Middleware;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Users;
using Orion.Infrastructure.Persistence;
using Orion.Infrastructure.Persistence.Outbox;
using Orion.Infrastructure.Security;
using Orion.Infrastructure.Services;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/orion-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

var jwtSecretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrWhiteSpace(jwtSecretKey) || jwtSecretKey.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:SecretKey is missing or too short (minimum 32 characters). " +
        "Copy services/Orion.Api/appsettings.Development.json.example to " +
        "appsettings.Development.json and set a local secret, or provide Jwt__SecretKey via environment.");
}

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddHttpContextAccessor();

// Persistence
builder.Services.AddDbContext<OrionDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Security & Tenancy
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();
builder.Services.AddScoped<IPlantProvider, PlantProvider>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<Orion.Infrastructure.Services.IShiftService, Orion.Infrastructure.Services.ShiftService>();
builder.Services.AddScoped<IClock, SystemClock>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey))
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageCatalogs", p => p.RequireClaim("permissions", "catalogs:manage"));
    options.AddPolicy("CanExecuteProduction", p => p.RequireClaim("permissions", "production:execute"));
    options.AddPolicy("CanViewDashboards", p => p.RequireClaim("permissions", "dashboards:view"));
});

// Infrastructure
builder.Services.AddHostedService<OutboxProcessor>();

// Add MediatR
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4225", "http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else 
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<Orion.Api.Hubs.ProductionHub>("/hubs/production");
app.MapHealthChecks("/health");

try
{
    Log.Information("Starting ORION API...");
    
    // Seed Global Data
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<OrionDbContext>();
        await Orion.Infrastructure.Persistence.Seeders.GlobalSeeder.SeedAsync(context);
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
