using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.Authentication.DTOs;
using CargoManagementSystem.API.Modules.Authentication.Models;
using CargoManagementSystem.API.Modules.Authentication.Repository;

namespace CargoManagementSystem.API.Modules.Authentication.Services
{
    public class AuthService
    {
        private readonly IUserRepository _repo;
        private readonly JwtService _jwtService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository repo,
            JwtService jwtService,
            ILogger<AuthService> logger)
        {
            _repo = repo;
            _jwtService = jwtService;
            _logger = logger;
        }

        // ── REGISTER ──────────────────────────────────────────────

        public async Task<UserResponseDto> Register(RegisterDto dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                errors.Add("First name is required.");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                errors.Add("Last name is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                errors.Add("Email is required.");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
                errors.Add("Password must be at least 8 characters.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Check duplicate email
            var exists = await _repo.EmailExistsAsync(dto.Email);
            if (exists)
                throw new ConflictException(
                    $"A user with email '{dto.Email}' already exists.");

            var user = new User
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email.Trim().ToLower(),
                PhoneNumber = dto.PhoneNumber?.Trim() ?? string.Empty,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                UserRole = dto.UserRole,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "New user registered: {Email} (Role: {Role})", user.Email, user.UserRole);

            return UserResponseDto.From(user);
        }

        // ── LOGIN ─────────────────────────────────────────────────

        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email and password are required."
                };
            }

            var user = await _repo.GetByEmailAsync(dto.Email);

            // Same generic message whether user doesn't exist or password is wrong —
            // prevents user enumeration attacks
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Failed login attempt for {Email}", dto.Email);

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            if (!user.IsActive)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "This account has been deactivated. Contact your administrator."
                };
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _repo.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);

            _logger.LogInformation("User {Email} logged in successfully", user.Email);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful.",
                Token = token,
                User = UserResponseDto.From(user)
            };
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<UserResponseDto> GetById(int id)
        {
            var user = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("User", id);

            return UserResponseDto.From(user);
        }

        public async Task<List<UserResponseDto>> GetAll(Role? role = null, bool? isActive = null)
        {
            var users = await _repo.GetAllAsync(role, isActive);
            return users.Select(UserResponseDto.From).ToList();
        }

        // ── CHANGE PASSWORD ───────────────────────────────────────

        public async Task<string> ChangePassword(int userId, ChangePasswordDto dto)
        {
            var user = await _repo.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new BusinessException("Current password is incorrect.");

            if (dto.NewPassword.Length < 8)
                throw new ValidationException("New password must be at least 8 characters.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _repo.SaveChangesAsync();

            _logger.LogInformation("Password changed for user {Email}", user.Email);
            return "Password changed successfully.";
        }

        // ── ACTIVATE / DEACTIVATE ─────────────────────────────────

        public async Task<UserResponseDto> UpdateStatus(int userId, UpdateUserStatusDto dto)
        {
            var user = await _repo.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            user.IsActive = dto.IsActive;
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "User {Email} status set to IsActive={Status}", user.Email, dto.IsActive);

            return UserResponseDto.From(user);
        }
    }
}
