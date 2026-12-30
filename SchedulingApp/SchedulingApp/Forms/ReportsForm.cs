using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using SchedulingApp.Database;
using SchedulingApp.Models;
using SchedulingApp.Services;

namespace SchedulingApp.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly AppointmentRepository _appointmentRepo = new AppointmentRepository();
        private readonly CustomerRepository _customerRepo = new CustomerRepository();

        public ReportsForm()
        {
            InitializeComponent();
            cmbReportType.SelectedIndex = 0;
            GenerateSelectedReport();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateSelectedReport();
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerateSelectedReport();
        }

        private void GenerateSelectedReport()
        {
            Cursor = Cursors.WaitCursor;

            try
            {
                List<Appointment> appointments = _appointmentRepo.GetAllAppointments();
                dgvReport.DataSource = null;

                switch (cmbReportType.SelectedIndex)
                {
                    case 0:
                        List<AppointmentTypeByMonthRow> typeRows =
                            ReportService.GetAppointmentTypesByMonth(appointments);
                        dgvReport.DataSource = typeRows;
                        lblReportSummary.Text = $"Showing {typeRows.Count} month/type group(s) across {appointments.Count} total appointment(s).";
                        break;

                    case 1:
                        List<UserScheduleRow> scheduleRows =
                            ReportService.GetScheduleForEachUser(appointments);
                        dgvReport.DataSource = scheduleRows;

                        if (dgvReport.Columns["Start"] != null)
                            dgvReport.Columns["Start"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";

                        if (dgvReport.Columns["End"] != null)
                            dgvReport.Columns["End"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";

                        lblReportSummary.Text = $"Showing {scheduleRows.Count} scheduled appointment(s) ordered by user (Local Time).";
                        break;

                    case 2:
                        List<Customer> customers = _customerRepo.GetAllCustomers();
                        ArrayList customerRows =
                            ReportService.GetCustomerAppointmentSummary(appointments, customers);
                        dgvReport.DataSource = customerRows;
                        lblReportSummary.Text = $"Showing appointment totals and scheduled hours for {customerRows.Count} customer(s).";
                        break;
                }

                lblReportSummary.Text += $"  (Last refreshed: {DateTime.Now:h:mm:ss tt})";
                dgvReport.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to generate report: {ex.Message}",
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
