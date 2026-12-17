using System;
using System.Collections.Generic;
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

        public MainForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            lblWelcome.Text = $"Welcome, {_currentUser.UserName}";
            lblTimeZone.Text = LocalizationService.GetUserLocationDisplay();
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

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using (var customerForm = new CustomerForm(_currentUser))
            {
                customerForm.ShowDialog();
            }
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using (var appointmentForm = new AppointmentForm(_currentUser))
            {
                appointmentForm.ShowDialog();
            }
        }


        private void btnReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports will be wired up in Commit 7.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}