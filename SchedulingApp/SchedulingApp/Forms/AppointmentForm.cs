using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SchedulingApp.Database;
using SchedulingApp.Exceptions;
using SchedulingApp.Models;
using SchedulingApp.Services;

namespace SchedulingApp.Forms
{
    public partial class AppointmentForm : Form
    {
        private readonly User _currentUser;
        private readonly AppointmentRepository _appointmentRepo = new AppointmentRepository();
        private readonly CustomerRepository _customerRepo = new CustomerRepository();
        private Appointment _selectedAppointment;

        public AppointmentForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadCustomersDropdown();
            LoadAppointments();
        }

        private void LoadCustomersDropdown()
        {
            try
            {
                List<Customer> customers = _customerRepo.GetAllCustomers();
                cmbCustomer.DataSource = customers;
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load customers: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAppointments()
        {
            try
            {
                List<Appointment> appointments = _appointmentRepo.GetAllAppointments();
                dgvAppointments.DataSource = null;
                dgvAppointments.DataSource = appointments;

                string[] hiddenColumns = { "CustomerId", "UserId", "Description", "Url" };
                foreach (string col in hiddenColumns)
                {
                    if (dgvAppointments.Columns[col] != null)
                    {
                        dgvAppointments.Columns[col].Visible = false;
                    }
                }

                if (dgvAppointments.Columns["Start"] != null)
                    dgvAppointments.Columns["Start"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";

                if (dgvAppointments.Columns["End"] != null)
                    dgvAppointments.Columns["End"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";

                dgvAppointments.ClearSelection();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load appointments: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null || !dgvAppointments.CurrentRow.Selected)
            {
                return;
            }

            var appt = dgvAppointments.CurrentRow.DataBoundItem as Appointment;
            if (appt == null)
            {
                return;
            }

            _selectedAppointment = appt;
            cmbCustomer.SelectedValue = appt.CustomerId;
            txtTitle.Text = appt.Title;
            cmbType.Text = appt.Type;
            txtLocation.Text = appt.Location;
            txtContact.Text = appt.Contact;
            txtUrl.Text = appt.Url;
            txtDescription.Text = appt.Description;
            dtpStart.Value = appt.Start;
            dtpEnd.Value = appt.End;
        }

        private Appointment BuildAppointmentFromInputs()
        {
            int customerId = cmbCustomer.SelectedValue != null
                ? Convert.ToInt32(cmbCustomer.SelectedValue)
                : 0;

            return new Appointment
            {
                AppointmentId = _selectedAppointment != null ? _selectedAppointment.AppointmentId : 0,
                CustomerId = customerId,
                UserId = _currentUser.UserId,
                Title = txtTitle.Text,
                Type = cmbType.Text,
                Location = txtLocation.Text,
                Contact = txtContact.Text,
                Url = txtUrl.Text,
                Description = txtDescription.Text,
                Start = DateTime.SpecifyKind(dtpStart.Value, DateTimeKind.Local),
                End = DateTime.SpecifyKind(dtpEnd.Value, DateTimeKind.Local)
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Appointment newAppt = BuildAppointmentFromInputs();
                ValidationService.ValidateAndTrimAppointment(newAppt);

                if (_appointmentRepo.HasOverlappingAppointment(_currentUser.UserId, newAppt.Start, newAppt.End))
                {
                    throw new SchedulingConflictException(
                        "This appointment overlaps with an existing appointment on your schedule.");
                }

                _appointmentRepo.AddAppointment(newAppt, _currentUser.UserName);

                MessageBox.Show("Appointment scheduled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SchedulingConflictException ex)
            {
                MessageBox.Show(ex.Message, "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to add appointment: {ex.Message}", "Add Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Please select an appointment from the table to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Appointment updatedAppt = BuildAppointmentFromInputs();
                ValidationService.ValidateAndTrimAppointment(updatedAppt);

                if (_appointmentRepo.HasOverlappingAppointment(_currentUser.UserId, updatedAppt.Start, updatedAppt.End, updatedAppt.AppointmentId))
                {
                    throw new SchedulingConflictException(
                        "The updated time overlaps with another appointment on your schedule.");
                }

                _appointmentRepo.UpdateAppointment(updatedAppt, _currentUser.UserName);

                MessageBox.Show("Appointment updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SchedulingConflictException ex)
            {
                MessageBox.Show(ex.Message, "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update appointment: {ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Please select an appointment from the table to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete appointment '{_selectedAppointment.Title}' ({_selectedAppointment.Start:g})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _appointmentRepo.DeleteAppointment(_selectedAppointment.AppointmentId);

                MessageBox.Show("Appointment deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete appointment: {ex.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvAppointments.ClearSelection();
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearFields()
        {
            _selectedAppointment = null;
            if (cmbCustomer.Items.Count > 0)
            {
                cmbCustomer.SelectedIndex = 0;
            }
            txtTitle.Clear();
            cmbType.Text = "Consultation";
            txtLocation.Clear();
            txtContact.Text = _currentUser != null ? _currentUser.UserName : string.Empty;
            txtUrl.Clear();
            txtDescription.Clear();

            // Default to next weekday at 10:00 AM local time
            DateTime defaultStart = DateTime.Today.AddHours(10);
            while (defaultStart.DayOfWeek == DayOfWeek.Saturday || defaultStart.DayOfWeek == DayOfWeek.Sunday)
            {
                defaultStart = defaultStart.AddDays(1);
            }
            dtpStart.Value = defaultStart;
            dtpEnd.Value = defaultStart.AddHours(1);
        }
    }
}
