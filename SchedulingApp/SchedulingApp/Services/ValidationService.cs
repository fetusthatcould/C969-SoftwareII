using System.Text.RegularExpressions;
using SchedulingApp.Exceptions;
using SchedulingApp.Models;

namespace SchedulingApp.Services
{
    public static class ValidationService
    {
        private static readonly Regex PhonePattern = new Regex(@"^[0-9-]+$", RegexOptions.Compiled);
        private static readonly Regex HasDigitPattern = new Regex(@"\d", RegexOptions.Compiled);

        public static void ValidateAndTrimCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ValidationException("Customer record cannot be empty.");
            }

            // Trim all fields first
            customer.CustomerName = (customer.CustomerName ?? string.Empty).Trim();
            customer.Address = (customer.Address ?? string.Empty).Trim();
            customer.Address2 = (customer.Address2 ?? string.Empty).Trim();
            customer.City = (customer.City ?? string.Empty).Trim();
            customer.PostalCode = (customer.PostalCode ?? string.Empty).Trim();
            customer.Country = (customer.Country ?? string.Empty).Trim();
            customer.Phone = (customer.Phone ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
            {
                throw new ValidationException("Customer name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ValidationException("Address is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.City))
            {
                throw new ValidationException("City is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.PostalCode))
            {
                throw new ValidationException("Postal code is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Country))
            {
                throw new ValidationException("Country is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Phone))
            {
                throw new ValidationException("Phone number is required.");
            }

            if (!PhonePattern.IsMatch(customer.Phone) || !HasDigitPattern.IsMatch(customer.Phone))
            {
                throw new ValidationException("Phone number may contain only digits and dashes (e.g., 555-123-4567).");
            }
        }
    }
}
