using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SchedulingApp.Models;

namespace SchedulingApp.Database
{
    public class AppointmentRepository
    {
        public List<Appointment> GetUpcomingAppointmentsWithinMinutes(int userId, int minutes)
        {
            var upcoming = new List<Appointment>();

            const string query = @"
                SELECT a.appointmentId, a.customerId, c.customerName, a.userId,
                       a.title, a.description, a.location, a.contact, a.type, a.url,
                       a.start, a.end
                FROM appointment a
                INNER JOIN customer c ON a.customerId = c.customerId
                WHERE a.userId = @userId
                  AND a.start >= @nowUtc
                  AND a.start <= @windowEndUtc
                ORDER BY a.start ASC;";

            DateTime nowUtc = DateTime.UtcNow;
            DateTime windowEndUtc = nowUtc.AddMinutes(minutes);

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@nowUtc", nowUtc);
                cmd.Parameters.AddWithValue("@windowEndUtc", windowEndUtc);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime startUtc = DateTime.SpecifyKind(reader.GetDateTime("start"), DateTimeKind.Utc);
                        DateTime endUtc = DateTime.SpecifyKind(reader.GetDateTime("end"), DateTimeKind.Utc);

                        upcoming.Add(new Appointment
                        {
                            AppointmentId = reader.GetInt32("appointmentId"),
                            CustomerId = reader.GetInt32("customerId"),
                            CustomerName = reader.GetString("customerName"),
                            UserId = reader.GetInt32("userId"),
                            Title = reader.GetString("title"),
                            Description = reader.GetString("description"),
                            Location = reader.GetString("location"),
                            Contact = reader.GetString("contact"),
                            Type = reader.GetString("type"),
                            Url = reader.GetString("url"),
                            Start = startUtc.ToLocalTime(),
                            End = endUtc.ToLocalTime()
                        });
                    }
                }
            }

            return upcoming;
        }
    }
}