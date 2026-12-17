using Clinic.Data.Time;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Tests.Time
{
    public class ClinicClockTests
    {
        // Builds a clock on top of a fake time, as the app would with the real one
        private static ClinicClock CreateClock(FakeTimeProvider time, string timeZoneId = "Europe/Zagreb") =>
            new(time, Options.Create(new ClinicOptions { TimeZoneId = timeZoneId }));

        // A UTC moment, written the same way in every test: 2026-12-10 09:00 UTC
        private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute = 0) =>
            new(year, month, day, hour, minute, 0, TimeSpan.Zero);

        // [Theory] = the same test run once per [InlineData] row.
        // Each row: time zone, a UTC moment, the clinic time we expect.
        [Theory]
        [InlineData("Europe/Zagreb", "2026-12-10T09:00:00Z", "2026-12-10T10:00:00")]  // winter: UTC+1
        [InlineData("Europe/Zagreb", "2026-07-10T09:00:00Z", "2026-07-10T11:00:00")]  // summer: UTC+2
        [InlineData("America/New_York", "2026-12-10T15:00:00Z", "2026-12-10T10:00:00")]  // winter: UTC-5
        [InlineData("UTC", "2026-12-10T09:00:00Z", "2026-12-10T09:00:00")]  // no offset
        public void Now_ConvertsUtcToClinicTime(string timeZoneId, string utc, string expectedLocal)
        {
            // Arrange
            var time = new FakeTimeProvider(DateTimeOffset.Parse(utc));
            var clock = CreateClock(time, timeZoneId);

            // Act
            var now = clock.Now;

            // Assert
            Assert.Equal(DateTime.Parse(expectedLocal), now);
        }

        [Fact]
        public void Now_HasKindUnspecified()
        {
            // Npgsql refuses to write a Kind=Utc DateTime into "timestamp without time zone",
            // so this protects every insert we'll ever do.
            var clock = CreateClock(new FakeTimeProvider(Utc(2026, 12, 10, 9)));

            Assert.Equal(DateTimeKind.Unspecified, clock.Now.Kind);
        }

        [Fact]
        public void Today_AfterMidnightInClinic_IsTheNextDayEvenThoughUtcIsNot()
        {
            // 23:30 UTC on the 10th is already 00:30 on the 11th in Zagreb.
            // A server using its own (UTC) date would still say the 10th.
            var clock = CreateClock(new FakeTimeProvider(Utc(2026, 12, 10, 23, 30)));

            Assert.Equal(new DateOnly(2026, 12, 11), clock.Today);
        }

        [Fact]
        public void Now_WhenClocksSpringForward_SkipsFrom0159To0300()
        {
            // In 2027 the EU switches to summer time on Sunday 28 March at 01:00 UTC:
            // local 02:00 jumps straight to 03:00.
            var time = new FakeTimeProvider(Utc(2027, 3, 28, 0, 59));   // 01:59 in Zagreb
            var clock = CreateClock(time);

            Assert.Equal(new DateTime(2027, 3, 28, 1, 59, 0), clock.Now);

            // Act: one minute passes. FakeTimeProvider moves time forward only when we say so.
            time.Advance(TimeSpan.FromMinutes(1));

            // 01:00 UTC = 03:00 in Zagreb: the hour 02:00-02:59 doesn't exist that night
            Assert.Equal(new DateTime(2027, 3, 28, 3, 0, 0), clock.Now);
        }

        [Fact]
        public void Constructor_WithUnknownTimeZone_Throws()
        {
            // A typo in appsettings must stop the app at startup, not save wrong times later
            var time = new FakeTimeProvider(Utc(2026, 12, 10, 9));

            Assert.Throws<TimeZoneNotFoundException>(() => CreateClock(time, "Europe/Zagrab"));
        }
    }
}
