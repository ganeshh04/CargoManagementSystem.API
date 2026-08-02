using CargoManagementSystem.API.Modules.Bookings.DTOs;
using FluentValidation;

namespace CargoManagementSystem.API.Modules.Bookings.Validators
{
    public class CreateBookingValidator : AbstractValidator<CreateBookingDto>
    {
        public CreateBookingValidator()
        {
            RuleFor(x => x.CustomerName)
                .NotEmpty().WithMessage("Customer name is required.")
                .MaximumLength(200).WithMessage("Customer name cannot exceed 200 characters.");

            RuleFor(x => x.Origin)
                .NotEmpty().WithMessage("Origin is required.")
                .Length(3).WithMessage("Origin must be a 3-letter IATA code.")
                .Matches("^[A-Za-z]+$").WithMessage("Origin must contain only letters.");

            RuleFor(x => x.Destination)
                .NotEmpty().WithMessage("Destination is required.")
                .Length(3).WithMessage("Destination must be a 3-letter IATA code.")
                .Matches("^[A-Za-z]+$").WithMessage("Destination must contain only letters.");

            RuleFor(x => x.Weight)
                .GreaterThan(0).WithMessage("Weight must be greater than 0.")
                .LessThanOrEqualTo(10000).WithMessage("Weight cannot exceed 10,000 kg.");

            RuleFor(x => x.Pieces)
                .GreaterThan(0).WithMessage("Pieces must be at least 1.");

            // Cross-field rule — origin and destination must differ
            RuleFor(x => x.Destination)
                .NotEqual(x => x.Origin)
                .WithMessage("Destination cannot be the same as origin.")
                .When(x => !string.IsNullOrWhiteSpace(x.Origin) &&
                           !string.IsNullOrWhiteSpace(x.Destination));
        }
    }
}