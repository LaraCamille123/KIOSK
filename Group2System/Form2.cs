using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public partial class Form2 : Form
    {
        private bool _isLoggingOut;
        private TabPage tabPageMyBookings = null!;
        private DataGridView dgvMyBookings = null!;
        private TextBox txtLookupEmail = null!;
        private Label lblBookingsInfo = null!;
        private Label lblWelcomeUser = null!;

        public Form2()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            UiHelper.HideTabHeaders(tabControl1);
            InitializePortalEnhancements();
            FormClosed += Form2_FormClosed;
        }

        private void Form2_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
                Application.Exit();
        }

        private void InitializePortalEnhancements()
        {
            // Adjust top bar buttons for user label + My Bookings + Exit button
            button1.Location = new Point(1328, 19);
            button1.Size = new Size(94, 46);
            button1.Text = UserSession.IsGuest ? "Sign In" : "Log Out";
            button1.Cursor = Cursors.Hand;
            UiHelper.AddCloseButton(panel2, rightMargin: 18, top: 21);

            lblWelcomeUser = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(205, 32),
                Text = UserSession.IsGuest ? "Guest Mode" : $"Welcome, {UserSession.FirstName}"
            };
            panel2.Controls.Add(lblWelcomeUser);

            var linkMyBookings = new LinkLabel
            {
                AutoSize = true,
                LinkBehavior = LinkBehavior.NeverUnderline,
                LinkColor = Color.Maroon,
                Font = linkLabel5.Font,
                Location = new Point(1168, 32),
                Text = "My Bookings"
            };
            linkMyBookings.LinkClicked += (_, _) =>
            {
                tabControl1.SelectedTab = tabPageMyBookings;
                LoadMyBookings();
            };
            panel2.Controls.Add(linkMyBookings);

            // Build My Bookings tab
            BuildMyBookingsTab();

            // Add "Book This Package" and "Book This Venue" buttons beside each Back button
            AddQuickBookButton(button12, packageName: "Imperial Maroon Feast");
            AddQuickBookButton(button13, packageName: "Classic Champagne Buffet");
            AddQuickBookButton(button15, packageName: "Intimate Soiree Plated");
            AddQuickBookButton(button16, packageName: "Grand Royal Debutante Gala");
            AddQuickBookButton(button17, packageName: "Executive and Family Celebration");

            AddQuickBookButton(button18, venueName: "The Glass Pavilion");
            AddQuickBookButton(button19, venueName: "Hacienda Solange");
            AddQuickBookButton(button20, venueName: "Casa Bella Ridge Estates");
            AddQuickBookButton(button21, venueName: "Nuvali Lakeside Conservatory");
            AddQuickBookButton(button22, venueName: "Alfonso Pines Manor");
        }

        private void AddQuickBookButton(Button backButton, string? packageName = null, string? venueName = null)
        {
            if (backButton.Parent == null) return;

            var btnBook = new Button
            {
                Text = packageName != null ? "Book This Package" : "Book This Venue",
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(170, backButton.Height),
                Location = new Point(backButton.Location.X - 184, backButton.Location.Y),
                Cursor = Cursors.Hand
            };
            btnBook.Click += (_, _) => OpenBookingForm(packageName, venueName);
            backButton.Parent.Controls.Add(btnBook);
            btnBook.BringToFront();
        }

        private void BuildMyBookingsTab()
        {
            tabPageMyBookings = new TabPage
            {
                Name = "tabPageMyBookings",
                Text = "My Bookings",
                BackColor = Color.SeaShell
            };

            var container = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 50, 40, 30),
                BackColor = Color.SeaShell
            };

            var lblTitle = new Label
            {
                Text = "My Event Bookings & Inquiries",
                Font = new Font("Times New Roman", 22F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                AutoSize = true,
                Location = new Point(40, 48)
            };

            lblBookingsInfo = new Label
            {
                Text = UserSession.IsGuest
                    ? "Guest Mode: Enter the email address used during booking to check your inquiry status."
                    : $"Showing bookings for {UserSession.FullName} ({UserSession.Email})",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(64, 64, 64),
                AutoSize = true,
                Location = new Point(42, 92)
            };

            var topBar = new Panel
            {
                Location = new Point(40, 126),
                Size = new Size(1400, 48),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblEmailLookup = new Label
            {
                Text = "Booking Email:",
                AutoSize = true,
                Location = new Point(14, 14),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            txtLookupEmail = new TextBox
            {
                Location = new Point(130, 10),
                Size = new Size(280, 27),
                BorderStyle = BorderStyle.FixedSingle,
                Text = UserSession.IsGuest ? "" : UserSession.Email,
                ReadOnly = !UserSession.IsGuest
            };

            var btnFind = new Button
            {
                Text = UserSession.IsGuest ? "Find Bookings" : "Refresh",
                Location = new Point(426, 7),
                Size = new Size(130, 32),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFind.Click += (_, _) => LoadMyBookings();

            var btnNewBooking = new Button
            {
                Text = "+ Plan New Event",
                Location = new Point(1040, 7),
                Size = new Size(160, 32),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNewBooking.Click += (_, _) => OpenBookingForm();

            var btnCancelBooking = new Button
            {
                Text = "Cancel Pending",
                Location = new Point(1214, 7),
                Size = new Size(165, 32),
                BackColor = Color.SeaShell,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelBooking.Click += BtnCancelBooking_Click;

            topBar.Controls.AddRange(new Control[] { lblEmailLookup, txtLookupEmail, btnFind, btnNewBooking, btnCancelBooking });

            dgvMyBookings = new DataGridView
            {
                Location = new Point(40, 188),
                Size = new Size(1400, 480)
            };
            UiHelper.StyleGrid(dgvMyBookings);

            container.Controls.Add(lblTitle);
            container.Controls.Add(lblBookingsInfo);
            container.Controls.Add(topBar);
            container.Controls.Add(dgvMyBookings);
            tabPageMyBookings.Controls.Add(container);
            tabControl1.Controls.Add(tabPageMyBookings);
        }

        private void LoadMyBookings()
        {
            try
            {
                DataTable dt;
                if (!UserSession.IsGuest && UserSession.UserId.HasValue)
                {
                    const string sql = @"SELECT booking_id AS `ID`,
                                                event_type AS `Event Type`,
                                                DATE_FORMAT(event_date, '%Y-%m-%d') AS `Event Date`,
                                                estimated_guests AS `Guests`,
                                                catering_package AS `Package`,
                                                event_styling AS `Styling`,
                                                venue_location AS `Venue`,
                                                CONCAT('₱', FORMAT(estimated_total, 2)) AS `Est. Total`,
                                                status AS `Status`,
                                                COALESCE(admin_notes, '') AS `Admin Notes`
                                         FROM bookings
                                         WHERE user_id = @uid OR LOWER(email) = @email
                                         ORDER BY booking_id DESC;";
                    dt = DatabaseHelper.ExecuteDataTable(
                        sql,
                        new MySqlParameter("@uid", UserSession.UserId.Value),
                        new MySqlParameter("@email", UserSession.Email.ToLowerInvariant()));
                }
                else
                {
                    string lookup = txtLookupEmail.Text.Trim().ToLowerInvariant();
                    if (string.IsNullOrEmpty(lookup))
                    {
                        dgvMyBookings.DataSource = null;
                        return;
                    }

                    const string sql = @"SELECT booking_id AS `ID`,
                                                event_type AS `Event Type`,
                                                DATE_FORMAT(event_date, '%Y-%m-%d') AS `Event Date`,
                                                estimated_guests AS `Guests`,
                                                catering_package AS `Package`,
                                                event_styling AS `Styling`,
                                                venue_location AS `Venue`,
                                                CONCAT('₱', FORMAT(estimated_total, 2)) AS `Est. Total`,
                                                status AS `Status`,
                                                COALESCE(admin_notes, '') AS `Admin Notes`
                                         FROM bookings
                                         WHERE LOWER(email) = @email
                                         ORDER BY booking_id DESC;";
                    dt = DatabaseHelper.ExecuteDataTable(sql, new MySqlParameter("@email", lookup));
                }

                dgvMyBookings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load bookings: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (dgvMyBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvMyBookings.SelectedRows[0];
            int bookingId = Convert.ToInt32(row.Cells["ID"].Value);
            string status = row.Cells["Status"].Value?.ToString() ?? string.Empty;

            if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only Pending bookings can be cancelled directly. Please contact Admin for Confirmed bookings.",
                    "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Cancel Booking #{bookingId}?", "Confirm Cancellation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE bookings SET status = 'Cancelled' WHERE booking_id = @id;",
                    new MySqlParameter("@id", bookingId));
                LoadMyBookings();
                MessageBox.Show($"Booking #{bookingId} has been cancelled.", "Cancelled",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to cancel booking: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenBookingForm(string? packageName = null, string? venueName = null)
        {
            using var bookingForm = new BookingForm(packageName, venueName);
            if (bookingForm.ShowDialog(this) == DialogResult.OK && tabControl1.SelectedTab == tabPageMyBookings)
            {
                LoadMyBookings();
            }
        }

        private void button2_Click(object sender, EventArgs e) { }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label72_Click(object sender, EventArgs e) { }
        private void label81_Click(object sender, EventArgs e) { }
        private void label115_Click(object sender, EventArgs e) { }
        private void panel56_Paint(object sender, PaintEventArgs e) { }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e) => tabControl1.SelectedIndex = 0;
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => tabControl1.SelectedIndex = 1;
        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => tabControl1.SelectedIndex = 2;
        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => tabControl1.SelectedIndex = 3;
        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => tabControl1.SelectedIndex = 4;

        private void button1_Click_1(object sender, EventArgs e)
        {
            _isLoggingOut = true;
            UserSession.ReturnToLogin(this);
        }

        private void button2_Click_1(object sender, EventArgs e) => tabControl1.SelectedIndex = 5;
        private void button3_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 6;
        private void button4_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 7;
        private void button5_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 8;
        private void button6_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 9;
        private void button11_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 10;
        private void button7_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 11;
        private void button8_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 12;
        private void button9_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 13;
        private void button10_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 14;
        private void button12_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 2;
        private void button13_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 2;
        private void button15_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 2;
        private void button16_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 2;
        private void button17_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 2;
        private void button18_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 4;
        private void button19_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 4;
        private void button20_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 4;
        private void button21_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 4;
        private void button22_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 4;

        private void button14_Click(object sender, EventArgs e)
        {
            OpenBookingForm();
        }
    }
}
