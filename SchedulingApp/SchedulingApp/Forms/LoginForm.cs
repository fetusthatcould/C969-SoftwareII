using System;
using System.Windows.Forms;
using SchedulingApp.Database;
using SchedulingApp.Models;
using SchedulingApp.Services;

namespace SchedulingApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        // Exposes the authenticated user to Program.cs / MainForm
        public User LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            Text = LocalizationService.GetText("FormTitle");
            lblHeader.Text = LocalizationService.GetText("Header");
            lblUsername.Text = LocalizationService.GetText("Username");
            lblPassword.Text = LocalizationService.GetText("Password");
            btnLogin.Text = LocalizationService.GetText("LoginButton");
            btnExit.Text = LocalizationService.GetText("ExitButton");
            lblLocation.Text = LocalizationService.GetText("LocationPrefix")
                             + LocalizationService.GetUserLocationDisplay();
            lblError.Text = string.Empty;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = LocalizationService.GetText("EmptyFieldsError");
                return;
            }

            try
            {
                User user = _userRepo.Authenticate(username, password);

                if (user == null)
                {
                    lblError.Text = LocalizationService.GetText("InvalidCredentialsError");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Record successful login to Login_History.txt
                LogService.LogLogin(user.UserName);

                LoggedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
               // MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Actual Error");
                lblError.Text = LocalizationService.GetText("DatabaseError");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}