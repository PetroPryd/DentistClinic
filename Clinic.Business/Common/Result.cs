using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Business.Common
{
    // The outcome of an operation that returns no value (e.g. CancelAsync)
    public class Result
    {
        protected Result(Error? error) => Error = error;

        public Error? Error { get; }
        public bool IsSuccess => Error is null;
        public bool IsFailure => !IsSuccess;

        public static Result Success() => new(null);
        public static Result Failure(Error error) => new(error);

        // Lets a method write "return Error.NotFound(...)" instead of "return Result.Failure(Error.NotFound(...))"
        public static implicit operator Result(Error error) => Failure(error);
    }

    // The outcome of an operation that returns a value on success (e.g. BookAsync -> the new id)
    public sealed class Result<T> : Result
    {
        private readonly T? _value;

        private Result(T value) : base(null) => _value = value;
        private Result(Error error) : base(error) { }

        // Reading Value of a failed result is a bug in the caller, so it throws
        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException($"Cannot read Value: the result failed with '{Error!.Code}'.");

        public static Result<T> Success(T value) => new(value);
        public static new Result<T> Failure(Error error) => new(error);

        // "return appointment.Id;" and "return Error.Conflict(...);" both work in a Result<int> method
        public static implicit operator Result<T>(T value) => Success(value);
        public static implicit operator Result<T>(Error error) => Failure(error);
    }
}
