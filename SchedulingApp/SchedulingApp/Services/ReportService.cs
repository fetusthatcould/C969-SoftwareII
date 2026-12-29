using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SchedulingApp.Models;

namespace SchedulingApp.Services
{
    public class AppointmentTypeByMonthRow
    {
        public int Year { get; set; }
        public string Month { get; set; }
        public string AppointmentType { get; set; }
        public int TotalAppointments { get; set; }
    }

    public class UserScheduleRow
    {
        public string UserName { get; set; }
        public string CustomerName { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public class CustomerSummaryRow
    {
        public string CustomerName { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public int TotalAppointments { get; set; }
        public double TotalScheduledHours { get; set; }
    }

    public static class ReportService
    {
        /// <summary>
        /// Report 1: Number of appointment types by month (Generic List + Lambda expressions).
        /// </summary>
        public static List<AppointmentTypeByMonthRow> GetAppointmentTypesByMonth(List<Appointment> appointments)
        {
            return appointments
                .GroupBy(a => new { a.Start.Year, a.Start.Month, Type = a.Type.Trim() })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .ThenBy(g => g.Key.Type)
                .Select(g => new AppointmentTypeByMonthRow
                {
                    Year = g.Key.Year,
                    Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key.Month),
                    AppointmentType = g.Key.Type,
                    TotalAppointments = g.Count()
                })
                .ToList();
        }

        /// <summary>
        /// Report 2: Schedule for each user (Generic List + Lambda expressions).
        /// </summary>
        public static List<UserScheduleRow> GetScheduleForEachUser(List<Appointment> appointments)
        {
            return appointments
                .OrderBy(a => a.UserName)
                .ThenBy(a => a.Start)
                .Select(a => new UserScheduleRow
                {
                    UserName = a.UserName,
                    CustomerName = a.CustomerName,
                    Title = a.Title,
                    Type = a.Type,
                    Location = a.Location,
                    Start = a.Start,
                    End = a.End
                })
                .ToList();
        }

        /// <summary>
        /// Report 3 (Additional Report): Appointment count and total scheduled hours per customer
        /// (Nongeneric ArrayList + Lambda expressions).
        /// </summary>
        public static ArrayList GetCustomerAppointmentSummary(List<Appointment> appointments, List<Customer> customers)
        {
            var summaryList = new ArrayList();

            var orderedCustomers = customers.OrderBy(c => c.CustomerName).ToList();

            foreach (Customer customer in orderedCustomers)
            {
                List<Appointment> customerAppointments = appointments
                    .Where(a => a.CustomerId == customer.CustomerId)
                    .ToList();

                double totalHours = Math.Round(
                    customerAppointments.Sum(a => (a.End - a.Start).TotalHours),
                    2);

                summaryList.Add(new CustomerSummaryRow
                {
                    CustomerName = customer.CustomerName,
                    City = customer.City,
                    Country = customer.Country,
                    TotalAppointments = customerAppointments.Count,
                    TotalScheduledHours = totalHours
                });
            }

            return summaryList;
        }
    }
}
