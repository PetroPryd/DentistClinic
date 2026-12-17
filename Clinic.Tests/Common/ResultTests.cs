using Clinic.Business.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Tests.Common
{
    public class ResultTests
    {
        // "return value;" on success, "return Error.X(...);" on failure.
        private static Result<int> Divide(int a, int b)
        {
            if (b == 0)
                return Error.Validation("Math.DivideByZero", "Cannot divide by zero.");

            return a / b;
        }

        [Fact]
        public void ReturningAValue_GivesSuccessWithThatValue()
        {
            var result = Divide(10, 2);

            Assert.True(result.IsSuccess);
            Assert.False(result.IsFailure);
            Assert.Null(result.Error);
            Assert.Equal(5, result.Value);
        }

        [Fact]
        public void ReturningAnError_GivesFailureWithThatError()
        {
            var result = Divide(10, 0);

            Assert.True(result.IsFailure);
            Assert.NotNull(result.Error);
            Assert.Equal("Math.DivideByZero", result.Error.Code);
            Assert.Equal(ErrorType.Validation, result.Error.Type);
        }

        [Fact]
        public void ReadingValueOfAFailure_Throws()
        {
            // Using Value without checking IsSuccess first is a bug in the caller,
            // so it must fail loudly instead of returning 0
            var result = Divide(10, 0);

            var exception = Assert.Throws<InvalidOperationException>(() => result.Value);
            Assert.Contains("Math.DivideByZero", exception.Message);
        }

        [Fact]
        public void ResultWithoutValue_SuccessAndFailure()
        {
            Result ok = Result.Success();
            Result failed = Error.NotFound("Appointment.NotFound", "The appointment does not exist.");

            Assert.True(ok.IsSuccess);
            Assert.True(failed.IsFailure);
            Assert.Equal(ErrorType.NotFound, failed.Error!.Type);
        }

        [Theory]
        [InlineData(ErrorType.Validation)]
        [InlineData(ErrorType.NotFound)]
        [InlineData(ErrorType.Conflict)]
        [InlineData(ErrorType.Forbidden)]
        public void ErrorFactories_SetTheMatchingType(ErrorType expected)
        {
            var error = expected switch
            {
                ErrorType.Validation => Error.Validation("X", "x"),
                ErrorType.NotFound => Error.NotFound("X", "x"),
                ErrorType.Conflict => Error.Conflict("X", "x"),
                ErrorType.Forbidden => Error.Forbidden("X", "x"),
                _ => throw new ArgumentOutOfRangeException(nameof(expected))
            };

            Assert.Equal(expected, error.Type);
        }
    }
}
