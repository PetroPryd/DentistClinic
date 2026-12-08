using Clinic.Data.Entities;
using Clinic.Data.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    public partial class DemoDataSeeder
    {
        private async Task SeedAppointmentsAsync()
        {
            var ana = _dentists["ana"];
            var ivan = _dentists["ivan"];
            var marija = _patients["marija"];
            var luka = _patients["luka"];
            var tomislav = _patients["tomislav"];
            var olena = _patients["olena"];
            var p = _procedures;
            var buffer = (await _db.ClinicSettings.SingleAsync()).BufferMinutes;

            // ---------- Past: completed with treatment records, and a no-show ----------

            var checkupAndCleaning = NewAppointment(marija, ana, At(Workday(-20), 9), AppointmentStatus.Completed,
                p["checkup"], p["cleaning"]);
            checkupAndCleaning.TreatmentRecord = NewRecord(ana, "Redovni pregled, bez karijesa. Uklonjen kamenac.",
                (p["checkup"], null), (p["cleaning"], null));
            AddBooking(marija, marija.User, BookingSource.Online, checkupAndCleaning);

            // Marija booked for her son: she is the contact, Luka is the patient
            var lukaSealing = NewAppointment(luka, ana, At(Workday(-10), 10), AppointmentStatus.Completed,
                p["checkup"], p["sealing"]);
            lukaSealing.TreatmentRecord = NewRecord(ana, "Pečaćenje prvih trajnih kutnjaka.",
                (p["checkup"], null), (p["sealing"], 36), (p["sealing"], 46));
            AddBooking(marija, marija.User, BookingSource.Online, lukaSealing);

            var filling = NewAppointment(tomislav, ivan, At(Workday(-5), 15), AppointmentStatus.Completed,
                p["filling"]);
            filling.TreatmentRecord = NewRecord(ivan, "Kompozitna plomba, okluzalna površina.",
                (p["filling"], 46));
            AddBooking(tomislav, null, BookingSource.Staff, filling);        // booked by phone

            var noShow = NewAppointment(olena, ivan, At(Workday(-3), 16), AppointmentStatus.NoShow,
                p["checkup"]);
            AddBooking(olena, null, BookingSource.Online, noShow);

            // ---------- Upcoming ----------

            var whitening = NewAppointment(marija, ivan, At(Workday(1), 15), AppointmentStatus.Confirmed,
                p["whitening"]);
            AddBooking(marija, marija.User, BookingSource.Online, whitening);

            var cancelled = NewAppointment(olena, ana, At(Workday(2), 9), AppointmentStatus.Cancelled,
                p["checkup"]);
            cancelled.CancelledAt = DateTime.Now;
            cancelled.CancellationReason = "Pacijentica putuje";
            AddBooking(olena, null, BookingSource.Online, cancelled);

            var cleaning = NewAppointment(tomislav, ana, At(Workday(2), 11), AppointmentStatus.Scheduled,
                p["cleaning"]);
            AddBooking(tomislav, null, BookingSource.Staff, cleaning);

            // Group booking, sequential: Marija first, then Luka with the same dentist,
            // with the clinic's buffer between them (09:00-09:30, then 09:35-10:05)
            var groupDay = Workday(4);
            var marijaCheckup = NewAppointment(marija, ana, At(groupDay, 9), AppointmentStatus.Scheduled,
                p["checkup"]);
            var lukaCheckup = NewAppointment(luka, ana, marijaCheckup.EndsAt.AddMinutes(buffer), AppointmentStatus.Scheduled,
                p["checkup"]);
            AddBooking(marija, marija.User, BookingSource.Online, marijaCheckup, lukaCheckup);

            await _db.SaveChangesAsync();
        }

        // One appointment with its procedures. Price and duration are copied (snapshot), and
        // the end time is the start plus the total duration.
        private static Appointment NewAppointment(Patient patient, Dentist dentist, DateTime startsAt,
            AppointmentStatus status, params Procedure[] procedures)
        {
            var minutes = procedures.Sum(x => x.DurationMinutes);

            return new Appointment
            {
                Patient = patient,
                Dentist = dentist,
                StartsAt = startsAt,
                EndsAt = startsAt.AddMinutes(minutes),
                Status = status,
                TotalPrice = procedures.Sum(x => x.Price),
                // past appointments were "booked" a week before; upcoming ones just now
                CreatedAt = startsAt < DateTime.Now ? startsAt.AddDays(-7) : DateTime.Now,
                Procedures = procedures
                    .Select(x => new AppointmentProcedure
                    {
                        Procedure = x,
                        PriceAtBooking = x.Price,
                        DurationAtBooking = x.DurationMinutes
                    })
                    .ToList()
            };
        }

        // Each item: which procedure, and on which tooth (null = not tooth-specific)
        private static TreatmentRecord NewRecord(Dentist dentist, string notes,
            params (Procedure Procedure, short? Tooth)[] items) => new()
            {
                Dentist = dentist,
                Notes = notes,
                CreatedAt = DateTime.Now,
                Items = items
                .Select(i => new TreatmentItem { Procedure = i.Procedure, ToothNumber = i.Tooth })
                .ToList()
            };

        private void AddBooking(Patient contact, ApplicationUser? bookedBy, BookingSource source,
            params Appointment[] appointments)
        {
            _db.Bookings.Add(new Booking
            {
                ContactPatient = contact,
                BookedByUser = bookedBy,
                Source = source,
                Mode = appointments.Length == 1 ? BookingMode.Single : BookingMode.Sequential,
                Status = appointments.All(a => a.Status == AppointmentStatus.Cancelled)
                    ? BookingStatus.Cancelled
                    : BookingStatus.Active,
                CreatedAt = appointments.Min(a => a.CreatedAt),
                Appointments = appointments.ToList()
            });
        }
    }
}
