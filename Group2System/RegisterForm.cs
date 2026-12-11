using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CateringSystem;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public class RegisterForm : Form
    {
        private readonly TextBox txtFirstName;
        private readonly TextBox txtLastName;
        private readonly TextBox txtEmail;
        private readonly TextBox txtPassword;
        private readonly TextBox txtConfirmPassword;
        private readonly CheckBox chkShowPassword;
        private readonly Button btnRegister;
        private readonly Button btnCancel;

        public string RegisteredEmail { get; private set; } = string.Empty;

        public RegisterForm()
        {
            Text = "Create TomBites Account";
            Size = new Size(500, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.Maroon
            };
            var lblTitle = new Label
            {
                Text = "Create Your Account",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 22)
            };
            header.Controls.Add(lblTitle);
            Controls.Add(header);

            int y = 100;
            txtFirstName = AddField("FIRST NAME*", 34, y, 200);
            txtLastName = AddField("LAST NAME*", 256, y, 200);
            y += 72;
            txtEmail = AddField("EMAIL ADDRESS*", 34, y, 422);
            y += 72;
            txtPassword = AddField("PASSWORD* (MIN 6 CHARACTERS)", 34, y, 422, isPassword: true);
            y += 72;
            txtConfirmPassword = AddField("CONFIRM PASSWORD*", 34, y, 422, isPassword: true);
            y += 58;

            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(34, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };
            chkShowPassword.CheckedChanged += (_, _) =>
            {
                bool show = chkShowPassword.Checked;
                txtPassword.UseSystemPasswordChar = !show;
                txtConfirmPassword.UseSystemPasswordChar = !show;
            };
            Controls.Add(chkShowPassword);

            y += 46;
            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(34, y),
                Size = new Size(190, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.Maroon,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            btnRegister = new Button
            {
                Text = "Create Account",
                Location = new Point(246, y),
                Size = new Size(210, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.Click += BtnRegister_Click;

            Controls.Add(btnCancel);
            Controls.Add(btnRegister);
            AcceptButton = btnRegister;
        }

        private TextBox AddField(string labelText, int x, int y, int width, bool isPassword = false)
        {
            var lbl = new Label
            {
                Text = labelText,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64)
            };
            var tb = new TextBox
            {
                Location = new Point(x, y + 20),
                Size = new Size(width, 28),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = isPassword
            };
            Controls.Add(lbl);
            Controls.Add(tb);
            return tb;
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                long exists = Convert.ToInt64(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM users WHERE LOWER(email) = @email;",
                    new MySqlParameter("@email", email)));

                if (exists > 0)
                {
                    MessageBox.Show("An account with this email already exists.", "Duplicate Email",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string hashedPassword = PasswordHelper.HashPassword(password);
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO users (first_name, last_name, email, password, Role)
                      VALUES (@fn, @ln, @email, @pwd, 'Customer');",
                    new MySqlParameter("@fn", firstName),
                    new MySqlParameter("@ln", lastName),
                    new MySqlParameter("@email", email),
                    new MySqlParameter("@pwd", hashedPassword));

                RegisteredEmail = email;
                MessageBox.Show("Account created successfully! You can now log in.", "Registration Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to create account: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
