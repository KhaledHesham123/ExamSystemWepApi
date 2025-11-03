namespace ExamSystem.Features.Identity.Model
{
    public class Result
    {
        public bool IsSuccess { get; }
        public string[] Errors { get; }
        public bool IsFailure => !IsSuccess;

        protected Result(bool isSuccess, string[] errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Success() => new Result(true, Array.Empty<string>());
        public static Result Failure(params string[] errors) => new Result(false, errors);

        public static Result<T> Success<T>(T value) => new Result<T>(value, true, Array.Empty<string>());
        public static Result<T> Failure<T>(params string[] errors) => new Result<T>(default!, false, errors);
    }

    public class Result<T> : Result
    {
        private readonly T _value;
        public T Value => IsSuccess ? _value : throw new InvalidOperationException("Cannot access Value of failed result");

        internal Result(T value, bool isSuccess, string[] errors)
            : base(isSuccess, errors)
        {
            _value = value;
        }
    }
}
