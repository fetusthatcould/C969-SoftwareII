using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SchedulingApp.Database;
using SchedulingApp.Models;
using SchedulingApp.Services;

namespace SchedulingApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly AppointmentRepository _appointmentRepo = new AppointmentRepository();
        private List<Appointment> _allAppointments = new List<Appointment>();

        public MainForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            lblWelcome.Text = $"Welcome, {_currentUser.UserName}";
            lblTimeZone.Text = LocalizationService.GetUserLocationDisplay();

            LoadCalendarAppointments();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            CheckUpcomingAppointments();
        }

        private void CheckUpcomingAppointments()
        {
            try
            {
                List<Appointment> upcoming = _appointmentRepo
                    .GetUpcomingAppointmentsWithinMinutes(_currentUser.UserId, 15);

                if (upcoming.Count == 0)
                {
                    lblAlertStatus.Text = "No appointments starting within the next 15 minutes.";
                    return;
                }

                var sb = new StringBuilder();
                sb.AppendLine("You have an upcoming appointment within 15 minutes:");
                sb.AppendLine();

                foreach (Appointment appt in upcoming)
                {
                    sb.AppendLine($"• {appt.Title} ({appt.Type}) with {appt.CustomerName}");
                    sb.AppendLine($"  Starts at: {appt.Start:g} (Local Time)");
                }

                lblAlertStatus.Text = $"Upcoming alert: {upcoming.Count} appointment(s) within 15 minutes.";

                MessageBox.Show(
                    sb.ToString(),
                    "Upcoming Appointment Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to check upcoming appointments: {ex.Message}",
                    "Alert Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoadCalendarAppointments()
        {
            try
            {
                _allAppointments = _appointmentRepo.GetAllAppointments();

                // Bold every date on the calendar that has at least one appointment
                DateTime[] appointmentDates = _allAppointments
                    .Select(a => a.Start.Date)
                    .Distinct()
                    .ToArray();

                calAppointments.BoldedDates = appointmentDates;
                ApplyCalendarFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load calendar appointments: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ApplyCalendarFilter()
        {
            DateTime selectedDate = calAppointments.SelectionStart.Date;
            List<Appointment> filtered;

            if (rbSelectedDay.Checked)
            {
                filtered = _allAppointments
                    .Where(a => a.Start.Date == selectedDate)
                    .OrderBy(a => a.Start)
                    .ToList();

                lblSelectedDate.Text = $"Appointments on {selectedDate:dddd, MMMM d, yyyy} ({filtered.Count})";
            }
            else if (rbSelectedMonth.Checked)
            {
                filtered = _allAppointments
                    .Where(a => a.Start.Year == selectedDate.Year && a.Start.Month == selectedDate.Month)
                    .OrderBy(a => a.Start)
                    .ToList();

                lblSelectedDate.Text = $"Appointments in {selectedDate:MMMM yyyy} ({filtered.Count})";
            }
            else
            {
                filtered = _allAppointments
                    .OrderBy(a => a.Start)
                    .ToList();

                lblSelectedDate.Text = $"All Appointments ({filtered.Count})";
            }

            dgvCalendarAppointments.DataSource = null;
            dgvCalendarAppointments.DataSource = filtered;

            string[] hiddenColumns = { "CustomerId", "UserId", "Description", "Url", "Contact" };
            foreach (string col in hiddenColumns)
            {
                if (dgvCalendarAppointments.Columns[col] != null)
                {
                    dgvCalendarAppointments.Columns[col].Visible = false;
                }
            }

            if (dgvCalendarAppointments.Columns["Start"] != null)
                dgvCalendarAppointments.Columns["Start"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";

            if (dgvCalendarAppointments.Columns["End"] != null)
                dgvCalendarAppointments.Columns["End"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";

            dgvCalendarAppointments.ClearSelection();
        }

        private void calAppointments_DateChanged(object sender, DateRangeEventArgs e)
        {
            ApplyCalendarFilter();
        }

        private void FilterOption_CheckedChanged(object sender, EventArgs e)
        {
            ApplyCalendarFilter();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using (var customerForm = new CustomerForm(_currentUser))
            {
                customerForm.ShowDialog();
            }

            // Refresh in case deleting a customer removed linked appointments
            LoadCalendarAppointments();
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using (var appointmentForm = new AppointmentForm(_currentUser))
            {
                appointmentForm.ShowDialog();
            }

            // Refresh calendar bolded dates and grid immediately
            LoadCalendarAppointments();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (var reportsForm = new ReportsForm())
            {
                reportsForm.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
