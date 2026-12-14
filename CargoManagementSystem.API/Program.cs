using CargoManagementSystem.API.Common.Events;
using CargoManagementSystem.API.Common.Mediator;
using CargoManagementSystem.API.Common.Middleware;
using CargoManagementSystem.API.Common.Services;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.AIAssistant.Services;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Repository;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Services;
using CargoManagementSystem.API.Modules.AircraftMaster.Repository;
using CargoManagementSystem.API.Modules.AircraftMaster.Services;
using CargoManagementSystem.API.Modules.AirportMaster.Repository;
using CargoManagementSystem.API.Modules.AirportMaster.Services;
using CargoManagementSystem.API.Modules.Authentication.Repository;
using CargoManagementSystem.API.Modules.Authentication.Services;
using CargoManagementSystem.API.Modules.AWBManagement.Repository;
using CargoManagementSystem.API.Modules.AWBManagement.Services;
using CargoManagementSystem.API.Modules.BackgroundJobs.Services;
using CargoManagementSystem.API.Modules.Bookings.Caching;
using CargoManagementSystem.API.Modules.Bookings.Commands;
using CargoManagementSystem.API.Modules.Bookings.Events;
using CargoManagementSystem.API.Modules.Bookings.Events.Handlers;
using CargoManagementSystem.API.Modules.Bookings.Repository;
using CargoManagementSystem.API.Modules.Bookings.Services;
using CargoManagementSystem.API.Modules.Bookings.Validators;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Handlers;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Repository;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Services;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Validation.Handlers;
using CargoManagementSystem.API.Modules.CargoAllocation.Repository;
using CargoManagementSystem.API.Modules.CargoAllocation.Services;
using CargoManagementSystem.API.Modules.CargoTracking.Repository;
using CargoManagementSystem.API.Modules.CargoTracking.Services;
using CargoManagementSystem.API.Modules.CustomerManagement.Repository;
using CargoManagementSystem.API.Modules.CustomerManagement.Services;
using CargoManagementSystem.API.Modules.DangerousGoods.Repository;
using CargoManagementSystem.API.Modules.DangerousGoods.Services;
using CargoManagementSystem.API.Modules.Dashboard.Repository;
using CargoManagementSystem.API.Modules.Dashboard.Services;
using CargoManagementSystem.API.Modules.FlightManagement.Repository;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using CargoManagementSystem.API.Modules.FlightPlanner.Repository;
using CargoManagementSystem.API.Modules.FlightPlanner.Services;
using CargoManagementSystem.API.Modules.InvoiceManagement.Repository;
using CargoManagementSystem.API.Modules.InvoiceManagement.Services;
using CargoManagementSystem.API.Modules.Notifications.Services;
using CargoManagementSystem.API.Modules.PaymentManagement.Repository;
using CargoManagementSystem.API.Modules.PaymentManagement.Services;
using CargoManagementSystem.API.Modules.PricingManagement.Repository;
using CargoManagementSystem.API.Modules.PricingManagement.Services;
using CargoManagementSystem.API.Modules.PricingManagement.Strategies;
using CargoManagementSystem.API.Modules.PublicCapacity.Services;
using CargoManagementSystem.API.Modules.PublicTracking.Services;
using CargoManagementSystem.API.Modules.RevenueManagement.Repository;
using CargoManagementSystem.API.Modules.RevenueManagement.Services;
using CargoManagementSystem.API.Modules.RouteManagement.Repository;
using CargoManagementSystem.API.Modules.RouteManagement.Services;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Repository;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Services;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.Services;
using CargoManagementSystem.API.Modules.ULDManagement.Repository;
using CargoManagementSystem.API.Modules.ULDManagement.Services;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Repository;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Services;
using CargoManagementSystem.API.Modules.Warehouse.Repository;
using CargoManagementSystem.API.Modules.Warehouse.Services;
using CargoManagementSystem.API.Modules.WeightBalanceManagement.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";

builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

/*builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));*/
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<AircraftService>();
builder.Services.AddScoped<AirportService>();
builder.Services.AddScoped<RouteService>();
builder.Services.AddScoped<FlightService>();
builder.Services.AddScoped<ULDPositionService>();
builder.Services.AddScoped<ULDService>();
builder.Services.AddScoped<AircraftLoadingZoneService>();
builder.Services.AddScoped<ShipperConsigneeService>();
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddScoped<CargoAcceptanceService>();
builder.Services.AddScoped<CargoAllocationService>();
builder.Services.AddScoped<CargoTrackingService>();
builder.Services.AddScoped<AWBService>();
builder.Services.AddScoped<AWBPdfService>();
builder.Services.AddScoped<FlightPlannerService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<RevenueService>();
builder.Services.AddScoped<DangerousGoodsService>();
builder.Services.AddScoped<PublicTrackingService>();
builder.Services.AddScoped<AIAssistantService>();

builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<WeightBalanceService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<SpecialCargoService>();
builder.Services.AddScoped<WeightBalanceService>();
builder.Services.AddScoped<PublicCapacityService>();
builder.Services.AddScoped<PublicQuoteService>();
builder.Services.AddScoped<IdempotencyService>();
builder.Services.AddScoped<StandardPricingStrategy>();
builder.Services.AddScoped<ExpressPricingStrategy>();
builder.Services.AddScoped<BulkPricingStrategy>();
builder.Services.AddScoped<IPricingStrategyFactory, PricingStrategyFactory>();
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
builder.Services.AddScoped<IDomainEventHandler<BookingCreatedEvent>, BookingNotificationHandler>();
builder.Services.AddScoped<BasicFieldsValidator>();
builder.Services.AddScoped<BookingExistsValidator>();
builder.Services.AddScoped<BookingNotCancelledValidator>();
builder.Services.AddScoped<DuplicateAcceptanceValidator>();
builder.Services.AddScoped<CargoAcceptanceValidationChainBuilder>();
builder.Services.AddScoped<GeneralCargoRegistrationHandler>();
builder.Services.AddScoped<DangerousGoodsRegistrationHandler>();
builder.Services.AddScoped<SpecialCargoRegistrationHandler>();
builder.Services.AddScoped<CargoHandlerFactory>();
builder.Services.AddMemoryCache();
/*
builder.Services.AddHangfire(config =>
config.UseSqlServerStorage(
builder.Configuration
.GetConnectionString(
"DefaultConnection")));*/



builder.Services.AddHangfire(config =>
    config.UsePostgreSqlStorage(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddHangfireServer();   
/*config.UsePostgreSqlStorage(
        builder.Configuration.GetConnectionString("DefaultConnection")));
*/
builder.Services.AddScoped<BackgroundJobService>();

//Repositories 
//builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddSingleton<IBookingCacheInvalidator, BookingCacheInvalidator>();

builder.Services.AddScoped<BookingRepository>();
builder.Services.AddScoped<IBookingRepository>(sp =>
    new CachedBookingRepository(
        sp.GetRequiredService<BookingRepository>(),
        sp.GetRequiredService<IMemoryCache>(),
        sp.GetRequiredService<IBookingCacheInvalidator>(),
        sp.GetRequiredService<ILogger<CachedBookingRepository>>()));

builder.Services.AddScoped<IDomainEventHandler<BookingCreatedEvent>, BookingCacheInvalidationHandler>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddScoped<IAirportRepository, AirportRepository>();
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IFlightRepository, FlightRepository>();
builder.Services.AddScoped<IULDPositionRepository, ULDPositionRepository>();
builder.Services.AddScoped<IULDRepository, ULDRepository>();
builder.Services.AddScoped<ILoadingZoneRepository, LoadingZoneRepository>();
builder.Services.AddScoped<IShipperConsigneeRepository, ShipperConsigneeRepository>();
builder.Services.AddScoped<IPricingRepository, PricingRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<ICargoAcceptanceRepository, CargoAcceptanceRepository>();
builder.Services.AddScoped<ICargoAllocationRepository, CargoAllocationRepository>();
builder.Services.AddScoped<ICargoTrackingRepository, CargoTrackingRepository>();
builder.Services.AddScoped<IAWBRepository, AWBRepository>();
builder.Services.AddScoped<IFlightPlanRepository, FlightPlanRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IRevenueRepository, RevenueRepository>();
builder.Services.AddScoped<IDangerousGoodsRepository, DangerousGoodsRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookingValidator>();
builder.Services.AddScoped<BookingCommandService>();

builder.Services.AddScoped<IMediator, Mediator>();

// Register every handler found in the assembly
var handlerInterface = typeof(IRequestHandler<,>);
foreach (var type in typeof(Program).Assembly.GetTypes()
             .Where(t => t is { IsClass: true, IsAbstract: false }))
{
    foreach (var i in type.GetInterfaces()
                 .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface))
    {
        builder.Services.AddScoped(i, type);
    }
}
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

        ValidIssuer =
        builder.Configuration["JwtSettings:Issuer"],

        ValidAudience =
        builder.Configuration["JwtSettings:Audience"],

        IssuerSigningKey =
        new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(
        builder.Configuration["JwtSettings:Secret"]!))
    };
});

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{

    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",
                "https://kargiq.pages.dev"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders("ETag");
    });


});


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles; 

         options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Cargo Management API",
            Version = "v1"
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
                    Reference =
                        new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type =
                                Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });
});


builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("PublicApiPolicy", opt =>
    {
        opt.PermitLimit = 30;           // max 30 requests
        opt.Window = TimeSpan.FromMinutes(1); // per minute
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;            // no queuing — reject immediately
    });

    // What to return when rate limit is exceeded
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        await context.HttpContext.Response.WriteAsync(
            "Too many requests. Please wait a moment before trying again.", token);
    };
});
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
});

builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

QuestPDF.Settings.License =
QuestPDF.Infrastructure
.LicenseType.Community;
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAngularDev");

app.UseResponseCompression();
app.UseMiddleware<ResponseTimeMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHangfireDashboard("/hangfire");
app.UseHttpsRedirection();
app.UseMiddleware<VisitorSessionMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.UseHangfireDashboard();

//RecurringJob.AddOrUpdate<IdempotencyService>(
//    "cleanup-expired-idempotency-records",
//    service => service.CleanupExpiredAsync(),
//    Cron.Hourly);

//RecurringJob.AddOrUpdate
//<BackgroundJobService>("expire-bookings",
//x => x
//.ExpirePendingBookings(),

//Cron.Hourly);


//RecurringJob.AddOrUpdate
//<BackgroundJobService>(
//"daily-report",

//x => x
//.SendDailyReport(),

//Cron.Daily);


//RecurringJob.AddOrUpdate
//<BackgroundJobService>(
//"awb-update",

//x => x
//.UpdateAWBDelivered(),

//Cron.Hourly);

//app.Run();

try
{
    RecurringJob.AddOrUpdate<IdempotencyService>(
        "cleanup-expired-idempotency-records",
        service => service.CleanupExpiredAsync(),
        Cron.Hourly);

    RecurringJob.AddOrUpdate<BackgroundJobService>(
        "expire-bookings", x => x.ExpirePendingBookings(), Cron.Hourly);

    RecurringJob.AddOrUpdate<BackgroundJobService>(
        "daily-report", x => x.SendDailyReport(), Cron.Daily);

    RecurringJob.AddOrUpdate<BackgroundJobService>(
        "awb-update", x => x.UpdateAWBDelivered(), Cron.Hourly);
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Failed to register recurring jobs at startup.");
}

app.Run();

// Expose the implicit Program class to the test project
public partial class Program { }
