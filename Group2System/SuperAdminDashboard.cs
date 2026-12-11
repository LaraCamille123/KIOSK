using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CateringSystem;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public partial class SuperAdminDashboard : Form
    {
        private bool _isLoggingOut;

        // Home KPI labels
        private Label lblKpiUsers = null!;
        private Label lblKpiBookings = null!;
        private Label lblKpiPending = null!;
        private Label lblKpiRevenue = null!;

        // Accounts tab
        private DataGridView dgvAccounts = null!;
        private int? _selectedUserId;
        private TextBox txtAccSearch = null!;
        private ComboBox cmbAccRoleFilter = null!;
        private TextBox txtAccFirstName = null!;
        private TextBox txtAccLastName = null!;
        private TextBox txtAccEmail = null!;
        private ComboBox cmbAccRole = null!;
        private TextBox txtAccPassword = null!;

        // Bookings tab
        private DataGridView dgvAllBookings = null!;
        private TextBox txtBookSearch = null!;
        private ComboBox cmbBookStatusFilter = null!;
        private TextBox txtBookNote = null!;

        // Reports tab
        private DateTimePicker dtpReportFrom = null!;
        private DateTimePicker dtpReportTo = null!;
        private Label lblRepBookings = null!;
        private Label lblRepGuests = null!;
        private Label lblRepConfirmedRev = null!;
        private Label lblRepPendingRev = null!;
        private DataGridView dgvReportPackages = null!;
        private DataGridView dgvReportStatus = null!;

        public SuperAdminDashboard()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            UiHelper.HideTabHeaders(tabControl1);
            FormClosed += SuperAdminDashboard_FormClosed;

            SetupHeaderAndSidebar();
            BuildHomeTab();
            BuildAccountsTab();
            BuildBookingsTab();
            BuildReportsTab();

            LoadHomeDashboard();
            LoadAccounts();
            LoadAllBookings();
            LoadReports();
        }

        private void SuperAdminDashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
                Application.Exit();
        }

        private void SetupHeaderAndSidebar()
        {
            var lblAdminHeader = new Label
            {
                Text = "SUPERADMIN DASHBOARD",
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(22, 34),
                AutoSize = true
            };
            panel3.Controls.Add(lblAdminHeader);

            var lblUser = new Label
            {
                Text = $"Signed in as: {UserSession.FullName} (SuperAdmin)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(220, 34),
                AutoSize = true
            };
            panel2.Controls.Add(lblUser);

            var btnLogout = new Button
            {
                Text = "Log Out",
                Location = new Point(1240, 22),
                Size = new Size(135, 46),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.Click += (_, _) =>
            {
                _isLoggingOut = true;
                UserSession.ReturnToLogin(this);
            };
            panel2.Controls.Add(btnLogout);
            UiHelper.AddCloseButton(panel2, rightMargin: 18, top: 24);

            foreach (Button btn in new[] { button1, button2, button3, button4 })
            {
                btn.BackColor = Color.SeaShell;
                btn.ForeColor = Color.Maroon;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }
        }

        // ==================== TAB 1: HOME ====================
        private void BuildHomeTab()
        {
            tabPage1.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "System Overview",
                Font = new Font("Times New Roman", 20F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(28, 18),
                AutoSize = true
            };

            var btnRefresh = new Button
            {
                Text = "Refresh Overview",
                Location = new Point(1040, 20),
                Size = new Size(150, 36),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (_, _) => LoadHomeDashboard();

            lblKpiUsers = CreateKpiCard(tabPage1, "Total Accounts", "0", 28, 70, Color.Maroon);
            lblKpiBookings = CreateKpiCard(tabPage1, "Total Bookings", "0", 320, 70, Color.FromArgb(120, 40, 40));
            lblKpiPending = CreateKpiCard(tabPage1, "Pending Inquiries", "0", 612, 70, Color.DarkGoldenrod);
            lblKpiRevenue = CreateKpiCard(tabPage1, "Confirmed Revenue", "₱0.00", 904, 70, Color.DarkGreen);

            var lblRecent = new Label
            {
                Text = "Recent Event Bookings",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64),
                Location = new Point(28, 195),
                AutoSize = true
            };

            dataGridView1.Location = new Point(28, 226);
            dataGridView1.Size = new Size(1162, 365);
            UiHelper.StyleGrid(dataGridView1);

            tabPage1.Controls.AddRange(new Control[] { lblTitle, btnRefresh, lblRecent });
        }

        private static Label CreateKpiCard(Control parent, string title, string initialValue, int x, int y, Color accent)
        {
            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(275, 105),
                BackColor = Color.Snow,
                BorderStyle = BorderStyle.FixedSingle
            };

            var stripe = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = accent
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(22, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.DimGray
            };

            var lblValue = new Label
            {
                Text = initialValue,
                Location = new Point(22, 46),
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = accent
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            parent.Controls.Add(card);
            return lblValue;
        }

        private void LoadHomeDashboard()
        {
            try
            {
                long totalUsers = Convert.ToInt64(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM users;"));
                long totalBookings = Convert.ToInt64(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM bookings;"));
                long pendingCount = Convert.ToInt64(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM bookings WHERE status = 'Pending';"));
                decimal confirmedRev = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(
                    "SELECT COALESCE(SUM(estimated_total), 0) FROM bookings WHERE status IN ('Confirmed', 'Completed');"));

                lblKpiUsers.Text = totalUsers.ToString();
                lblKpiBookings.Text = totalBookings.ToString();
                lblKpiPending.Text = pendingCount.ToString();
                lblKpiRevenue.Text = $"₱{confirmedRev:N2}";

                dataGridView1.DataSource = DatabaseHelper.ExecuteDataTable(
                    @"SELECT booking_id AS `ID`,
                             full_name AS `Customer`,
                             event_type AS `Event`,
                             DATE_FORMAT(event_date, '%Y-%m-%d') AS `Event Date`,
                             estimated_guests AS `Guests`,
                             catering_package AS `Package`,
                             venue_location AS `Venue`,
                             CONCAT('₱', FORMAT(estimated_total, 2)) AS `Total`,
                             status AS `Status`
                      FROM bookings
                      ORDER BY booking_id DESC
                      LIMIT 25;");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading overview: " + ex.Message);
            }
        }

        // ==================== TAB 2: ACCOUNTS ====================
        private void BuildAccountsTab()
        {
            tabPage2.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "User & Admin Account Management",
                Font = new Font("Times New Roman", 18F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(24, 16),
                AutoSize = true
            };

            txtAccSearch = new TextBox
            {
                Location = new Point(24, 58),
                Size = new Size(250, 27),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Search name or email..."
            };
            txtAccSearch.TextChanged += (_, _) => LoadAccounts();

            cmbAccRoleFilter = new ComboBox
            {
                Location = new Point(290, 58),
                Size = new Size(150, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAccRoleFilter.Items.AddRange(new object[] { "All Roles", "Customer", "Admin", "SuperAdmin" });
            cmbAccRoleFilter.SelectedIndex = 0;
            cmbAccRoleFilter.SelectedIndexChanged += (_, _) => LoadAccounts();

            var btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(455, 56),
                Size = new Size(100, 30),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (_, _) => LoadAccounts();

            dgvAccounts = new DataGridView
            {
                Location = new Point(24, 98),
                Size = new Size(760, 495)
            };
            UiHelper.StyleGrid(dgvAccounts);
            dgvAccounts.CellClick += (_, _) =>
            {
                if (dgvAccounts.SelectedRows.Count == 0) return;
                var r = dgvAccounts.SelectedRows[0];
                _selectedUserId = Convert.ToInt32(r.Cells["ID"].Value);
                txtAccFirstName.Text = r.Cells["First Name"].Value?.ToString() ?? "";
                txtAccLastName.Text = r.Cells["Last Name"].Value?.ToString() ?? "";
                txtAccEmail.Text = r.Cells["Email"].Value?.ToString() ?? "";
                string role = r.Cells["Role"].Value?.ToString() ?? "Customer";
                if (string.IsNullOrWhiteSpace(role)) role = "Customer";
                cmbAccRole.SelectedItem = cmbAccRole.Items.Contains(role) ? role : "Customer";
                txtAccPassword.Clear();
            };

            var editor = new Panel
            {
                Location = new Point(804, 58),
                Size = new Size(396, 535),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Snow
            };

            var lblEd = new Label
            {
                Text = "Account Editor",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(18, 14),
                AutoSize = true
            };
            editor.Controls.Add(lblEd);

            int y = 50;
            txtAccFirstName = AddLabeledBox(editor, "First Name*", 18, ref y, 355);
            txtAccLastName = AddLabeledBox(editor, "Last Name*", 18, ref y, 355);
            txtAccEmail = AddLabeledBox(editor, "Email Address*", 18, ref y, 355);

            var lblRole = new Label { Text = "Role*", Location = new Point(18, y), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            cmbAccRole = new ComboBox { Location = new Point(18, y + 19), Size = new Size(355, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAccRole.Items.AddRange(new object[] { "Customer", "Admin", "SuperAdmin" });
            cmbAccRole.SelectedIndex = 0;
            editor.Controls.Add(lblRole);
            editor.Controls.Add(cmbAccRole);
            y += 56;

            txtAccPassword = AddLabeledBox(editor, "Password (required for new; optional to reset)", 18, ref y, 355, isPassword: true);
            y += 12;

            var btnCreate = new Button { Text = "Create", Location = new Point(18, y), Size = new Size(82, 40), BackColor = Color.Maroon, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            var btnUpdate = new Button { Text = "Update", Location = new Point(109, y), Size = new Size(82, 40), BackColor = Color.SeaShell, ForeColor = Color.Maroon, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            var btnDelete = new Button { Text = "Delete", Location = new Point(200, y), Size = new Size(82, 40), BackColor = Color.SeaShell, ForeColor = Color.Maroon, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            var btnClear = new Button { Text = "Clear", Location = new Point(291, y), Size = new Size(82, 40), BackColor = Color.White, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };

            btnCreate.Click += BtnCreateAccount_Click;
            btnUpdate.Click += BtnUpdateAccount_Click;
            btnDelete.Click += BtnDeleteAccount_Click;
            btnClear.Click += (_, _) => ClearAccountEditor();

            editor.Controls.AddRange(new Control[] { btnCreate, btnUpdate, btnDelete, btnClear });
            tabPage2.Controls.AddRange(new Control[] { lblTitle, txtAccSearch, cmbAccRoleFilter, btnRefresh, dgvAccounts, editor });
        }

        private static TextBox AddLabeledBox(Panel parent, string label, int x, ref int y, int width, bool isPassword = false)
        {
            var lbl = new Label { Text = label, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            var tb = new TextBox { Location = new Point(x, y + 19), Size = new Size(width, 27), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = isPassword };
            parent.Controls.Add(lbl);
            parent.Controls.Add(tb);
            y += 56;
            return tb;
        }

        private void ClearAccountEditor()
        {
            _selectedUserId = null;
            txtAccFirstName.Clear();
            txtAccLastName.Clear();
            txtAccEmail.Clear();
            txtAccPassword.Clear();
            cmbAccRole.SelectedIndex = 0;
            dgvAccounts.ClearSelection();
        }

        private void LoadAccounts()
        {
            try
            {
                string search = txtAccSearch.Text.Trim();
                string roleFilter = cmbAccRoleFilter.SelectedItem?.ToString() ?? "All Roles";

                var conditions = new List<string>();
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(search))
                {
                    conditions.Add("(first_name LIKE @s OR last_name LIKE @s OR email LIKE @s)");
                    parameters.Add(new MySqlParameter("@s", $"%{search}%"));
                }

                if (roleFilter == "Customer")
                {
                    conditions.Add("(Role = '' OR LOWER(Role) IN ('customer', 'user'))");
                }
                else if (roleFilter != "All Roles")
                {
                    conditions.Add("LOWER(Role) = LOWER(@r)");
                    parameters.Add(new MySqlParameter("@r", roleFilter));
                }

                string where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
                string sql = $@"SELECT user_id AS `ID`,
                                       first_name AS `First Name`,
                                       last_name AS `Last Name`,
                                       email AS `Email`,
                                       CASE WHEN Role = '' THEN 'Customer' ELSE Role END AS `Role`,
                                       DATE_FORMAT(created_at, '%Y-%m-%d %H:%i') AS `Created`
                                FROM users
                                {where}
                                ORDER BY user_id DESC;";

                dgvAccounts.DataSource = DatabaseHelper.ExecuteDataTable(sql, parameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading accounts: " + ex.Message);
            }
        }

        private void BtnCreateAccount_Click(object? sender, EventArgs e)
        {
            string fn = txtAccFirstName.Text.Trim();
            string ln = txtAccLastName.Text.Trim();
            string email = txtAccEmail.Text.Trim().ToLowerInvariant();
            string role = cmbAccRole.SelectedItem?.ToString() ?? "Customer";
            string pwd = txtAccPassword.Text;

            if (string.IsNullOrEmpty(fn) || string.IsNullOrEmpty(ln) || string.IsNullOrEmpty(email) || pwd.Length < 6)
            {
                MessageBox.Show("Provide First Name, Last Name, valid Email, and Password (min 6 chars).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                long exists = Convert.ToInt64(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM users WHERE LOWER(email) = @e;", new MySqlParameter("@e", email)));
                if (exists > 0)
                {
                    MessageBox.Show("An account with that email already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO users (first_name, last_name, email, password, Role) VALUES (@fn, @ln, @em, @pw, @rl);",
                    new MySqlParameter("@fn", fn),
                    new MySqlParameter("@ln", ln),
                    new MySqlParameter("@em", email),
                    new MySqlParameter("@pw", PasswordHelper.HashPassword(pwd)),
                    new MySqlParameter("@rl", role));

                ClearAccountEditor();
                LoadAccounts();
                LoadHomeDashboard();
                MessageBox.Show("Account created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error creating account: " + ex.Message); }
        }

        private void BtnUpdateAccount_Click(object? sender, EventArgs e)
        {
            if (!_selectedUserId.HasValue)
            {
                MessageBox.Show("Select an account from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fn = txtAccFirstName.Text.Trim();
            string ln = txtAccLastName.Text.Trim();
            string email = txtAccEmail.Text.Trim().ToLowerInvariant();
            string role = cmbAccRole.SelectedItem?.ToString() ?? "Customer";
            string newPwd = txtAccPassword.Text;

            if (string.IsNullOrEmpty(fn) || string.IsNullOrEmpty(ln) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter valid First Name, Last Name, and Email.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(newPwd) && newPwd.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(newPwd))
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE users SET first_name=@fn, last_name=@ln, email=@em, Role=@rl WHERE user_id=@id;",
                        new MySqlParameter("@fn", fn),
                        new MySqlParameter("@ln", ln),
                        new MySqlParameter("@em", email),
                        new MySqlParameter("@rl", role),
                        new MySqlParameter("@id", _selectedUserId.Value));
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE users SET first_name=@fn, last_name=@ln, email=@em, Role=@rl, password=@pw WHERE user_id=@id;",
                        new MySqlParameter("@fn", fn),
                        new MySqlParameter("@ln", ln),
                        new MySqlParameter("@em", email),
                        new MySqlParameter("@rl", role),
                        new MySqlParameter("@pw", PasswordHelper.HashPassword(newPwd)),
                        new MySqlParameter("@id", _selectedUserId.Value));
                }

                LoadAccounts();
                LoadHomeDashboard();
                MessageBox.Show("Account updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error updating account: " + ex.Message); }
        }

        private void BtnDeleteAccount_Click(object? sender, EventArgs e)
        {
            if (!_selectedUserId.HasValue)
            {
                MessageBox.Show("Select an account to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (UserSession.UserId.HasValue && _selectedUserId.Value == UserSession.UserId.Value)
            {
                MessageBox.Show("You cannot delete your own active SuperAdmin account.", "Blocked",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete selected account permanently?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM users WHERE user_id=@id;",
                    new MySqlParameter("@id", _selectedUserId.Value));
                ClearAccountEditor();
                LoadAccounts();
                LoadHomeDashboard();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting account: " + ex.Message); }
        }

        // ==================== TAB 3: BOOKINGS ====================
        private void BuildBookingsTab()
        {
            tabPage3.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "All Event Bookings Oversight",
                Font = new Font("Times New Roman", 18F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(24, 16),
                AutoSize = true
            };

            txtBookSearch = new TextBox
            {
                Location = new Point(24, 58),
                Size = new Size(280, 27),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Search customer, email, venue..."
            };
            txtBookSearch.TextChanged += (_, _) => LoadAllBookings();

            cmbBookStatusFilter = new ComboBox
            {
                Location = new Point(320, 58),
                Size = new Size(160, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBookStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Completed", "Cancelled" });
            cmbBookStatusFilter.SelectedIndex = 0;
            cmbBookStatusFilter.SelectedIndexChanged += (_, _) => LoadAllBookings();

            var btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(496, 56),
                Size = new Size(100, 30),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (_, _) => LoadAllBookings();

            dgvAllBookings = new DataGridView
            {
                Location = new Point(24, 98),
                Size = new Size(1176, 420)
            };
            UiHelper.StyleGrid(dgvAllBookings);
            dgvAllBookings.CellClick += (_, _) =>
            {
                if (dgvAllBookings.SelectedRows.Count > 0)
                    txtBookNote.Text = dgvAllBookings.SelectedRows[0].Cells["Admin Notes"].Value?.ToString() ?? "";
            };

            var actionBar = new Panel
            {
                Location = new Point(24, 528),
                Size = new Size(1176, 70),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Snow
            };

            var lblNote = new Label { Text = "Admin Note:", Location = new Point(12, 23), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            txtBookNote = new TextBox { Location = new Point(108, 20), Size = new Size(340, 27), BorderStyle = BorderStyle.FixedSingle };

            var btnConfirm = CreateActionBtn("Confirm", 466, Color.DarkGreen, () => UpdateSelectedBookingStatus("Confirmed"));
            var btnComplete = CreateActionBtn("Complete", 596, Color.Maroon, () => UpdateSelectedBookingStatus("Completed"));
            var btnCancel = CreateActionBtn("Cancel", 726, Color.DarkGoldenrod, () => UpdateSelectedBookingStatus("Cancelled"));
            var btnSaveNote = CreateActionBtn("Save Note", 856, Color.DimGray, SaveSelectedBookingNote);
            var btnDelete = CreateActionBtn("Delete", 986, Color.Firebrick, DeleteSelectedBooking);

            actionBar.Controls.AddRange(new Control[]
            {
                lblNote, txtBookNote, btnConfirm, btnComplete, btnCancel, btnSaveNote, btnDelete
            });

            tabPage3.Controls.AddRange(new Control[] { lblTitle, txtBookSearch, cmbBookStatusFilter, btnRefresh, dgvAllBookings, actionBar });
        }

        private static Button CreateActionBtn(string text, int x, Color backColor, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, 15),
                Size = new Size(118, 38),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.Click += (_, _) => onClick();
            return btn;
        }

        private void LoadAllBookings()
        {
            try
            {
                string search = txtBookSearch.Text.Trim();
                string status = cmbBookStatusFilter.SelectedItem?.ToString() ?? "All";

                var conditions = new List<string>();
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(search))
                {
                    conditions.Add("(full_name LIKE @s OR email LIKE @s OR venue_location LIKE @s OR catering_package LIKE @s)");
                    parameters.Add(new MySqlParameter("@s", $"%{search}%"));
                }
                if (status != "All")
                {
                    conditions.Add("status = @st");
                    parameters.Add(new MySqlParameter("@st", status));
                }

                string where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
                string sql = $@"SELECT booking_id AS `ID`,
                                       full_name AS `Customer`,
                                       email AS `Email`,
                                       contact_number AS `Contact`,
                                       event_type AS `Event`,
                                       DATE_FORMAT(event_date, '%Y-%m-%d') AS `Event Date`,
                                       estimated_guests AS `Guests`,
                                       catering_package AS `Package`,
                                       venue_location AS `Venue`,
                                       CONCAT('₱', FORMAT(estimated_total, 2)) AS `Total`,
                                       status AS `Status`,
                                       COALESCE(admin_notes, '') AS `Admin Notes`
                                FROM bookings
                                {where}
                                ORDER BY booking_id DESC;";
                dgvAllBookings.DataSource = DatabaseHelper.ExecuteDataTable(sql, parameters.ToArray());
            }
            catch (Exception ex) { MessageBox.Show("Error loading bookings: " + ex.Message); }
        }

        private void UpdateSelectedBookingStatus(string newStatus)
        {
            if (dgvAllBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a booking row first."); return;
            }
            int id = Convert.ToInt32(dgvAllBookings.SelectedRows[0].Cells["ID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE bookings SET status=@st, admin_notes=@nt WHERE booking_id=@id;",
                    new MySqlParameter("@st", newStatus),
                    new MySqlParameter("@nt", txtBookNote.Text.Trim()),
                    new MySqlParameter("@id", id));
                LoadAllBookings();
                LoadHomeDashboard();
                LoadReports();
                MessageBox.Show($"Booking #{id} updated to {newStatus}.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error updating status: " + ex.Message); }
        }

        private void SaveSelectedBookingNote()
        {
            if (dgvAllBookings.SelectedRows.Count == 0) { MessageBox.Show("Select a booking row first."); return; }
            int id = Convert.ToInt32(dgvAllBookings.SelectedRows[0].Cells["ID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE bookings SET admin_notes=@nt WHERE booking_id=@id;",
                    new MySqlParameter("@nt", txtBookNote.Text.Trim()),
                    new MySqlParameter("@id", id));
                LoadAllBookings();
                MessageBox.Show("Admin note saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error saving note: " + ex.Message); }
        }

        private void DeleteSelectedBooking()
        {
            if (dgvAllBookings.SelectedRows.Count == 0) { MessageBox.Show("Select a booking row first."); return; }
            int id = Convert.ToInt32(dgvAllBookings.SelectedRows[0].Cells["ID"].Value);
            if (MessageBox.Show($"Delete Booking #{id}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM bookings WHERE booking_id=@id;", new MySqlParameter("@id", id));
                txtBookNote.Clear();
                LoadAllBookings();
                LoadHomeDashboard();
                LoadReports();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting booking: " + ex.Message); }
        }

        // ==================== TAB 4: REPORTS ====================
        private void BuildReportsTab()
        {
            tabPage4.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "Booking & Revenue Reports",
                Font = new Font("Times New Roman", 18F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(24, 16),
                AutoSize = true
            };

            var lblFrom = new Label { Text = "From:", Location = new Point(24, 62), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dtpReportFrom = new DateTimePicker { Location = new Point(74, 58), Size = new Size(150, 27), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-6) };
            var lblTo = new Label { Text = "To:", Location = new Point(240, 62), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dtpReportTo = new DateTimePicker { Location = new Point(272, 58), Size = new Size(150, 27), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(2) };

            var btnApply = new Button
            {
                Text = "Generate Report",
                Location = new Point(442, 56),
                Size = new Size(140, 32),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnApply.Click += (_, _) => LoadReports();

            var btnExport = new Button
            {
                Text = "Export CSV",
                Location = new Point(1040, 56),
                Size = new Size(150, 32),
                BackColor = Color.SeaShell,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.Click += BtnExportCsv_Click;

            lblRepBookings = CreateKpiCard(tabPage4, "Bookings in Range", "0", 24, 106, Color.Maroon);
            lblRepGuests = CreateKpiCard(tabPage4, "Total Guests", "0", 318, 106, Color.FromArgb(120, 40, 40));
            lblRepConfirmedRev = CreateKpiCard(tabPage4, "Confirmed / Completed", "₱0.00", 612, 106, Color.DarkGreen);
            lblRepPendingRev = CreateKpiCard(tabPage4, "Pending Pipeline", "₱0.00", 906, 106, Color.DarkGoldenrod);

            var lblPkg = new Label { Text = "Breakdown by Catering Package", Location = new Point(24, 228), AutoSize = true, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };
            dgvReportPackages = new DataGridView { Location = new Point(24, 256), Size = new Size(640, 336) };
            UiHelper.StyleGrid(dgvReportPackages);

            var lblStat = new Label { Text = "Breakdown by Status", Location = new Point(684, 228), AutoSize = true, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };
            dgvReportStatus = new DataGridView { Location = new Point(684, 256), Size = new Size(506, 336) };
            UiHelper.StyleGrid(dgvReportStatus);

            tabPage4.Controls.AddRange(new Control[]
            {
                lblTitle, lblFrom, dtpReportFrom, lblTo, dtpReportTo, btnApply, btnExport,
                lblPkg, dgvReportPackages, lblStat, dgvReportStatus
            });
        }

        private void LoadReports()
        {
            try
            {
                DateTime from = dtpReportFrom.Value.Date;
                DateTime to = dtpReportTo.Value.Date;

                DataTable summary = DatabaseHelper.ExecuteDataTable(
                    @"SELECT COUNT(*) AS cnt,
                             COALESCE(SUM(estimated_guests), 0) AS guests,
                             COALESCE(SUM(CASE WHEN status IN ('Confirmed', 'Completed') THEN estimated_total ELSE 0 END), 0) AS conf_rev,
                             COALESCE(SUM(CASE WHEN status = 'Pending' THEN estimated_total ELSE 0 END), 0) AS pend_rev
                      FROM bookings
                      WHERE event_date BETWEEN @from AND @to;",
                    new MySqlParameter("@from", from),
                    new MySqlParameter("@to", to));

                if (summary.Rows.Count > 0)
                {
                    DataRow r = summary.Rows[0];
                    lblRepBookings.Text = r["cnt"].ToString();
                    lblRepGuests.Text = r["guests"].ToString();
                    lblRepConfirmedRev.Text = $"₱{Convert.ToDecimal(r["conf_rev"]):N2}";
                    lblRepPendingRev.Text = $"₱{Convert.ToDecimal(r["pend_rev"]):N2}";
                }

                dgvReportPackages.DataSource = DatabaseHelper.ExecuteDataTable(
                    @"SELECT catering_package AS `Package`,
                             COUNT(*) AS `Bookings`,
                             SUM(estimated_guests) AS `Guests`,
                             CONCAT('₱', FORMAT(SUM(estimated_total), 2)) AS `Total Value`
                      FROM bookings
                      WHERE event_date BETWEEN @from AND @to
                      GROUP BY catering_package
                      ORDER BY COUNT(*) DESC;",
                    new MySqlParameter("@from", from),
                    new MySqlParameter("@to", to));

                dgvReportStatus.DataSource = DatabaseHelper.ExecuteDataTable(
                    @"SELECT status AS `Status`,
                             COUNT(*) AS `Bookings`,
                             CONCAT('₱', FORMAT(SUM(estimated_total), 2)) AS `Total Value`
                      FROM bookings
                      WHERE event_date BETWEEN @from AND @to
                      GROUP BY status
                      ORDER BY COUNT(*) DESC;",
                    new MySqlParameter("@from", from),
                    new MySqlParameter("@to", to));
            }
            catch (Exception ex) { MessageBox.Show("Error generating report: " + ex.Message); }
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"TomBites_Bookings_Report_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                DataTable dt = DatabaseHelper.ExecuteDataTable(
                    @"SELECT booking_id, full_name, email, contact_number, event_type,
                             DATE_FORMAT(event_date, '%Y-%m-%d') AS event_date,
                             estimated_guests, catering_package, event_styling, venue_location,
                             estimated_total, status, created_at
                      FROM bookings
                      WHERE event_date BETWEEN @from AND @to
                      ORDER BY booking_id DESC;",
                    new MySqlParameter("@from", dtpReportFrom.Value.Date),
                    new MySqlParameter("@to", dtpReportTo.Value.Date));

                var sb = new StringBuilder();
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(EscapeCsv(dt.Columns[i].ColumnName));
                }
                sb.AppendLine();

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        sb.Append(EscapeCsv(row[i]?.ToString() ?? ""));
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Report exported successfully!", "Export Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error exporting CSV: " + ex.Message); }
        }

        private static string EscapeCsv(string val)
        {
            if (val.Contains('"') || val.Contains(',') || val.Contains('\n') || val.Contains('\r'))
                return "\"" + val.Replace("\"", "\"\"") + "\"";
            return val;
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            LoadHomeDashboard();
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            LoadAccounts();
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
            LoadAllBookings();
        }

        private void button4_Click(object? sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 3;
            LoadReports();
        }
    }
}
