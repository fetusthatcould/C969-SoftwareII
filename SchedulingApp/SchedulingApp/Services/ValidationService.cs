using System;
using System.Text.RegularExpressions;
using SchedulingApp.Exceptions;
using SchedulingApp.Models;

namespace SchedulingApp.Services
{
    public static class ValidationService
    {
        private static readonly Regex PhonePattern = new Regex(@"^[0-9-]+$", RegexOptions.Compiled);
        private static readonly Regex HasDigitPattern = new Regex(@"\d", RegexOptions.Compiled);
        private static readonly TimeZoneInfo EasternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

        public static void ValidateAndTrimCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ValidationException("Customer record cannot be empty.");
            }

            customer.CustomerName = (customer.CustomerName ?? string.Empty).Trim();
            customer.Address = (customer.Address ?? string.Empty).Trim();
            customer.Address2 = (customer.Address2 ?? string.Empty).Trim();
            customer.City = (customer.City ?? string.Empty).Trim();
            customer.PostalCode = (customer.PostalCode ?? string.Empty).Trim();
            customer.Country = (customer.Country ?? string.Empty).Trim();
            customer.Phone = (customer.Phone ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
                throw new ValidationException("Customer name is required.");

            if (string.IsNullOrWhiteSpace(customer.Address))
                throw new ValidationException("Address is required.");

            if (string.IsNullOrWhiteSpace(customer.City))
                throw new ValidationException("City is required.");

            if (string.IsNullOrWhiteSpace(customer.PostalCode))
                throw new ValidationException("Postal code is required.");

            if (string.IsNullOrWhiteSpace(customer.Country))
                throw new ValidationException("Country is required.");

            if (string.IsNullOrWhiteSpace(customer.Phone))
                throw new ValidationException("Phone number is required.");

            if (!PhonePattern.IsMatch(customer.Phone) || !HasDigitPattern.IsMatch(customer.Phone))
                throw new ValidationException("Phone number may contain only digits and dashes (e.g., 555-123-4567).");
        }

        public static void ValidateAndTrimAppointment(Appointment appt)
        {
            if (appt == null)
            {
                throw new ValidationException("Appointment record cannot be empty.");
            }

            appt.Title = (appt.Title ?? string.Empty).Trim();
            appt.Type = (appt.Type ?? string.Empty).Trim();
            appt.Description = (appt.Description ?? string.Empty).Trim();
            appt.Location = (appt.Location ?? string.Empty).Trim();
            appt.Contact = (appt.Contact ?? string.Empty).Trim();
            appt.Url = (appt.Url ?? string.Empty).Trim();

            if (appt.CustomerId <= 0)
                throw new ValidationException("Please select a customer for this appointment.");

            if (string.IsNullOrWhiteSpace(appt.Title))
                throw new ValidationException("Appointment title is required.");

            if (string.IsNullOrWhiteSpace(appt.Type))
                throw new ValidationException("Appointment type is required.");

            if (appt.End <= appt.Start)
                throw new SchedulingConflictException("Appointment end time must be after the start time.");

            // Convert local appointment times -> UTC -> Eastern Time for business-hours check
            DateTime startUtc = DateTime.SpecifyKind(appt.Start, DateTimeKind.Local).ToUniversalTime();
            DateTime endUtc = DateTime.SpecifyKind(appt.End, DateTimeKind.Local).ToUniversalTime();

            DateTime startEst = TimeZoneInfo.ConvertTimeFromUtc(startUtc, EasternZone);
            DateTime endEst = TimeZoneInfo.ConvertTimeFromUtc(endUtc, EasternZone);

            bool isWeekday =
                startEst.DayOfWeek != DayOfWeek.Saturday &&
                startEst.DayOfWeek != DayOfWeek.Sunday &&
                endEst.DayOfWeek != DayOfWeek.Saturday &&
                endEst.DayOfWeek != DayOfWeek.Sunday;

            TimeSpan openTime = new TimeSpan(9, 0, 0);   // 9:00 AM EST
            TimeSpan closeTime = new TimeSpan(17, 0, 0); // 5:00 PM EST

            bool sameDay = startEst.Date == endEst.Date;
            bool withinHours = startEst.TimeOfDay >= openTime && endEst.TimeOfDay <= closeTime;

            if (!isWeekday || !sameDay || !withinHours)
            {
                throw new SchedulingConflictException(
                    "Appointments must be scheduled during business hours: Monday–Friday, 9:00 AM to 5:00 PM Eastern Time.\n" +
                    $"(Selected time in Eastern Time: {startEst:ddd yyyy-MM-dd hh:mm tt} – {endEst:hh:mm tt})");
            }
        }
    }
}
