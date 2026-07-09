using CargoManagementSystem.API.Modules.Authentication.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CargoManagementSystem.API.Modules.Authentication.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtService> _logger;

        public JwtService(IConfiguration configuration, ILogger<JwtService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string GenerateToken(User user)
        {
            var secret = _configuration["JwtSettings:Secret"]
                ?? throw new InvalidOperationException(
                    "JwtSettings:Secret is not configured in appsettings.json.");

            if (secret.Length < 32)
                throw new InvalidOperationException(
                    "JwtSettings:Secret must be at least 32 characters for HMAC-SHA256.");

            var issuer = _configuration["JwtSettings:Issuer"] ?? "CargoManagementSystem";
            var audience = _configuration["JwtSettings:Audience"] ?? "CargoManagementSystemUsers";
            var expiryHours = double.TryParse(
                _configuration["JwtSettings:ExpiryHours"], out var h) ? h : 8;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.UserRole.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expiryHours),
                signingCredentials: credentials
            );

            _logger.LogInformation(
                "JWT issued for user {Email} (Role: {Role}), expires in {Hours}h",
                user.Email, user.UserRole, expiryHours);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
