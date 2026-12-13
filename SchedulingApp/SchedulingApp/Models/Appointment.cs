using System;

namespace SchedulingApp.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } // Useful for display in DataGridView
        public int UserId { get; set; }
        public string UserName { get; set; }     // Useful for User Schedule report
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string Contact { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public DateTime Start { get; set; }      // Always stored in UTC in DB, Local in UI
        public DateTime End { get; set; }
    }
}