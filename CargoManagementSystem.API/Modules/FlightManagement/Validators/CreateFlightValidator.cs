using CargoManagementSystem.API.Modules.FlightManagement.DTOs;
using FluentValidation;

namespace CargoManagementSystem.API.Modules.FlightManagement.Validators
{
    public class CreateFlightValidator : AbstractValidator<CreateFlightDto>
    {
        public CreateFlightValidator()
        {
            RuleFor(x => x.FlightNumber)
                .NotEmpty()
                .WithMessage("Flight number is required.")
                .MaximumLength(10)
                .WithMessage("Flight number cannot exceed 10 characters.")
                .Matches("^[A-Za-z0-9-]+$")
                .WithMessage("Flight number can contain only letters, numbers, and hyphens.");

            RuleFor(x => x.Origin)
                .NotEmpty()
                .WithMessage("Origin is required.")
                .Length(3)
                .WithMessage("Origin must be a 3-letter IATA code.")
                .Matches("^[A-Za-z]+$")
                .WithMessage("Origin must contain only letters.");

            RuleFor(x => x.Destination)
                .NotEmpty()
                .WithMessage("Destination is required.")
                .Length(3)
                .WithMessage("Destination must be a 3-letter IATA code.")
                .Matches("^[A-Za-z]+$")
                .WithMessage("Destination must contain only letters.");

            RuleFor(x => x.Destination)
                .NotEqual(x => x.Origin)
                .WithMessage("Destination cannot be the same as origin.")
                .When(x =>
                    !string.IsNullOrWhiteSpace(x.Origin) &&
                    !string.IsNullOrWhiteSpace(x.Destination));

            RuleFor(x => x.DepartureTime)
                .NotEmpty()
                .WithMessage("Departure time is required.");

            RuleFor(x => x.ArrivalTime)
                .NotEmpty()
                .WithMessage("Arrival time is required.");

            RuleFor(x => x)
                .Must(x => x.ArrivalTime > x.DepartureTime)
                .WithMessage("Arrival time must be later than departure time.");

            RuleFor(x => x.AircraftId)
                .GreaterThan(0)
                .WithMessage("A valid aircraft is required.");
        }
    }
}