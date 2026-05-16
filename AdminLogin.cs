using System;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace messFeedback2
{
    public partial class AdminLogin : Form
    {
        public string? LoggedInUsername { get; private set; }

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Enter email and password", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hash = ComputeHash(password);
            var username = DbHelper.AuthenticateAdmin(email, hash);
            if (username != null)
            {
                LoggedInUsername = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid credentials. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            using (var signup = new AdminSignup())
            {
                if (signup.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Signup successful. You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private static string ComputeHash(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bs = Encoding.UTF8.GetBytes(input);
                var hash = sha.ComputeHash(bs);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
