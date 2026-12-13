using System;
using System.Windows.Forms;
using SchedulingApp.Forms;

namespace SchedulingApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Temporary verification until MainForm is added in Commit 3
                    MessageBox.Show($"Welcome, {loginForm.LoggedInUser.UserName}!");
                }
            }
        }
    }
}