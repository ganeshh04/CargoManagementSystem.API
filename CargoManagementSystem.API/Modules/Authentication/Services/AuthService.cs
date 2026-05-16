using BCrypt.Net;
using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.Authentication.DTOs;
using CargoManagementSystem.API.Modules.Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.Authentication.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthService(
            AppDbContext context,
            JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<string> Register(RegisterDto request)
        {
            var userExists = await _context.Users
                .AnyAsync(x => x.Email == request.Email);

            if (userExists)
                return "User already exists";

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(
                        request.Password),
                UserRole = request.UserRole
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return "Registered Successfully";
        }

        public async Task<AuthResponseDto> Login(
            LoginDto request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(
                x => x.Email == request.Email);

            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            bool valid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);

            if (!valid)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid Password"
                };
            }

            var token =
                _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login Success",
                Token = token
            };
        }
    }
}