using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Services;
using CargoManagementSystem.API.Modules.AircraftMaster.Services;
using CargoManagementSystem.API.Modules.AirportMaster.Services;
using CargoManagementSystem.API.Modules.Authentication.Services;
using CargoManagementSystem.API.Modules.AWBManagement.Services;
using CargoManagementSystem.API.Modules.BackgroundJobs.Services;
using CargoManagementSystem.API.Modules.Bookings.Services;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Services;
using CargoManagementSystem.API.Modules.CargoAllocation.Services;
using CargoManagementSystem.API.Modules.CargoTracking.Services;
using CargoManagementSystem.API.Modules.CustomerManagement.Services;
using CargoManagementSystem.API.Modules.DangerousGoods.Services;
using CargoManagementSystem.API.Modules.Dashboard.Services;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using CargoManagementSystem.API.Modules.FlightPlanner.Services;
using CargoManagementSystem.API.Modules.InvoiceManagement.Services;
using CargoManagementSystem.API.Modules.Notifications.Services;
using CargoManagementSystem.API.Modules.PaymentManagement.Services;
using CargoManagementSystem.API.Modules.PricingManagement.Services;
using CargoManagementSystem.API.Modules.RevenueManagement.Services;
using CargoManagementSystem.API.Modules.RouteManagement.Services;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Services;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.Services;
using CargoManagementSystem.API.Modules.ULDManagement.Services;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Services;
using CargoManagementSystem.API.Modules.Warehouse.Services;
using CargoManagementSystem.API.Modules.WeightBalanceManagement.Services;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

// ── Database ─────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<FlightService>();
builder.Services.AddScoped<ULDService>();
builder.Services.AddScoped<ULDPositionService>();          // ✅ Added missing
builder.Services.AddScoped<CargoAllocationService>();
builder.Services.AddScoped<CargoTrackingService>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddScoped<AWBService>();
builder.Services.AddScoped<AWBPdfService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<FlightPlannerService>();
builder.Services.AddScoped<WeightBalanceService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<AircraftService>();
builder.Services.AddScoped<RouteService>();
builder.Services.AddScoped<AirportService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ShipperConsigneeService>();
builder.Services.AddScoped<CargoAcceptanceService>();
builder.Services.AddScoped<DangerousGoodsService>();
builder.Services.AddScoped<SpecialCargoService>();
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<RevenueService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<AircraftLoadingZoneService>();

// ── Hangfire ──────────────────────────────────────────────────────────────────
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfireServer();
builder.Services.AddScoped<BackgroundJobService>();

// ── JWT Authentication ─────────────────────────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["JwtSettings:Secret"]!))
        };
    });

builder.Services.AddAuthorization();

// ── CORS (for frontend) ───────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ── Controllers + JSON ────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "MS Airlines - Cargo Management API",
        Version = "v1",
        Description = "Complete Cargo Management System for MS Airlines"
    });

    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Enter JWT Token"
        });

    options.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id   = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

var app = builder.Build();

// ── Middleware Pipeline ────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json",
            "MS Airlines Cargo API v1");
        c.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseCors("AllowAll");
app.UseHangfireDashboard("/hangfire");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ── Hangfire Recurring Jobs ───────────────────────────────────────────────────
RecurringJob.AddOrUpdate<BackgroundJobService>(
    "expire-bookings",
    x => x.ExpirePendingBookings(),
    Cron.Hourly);

RecurringJob.AddOrUpdate<BackgroundJobService>(
    "daily-report",
    x => x.SendDailyReport(),
    Cron.Daily);

RecurringJob.AddOrUpdate<BackgroundJobService>(
    "awb-update",
    x => x.UpdateAWBDelivered(),
    Cron.Hourly);

app.Run();
