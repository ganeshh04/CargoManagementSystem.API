using CargoManagementSystem.API.Modules.Authentication.Models;

namespace CargoManagementSystem.API.Modules.Authentication.DTOs
{
    public class RegisterDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }

        public Role UserRole { get; set; }
    }
}