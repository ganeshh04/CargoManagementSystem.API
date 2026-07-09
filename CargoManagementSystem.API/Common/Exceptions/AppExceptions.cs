namespace CargoManagementSystem.API.Common.Exceptions
{
    // ── 404 Not Found ─────────────────────────────────────────────
    /// <summary>
    /// Throw when a record doesn't exist in the database.
    /// Maps to HTTP 404.
    /// 
    /// Usage:
    ///   throw new NotFoundException("Booking", id);
    ///   → "Booking with ID '5' was not found."
    ///
    ///   throw new NotFoundException("AWB '176-12345678' not found.");
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string entity, object key)
            : base($"{entity} with ID '{key}' was not found.") { }

        public NotFoundException(string message)
            : base(message) { }
    }

    // ── 400 Bad Request ───────────────────────────────────────────
    /// <summary>
    /// Throw when a business rule is violated.
    /// Maps to HTTP 400.
    ///
    /// Usage:
    ///   throw new BusinessException("Flight capacity exceeded.");
    ///   throw new BusinessException("Cannot cancel a delivered booking.");
    /// </summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message)
            : base(message) { }
    }

    // ── 409 Conflict ──────────────────────────────────────────────
    /// <summary>
    /// Throw when a duplicate record is detected.
    /// Maps to HTTP 409.
    ///
    /// Usage:
    ///   throw new ConflictException("AWB already exists for this booking.");
    ///   throw new ConflictException("Flight MS101 already exists on this date.");
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message)
            : base(message) { }
    }

    // ── 403 Forbidden ─────────────────────────────────────────────
    /// <summary>
    /// Throw when a user doesn't have permission.
    /// Maps to HTTP 403.
    ///
    /// Usage:
    ///   throw new ForbiddenException();
    ///   throw new ForbiddenException("Only admins can delete records.");
    /// </summary>
    public class ForbiddenException : Exception
    {
        public ForbiddenException(
            string message = "You do not have permission to perform this action.")
            : base(message) { }
    }

    // ── 422 Unprocessable Entity ──────────────────────────────────
    /// <summary>
    /// Throw when input validation fails in the service layer.
    /// Returns ALL errors at once (not just the first one).
    /// Maps to HTTP 422.
    ///
    /// Usage (multiple errors):
    ///   var errors = new List<string>();
    ///   if (dto.Weight <= 0) errors.Add("Weight must be > 0.");
    ///   if (dto.Origin == dto.Destination) errors.Add("Same origin and destination.");
    ///   if (errors.Any()) throw new ValidationException(errors);
    ///
    /// Usage (single error):
    ///   throw new ValidationException("Email is required.");
    /// </summary>
    public class ValidationException : Exception
    {
        public List<string> Errors { get; }

        public ValidationException(List<string> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }

        public ValidationException(string error)
            : base(error)
        {
            Errors = new List<string> { error };
        }
    }

    // ── 401 Unauthorized ──────────────────────────────────────────
    /// <summary>
    /// Throw when a user is not authenticated.
    /// Maps to HTTP 401.
    ///
    /// Usage:
    ///   throw new UnauthorizedException("Please login first.");
    /// </summary>
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(
            string message = "Unauthorized. Please login first.")
            : base(message) { }
    }
}
