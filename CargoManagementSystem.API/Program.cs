using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Authentication.Services;
using CargoManagementSystem.API.Modules.AWBManagement.Services;
using CargoManagementSystem.API.Modules.Bookings.Services;
using CargoManagementSystem.API.Modules.CargoAllocation.Services;
using CargoManagementSystem.API.Modules.CargoTracking.Services;
using CargoManagementSystem.API.Modules.Dashboard.Services;
using CargoManagementSystem.API.Modules.FlightManagement.Services;
using CargoManagementSystem.API.Modules.ULDManagement.Services;
using CargoManagementSystem.API.Modules.Warehouse.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<FlightService>();
builder.Services.AddScoped<AircraftService>();
builder.Services.AddScoped<ULDService>();
builder.Services.AddScoped<CargoAllocationService>();
builder.Services.AddScoped<CargoTrackingService>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddScoped<AWBService>();
builder.Services.AddScoped<AWBPdfService>();
builder.Services.AddScoped<DashboardService>();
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



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
         ReferenceHandler.IgnoreCycles;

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
