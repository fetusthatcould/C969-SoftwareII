using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SchedulingApp.Models;

namespace SchedulingApp.Database
{
    public class AppointmentRepository
    {
        public List<Appointment> GetAllAppointments()
        {
            var appointments = new List<Appointment>();

            const string query = @"
                SELECT a.appointmentId, a.customerId, c.customerName,
                       a.userId, u.userName,
                       a.title, a.description, a.location, a.contact, a.type, a.url,
                       a.start, a.end
                FROM appointment a
                INNER JOIN customer c ON a.customerId = c.customerId
                INNER JOIN user u ON a.userId = u.userId
                ORDER BY a.start ASC;";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    appointments.Add(MapAppointment(reader));
                }
            }

            return appointments;
        }

        public List<Appointment> GetUpcomingAppointmentsWithinMinutes(int userId, int minutes)
        {
            var upcoming = new List<Appointment>();

            const string query = @"
                SELECT a.appointmentId, a.customerId, c.customerName,
                       a.userId, u.userName,
                       a.title, a.description, a.location, a.contact, a.type, a.url,
                       a.start, a.end
                FROM appointment a
                INNER JOIN customer c ON a.customerId = c.customerId
                INNER JOIN user u ON a.userId = u.userId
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
                        upcoming.Add(MapAppointment(reader));
                    }
                }
            }

            return upcoming;
        }

        public bool HasOverlappingAppointment(int userId, DateTime startLocal, DateTime endLocal, int? excludeAppointmentId = null)
        {
            DateTime startUtc = DateTime.SpecifyKind(startLocal, DateTimeKind.Local).ToUniversalTime();
            DateTime endUtc = DateTime.SpecifyKind(endLocal, DateTimeKind.Local).ToUniversalTime();

            string query = @"
                SELECT COUNT(*)
                FROM appointment
                WHERE userId = @userId
                  AND start < @endUtc
                  AND end > @startUtc";

            if (excludeAppointmentId.HasValue)
            {
                query += " AND appointmentId <> @excludeId";
            }

            query += ";";

            using (var conn = DbConnection.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@startUtc", startUtc);
                cmd.Parameters.AddWithValue("@endUtc", endUtc);

                if (excludeAppointmentId.HasValue)
                {
                    cmd.Parameters.AddWithValue("@excludeId", excludeAppointmentId.Value);
                }

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public void AddAppointment(Appointment appt, string currentUserName)
        {
            DateTime startUtc = DateTime.SpecifyKind(appt.Start, DateTimeKind.Local).ToUniversalTime();
            DateTime endUtc = DateTime.SpecifyKind(appt.End, DateTimeKind.Local).ToUniversalTime();

            const string query = @"
                INSERT INTO appointment
                    (customerId, userId, title, description, location, contact, type, url, start, end, createDate, createdBy, lastUpdateBy)
                VALUES
                    (@customerId, @userId, @title, @description, @location, @contact, @type, @url, @startUtc, @endUtc, UTC_TIMESTAMP(), @user, @user);
                SELECT LAST_INSERT_ID();";

            try
            {
                using (var conn = DbConnection.GetConnection())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", appt.CustomerId);
                    cmd.Parameters.AddWithValue("@userId", appt.UserId);
                    cmd.Parameters.AddWithValue("@title", appt.Title);
                    cmd.Parameters.AddWithValue("@description", appt.Description);
                    cmd.Parameters.AddWithValue("@location", appt.Location);
                    cmd.Parameters.AddWithValue("@contact", appt.Contact);
                    cmd.Parameters.AddWithValue("@type", appt.Type);
                    cmd.Parameters.AddWithValue("@url", appt.Url);
                    cmd.Parameters.AddWithValue("@startUtc", startUtc);
                    cmd.Parameters.AddWithValue("@endUtc", endUtc);
                    cmd.Parameters.AddWithValue("@user", currentUserName);

                    appt.AppointmentId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Database error while adding appointment: " + ex.Message, ex);
            }
        }

        public void UpdateAppointment(Appointment appt, string currentUserName)
        {
            DateTime startUtc = DateTime.SpecifyKind(appt.Start, DateTimeKind.Local).ToUniversalTime();
            DateTime endUtc = DateTime.SpecifyKind(appt.End, DateTimeKind.Local).ToUniversalTime();

            const string query = @"
                UPDATE appointment
                SET customerId = @customerId,
                    userId = @userId,
                    title = @title,
                    description = @description,
                    location = @location,
                    contact = @contact,
                    type = @type,
                    url = @url,
                    start = @startUtc,
                    end = @endUtc,
                    lastUpdateBy = @user
                WHERE appointmentId = @appointmentId;";

            try
            {
                using (var conn = DbConnection.GetConnection())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", appt.CustomerId);
                    cmd.Parameters.AddWithValue("@userId", appt.UserId);
                    cmd.Parameters.AddWithValue("@title", appt.Title);
                    cmd.Parameters.AddWithValue("@description", appt.Description);
                    cmd.Parameters.AddWithValue("@location", appt.Location);
                    cmd.Parameters.AddWithValue("@contact", appt.Contact);
                    cmd.Parameters.AddWithValue("@type", appt.Type);
                    cmd.Parameters.AddWithValue("@url", appt.Url);
                    cmd.Parameters.AddWithValue("@startUtc", startUtc);
                    cmd.Parameters.AddWithValue("@endUtc", endUtc);
                    cmd.Parameters.AddWithValue("@user", currentUserName);
                    cmd.Parameters.AddWithValue("@appointmentId", appt.AppointmentId);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Database error while updating appointment: " + ex.Message, ex);
            }
        }

        public void DeleteAppointment(int appointmentId)
        {
            const string query = "DELETE FROM appointment WHERE appointmentId = @appointmentId;";

            try
            {
                using (var conn = DbConnection.GetConnection())
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@appointmentId", appointmentId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Database error while deleting appointment: " + ex.Message, ex);
            }
        }

        private Appointment MapAppointment(MySqlDataReader reader)
        {
            DateTime startUtc = DateTime.SpecifyKind(reader.GetDateTime("start"), DateTimeKind.Utc);
            DateTime endUtc = DateTime.SpecifyKind(reader.GetDateTime("end"), DateTimeKind.Utc);

            return new Appointment
            {
                AppointmentId = reader.GetInt32("appointmentId"),
                CustomerId = reader.GetInt32("customerId"),
                CustomerName = reader.GetString("customerName"),
                UserId = reader.GetInt32("userId"),
                UserName = reader.GetString("userName"),
                Title = reader.GetString("title"),
                Description = reader.GetString("description"),
                Location = reader.GetString("location"),
                Contact = reader.GetString("contact"),
                Type = reader.GetString("type"),
                Url = reader.GetString("url"),
                Start = startUtc.ToLocalTime(),
                End = endUtc.ToLocalTime()
            };
        }
    }
}
