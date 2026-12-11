using System;
using System.Drawing;
using System.Windows.Forms;
using CateringSystem;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public partial class LoginForm : Form
    {
        private CheckBox chkShowPassword = null!;

        public LoginForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            txtPassword.UseSystemPasswordChar = true;
            AcceptButton = btnLogin;

            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(115, 336),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(64, 64, 64)
            };
            chkShowPassword.CheckedChanged += (_, _) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };
            panel3.Controls.Add(chkShowPassword);

            button2.Cursor = Cursors.Hand;
            btnLogin.Cursor = Cursors.Hand;
            button3.Cursor = Cursors.Hand;
            UiHelper.AddCloseButton(panel2, rightMargin: 24, top: 24);
        }

        public void ResetInputs()
        {
            txtEmail.Clear();
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            txtEmail.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtEmail.Focus();
        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your email and password.", "Login Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetOpenConnection();
                const string query = @"SELECT user_id, first_name, last_name, email, password, Role
                                       FROM users
                                       WHERE LOWER(email) = @email
                                       LIMIT 1;";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", email);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Incorrect email or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtEmail.SelectAll();
                    txtEmail.Focus();
                    return;
                }

                string savedPassword = reader["password"]?.ToString() ?? string.Empty;
                if (!PasswordHelper.VerifyPassword(password, savedPassword))
                {
                    MessageBox.Show("Incorrect email or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                int userId = Convert.ToInt32(reader["user_id"]);
                string firstName = reader["first_name"]?.ToString() ?? string.Empty;
                string lastName = reader["last_name"]?.ToString() ?? string.Empty;
                string userEmail = reader["email"]?.ToString() ?? email;
                string role = reader["Role"]?.ToString()?.Trim() ?? string.Empty;

                UserSession.SetUser(userId, firstName, lastName, userEmail, role);
                UserSession.MainLoginForm = this;

                MessageBox.Show(
                    $"Login Successful! Welcome, {UserSession.FullName}!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Form dashboard = role.ToLowerInvariant() switch
                {
                    "superadmin" => new SuperAdminDashboard(),
                    "admin" => new AdminDashboard(),
                    _ => new Form2()
                };

                ResetInputs();
                Hide();
                dashboard.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            using var registerForm = new RegisterForm();
            if (registerForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(registerForm.RegisteredEmail))
            {
                txtEmail.Text = registerForm.RegisteredEmail;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            UserSession.SetGuest();
            UserSession.MainLoginForm = this;
            ResetInputs();
            Hide();
            var customerPortal = new Form2();
            customerPortal.Show();
        }
    }
}
