namespace CargoManagementSystem.API.Common.Results
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public T? Value { get; private set; }
        public string Error { get; private set; } = string.Empty;
        public List<string> Errors { get; private set; } = new();

        // Private constructor — can only be created via Ok() or Fail()
        private Result() { }

        public static Result<T> Ok(T value) => new()
        {
            IsSuccess = true,
            Value = value
        };

        public static Result<T> Fail(string error) => new()
        {
            IsSuccess = false,
            Error = error,
            Errors = new List<string> { error }
        };

        public static Result<T> Fail(List<string> errors) => new()
        {
            IsSuccess = false,
            Error = errors.FirstOrDefault() ?? "Validation failed",
            Errors = errors
        };
    }

    // Non-generic version for operations that don't return data
    public class Result
    {
        public bool IsSuccess { get; private set; }
        public string Error { get; private set; } = string.Empty;
        public List<string> Errors { get; private set; } = new();

        private Result() { }

        public static Result Ok() => new() { IsSuccess = true };

        public static Result Fail(string error) => new()
        {
            IsSuccess = false,
            Error = error,
            Errors = new List<string> { error }
        };
    }
}