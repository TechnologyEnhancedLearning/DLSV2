using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalLearningSolutions.Api.Service.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        public string Error { get; }
        public string ErrorCode { get; }

        public IReadOnlyCollection<string> Errors { get; }

        protected Result(
            bool isSuccess,
            string error,
            string errorCode,
            IEnumerable<string>? errors = null)
        {
            var errorList = errors?.ToArray()
                ?? Array.Empty<string>();

            IsSuccess = isSuccess;
            Error = error ?? string.Empty;
            ErrorCode = errorCode ?? string.Empty;
            Errors = Array.AsReadOnly(errorList);
        }

        public static Result Ok()
            => new Result(true, string.Empty, string.Empty);

        public static Result Fail(
            string error,
            string? errorCode = null)
            => new Result(false, error, errorCode ?? string.Empty);

        public static Result Fail(
            IEnumerable<string> errors,
            string? errorCode = null)
        {
            var errorList = errors?.ToArray()
                ?? Array.Empty<string>();
            return new Result(
                false,
                errorList[0],
                errorCode ?? string.Empty,
                errorList);
        }

        public static Result<T> Ok<T>(T value)
            => new Result<T>(value, true, string.Empty, string.Empty);

        public static Result<T> Fail<T>(
            string error,
            string? errorCode = null)
            => new Result<T>(
                default!,
                false,
                error,
                errorCode ?? string.Empty);

        public static Result<T> Fail<T>(
            T value,
            string error,
            string? errorCode = null)
            => new Result<T>(
                value,
                false,
                error,
                errorCode ?? string.Empty);

        public static Result Combine(params Result[] results)
        {
            foreach (var result in results)
            {
                if (result.IsFailure)
                    return result;
            }

            return Ok();
        }
    }

    public class Result<T> : Result
    {
        private readonly T _value;

        public T Value
        {
            get
            {
                return _value;
            }
        }

        internal Result(
            T value,
            bool isSuccess,
            string error,
            string errorCode)
            : base(isSuccess, error, errorCode)
        {
            _value = value;
        }
    }
}
