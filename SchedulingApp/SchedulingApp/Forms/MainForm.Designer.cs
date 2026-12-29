namespace SchedulingApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTimeZone = new System.Windows.Forms.Label();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblAlertStatus = new System.Windows.Forms.Label();
            this.calAppointments = new System.Windows.Forms.MonthCalendar();
            this.rbSelectedDay = new System.Windows.Forms.RadioButton();
            this.rbSelectedMonth = new System.Windows.Forms.RadioButton();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.lblSelectedDate = new System.Windows.Forms.Label();
            this.dgvCalendarAppointments = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendarAppointments)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.Location = new System.Drawing.Point(24, 18);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(166, 30);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, User";
            // 
            // lblTimeZone
            // 
            this.lblTimeZone.AutoSize = true;
            this.lblTimeZone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeZone.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTimeZone.Location = new System.Drawing.Point(28, 52);
            this.lblTimeZone.Name = "lblTimeZone";
            this.lblTimeZone.Size = new System.Drawing.Size(65, 15);
            this.lblTimeZone.TabIndex = 1;
            this.lblTimeZone.Text = "Time Zone";
            // 
            // btnCustomers
            // 
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomers.Location = new System.Drawing.Point(28, 86);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(170, 36);
            this.btnCustomers.TabIndex = 2;
            this.btnCustomers.Text = "Manage Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnAppointments
            // 
            this.btnAppointments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAppointments.Location = new System.Drawing.Point(214, 86);
            this.btnAppointments.Name = "btnAppointments";
            this.btnAppointments.Size = new System.Drawing.Size(185, 36);
            this.btnAppointments.TabIndex = 3;
            this.btnAppointments.Text = "Manage Appointments";
            this.btnAppointments.UseVisualStyleBackColor = true;
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            // 
            // btnReports
            // 
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.Location = new System.Drawing.Point(415, 86);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(140, 36);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(804, 22);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 32);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Exit";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblAlertStatus
            // 
            this.lblAlertStatus.AutoSize = true;
            this.lblAlertStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlertStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblAlertStatus.Location = new System.Drawing.Point(28, 136);
            this.lblAlertStatus.Name = "lblAlertStatus";
            this.lblAlertStatus.Size = new System.Drawing.Size(210, 17);
            this.lblAlertStatus.TabIndex = 6;
            this.lblAlertStatus.Text = "Checking upcoming appointments...";
            // 
            // calAppointments
            // 
            this.calAppointments.Location = new System.Drawing.Point(28, 175);
            this.calAppointments.MaxSelectionCount = 1;
            this.calAppointments.Name = "calAppointments";
            this.calAppointments.TabIndex = 7;
            this.calAppointments.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.calAppointments_DateChanged);
            // 
            // rbSelectedDay
            // 
            this.rbSelectedDay.AutoSize = true;
            this.rbSelectedDay.Checked = true;
            this.rbSelectedDay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSelectedDay.Location = new System.Drawing.Point(28, 355);
            this.rbSelectedDay.Name = "rbSelectedDay";
            this.rbSelectedDay.Size = new System.Drawing.Size(102, 21);
            this.rbSelectedDay.TabIndex = 8;
            this.rbSelectedDay.TabStop = true;
            this.rbSelectedDay.Text = "Selected Day";
            this.rbSelectedDay.UseVisualStyleBackColor = true;
            this.rbSelectedDay.CheckedChanged += new System.EventHandler(this.FilterOption_CheckedChanged);
            // 
            // rbSelectedMonth
            // 
            this.rbSelectedMonth.AutoSize = true;
            this.rbSelectedMonth.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSelectedMonth.Location = new System.Drawing.Point(28, 382);
            this.rbSelectedMonth.Name = "rbSelectedMonth";
            this.rbSelectedMonth.Size = new System.Drawing.Size(118, 21);
            this.rbSelectedMonth.TabIndex = 9;
            this.rbSelectedMonth.Text = "Selected Month";
            this.rbSelectedMonth.UseVisualStyleBackColor = true;
            this.rbSelectedMonth.CheckedChanged += new System.EventHandler(this.FilterOption_CheckedChanged);
            // 
            // rbAll
            // 
            this.rbAll.AutoSize = true;
            this.rbAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbAll.Location = new System.Drawing.Point(28, 409);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new System.Drawing.Size(128, 21);
            this.rbAll.TabIndex = 10;
            this.rbAll.Text = "All Appointments";
            this.rbAll.UseVisualStyleBackColor = true;
            this.rbAll.CheckedChanged += new System.EventHandler(this.FilterOption_CheckedChanged);
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.AutoSize = true;
            this.lblSelectedDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDate.Location = new System.Drawing.Point(280, 175);
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.Size = new System.Drawing.Size(180, 19);
            this.lblSelectedDate.TabIndex = 11;
            this.lblSelectedDate.Text = "Appointments on Selected Day";
            // 
            // dgvCalendarAppointments
            // 
            this.dgvCalendarAppointments.AllowUserToAddRows = false;
            this.dgvCalendarAppointments.AllowUserToDeleteRows = false;
            this.dgvCalendarAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCalendarAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCalendarAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalendarAppointments.Location = new System.Drawing.Point(280, 202);
            this.dgvCalendarAppointments.MultiSelect = false;
            this.dgvCalendarAppointments.Name = "dgvCalendarAppointments";
            this.dgvCalendarAppointments.ReadOnly = true;
            this.dgvCalendarAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCalendarAppointments.Size = new System.Drawing.Size(624, 310);
            this.dgvCalendarAppointments.TabIndex = 12;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(930, 536);
            this.Controls.Add(this.dgvCalendarAppointments);
            this.Controls.Add(this.lblSelectedDate);
            this.Controls.Add(this.rbAll);
            this.Controls.Add(this.rbSelectedMonth);
            this.Controls.Add(this.rbSelectedDay);
            this.Controls.Add(this.calAppointments);
            this.Controls.Add(this.lblAlertStatus);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnAppointments);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.lblTimeZone);
            this.Controls.Add(this.lblWelcome);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Scheduling App - Dashboard";
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendarAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTimeZone;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblAlertStatus;
        private System.Windows.Forms.MonthCalendar calAppointments;
        private System.Windows.Forms.RadioButton rbSelectedDay;
        private System.Windows.Forms.RadioButton rbSelectedMonth;
        private System.Windows.Forms.RadioButton rbAll;
        private System.Windows.Forms.Label lblSelectedDate;
        private System.Windows.Forms.DataGridView dgvCalendarAppointments;
    }
}
