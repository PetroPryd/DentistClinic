using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Time
{
    // "What time is it in the clinic?" Use this everywhere instead of DateTime.Now.
    // The real time comes from TimeProvider, so tests can swap in a FakeTimeProvider
    // and control "now" without touching this class.
    public class ClinicClock
    {
        private readonly TimeProvider _time;

        public ClinicClock(TimeProvider time, IOptions<ClinicOptions> options)
        {
            _time = time;
            // Throws TimeZoneNotFoundException on a typo, so a wrong config fails at startup, not later
            TimeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);
        }

        public TimeZoneInfo TimeZone { get; }

        // Current clinic-local time. .DateTime on a DateTimeOffset has Kind = Unspecified,
        // which is exactly what our "timestamp without time zone" columns expect.
        public DateTime Now => TimeZoneInfo.ConvertTime(_time.GetUtcNow(), TimeZone).DateTime;

        public DateOnly Today => DateOnly.FromDateTime(Now);
    }
}
