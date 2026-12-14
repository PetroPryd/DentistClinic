using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Business.Common
{
    // What kind of failure, so the web layer can pick the right response:
    // Validation -> 400, NotFound -> 404, Conflict -> 409, Forbidden -> 403
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Forbidden
    }

    // Code: stable and machine-readable ("Booking.SlotTaken"); later used to look up the
    //       translated message in hr/en/uk.
    // Message: English fallback, for logs and developers.
    public sealed record Error(string Code, string Message, ErrorType Type)
    {
        public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
        public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
        public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
        public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);
    }
}
