using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public partial class AdminDashboard : Form
    {
        private bool _isLoggingOut;
        private int? _selectedBookingId;

        // Event Inquiries filter & editor controls
        private TextBox txtSearchBooking = null!;
        private ComboBox cmbFilterStatus = null!;
        private Label lblBookingSummary = null!;
        private TextBox txtEditId = null!;
        private TextBox txtEditName = null!;
        private TextBox txtEditEmail = null!;
        private TextBox txtEditContact = null!;
        private ComboBox cmbEditEventType = null!;
        private DateTimePicker dtpEditDate = null!;
        private TextBox txtEditGuests = null!;
        private ComboBox cmbEditPackage = null!;
        private ComboBox cmbEditStyling = null!;
        private ComboBox cmbEditVenue = null!;
        private ComboBox cmbEditStatus = null!;
        private TextBox txtEditTotal = null!;
        private TextBox txtEditNotes = null!;

        // Service Information sub-tabs
        private DataGridView dgvPackages = null!;
        private int? _selectedPackageId;
        private TextBox txtPkgName = null!;
        private TextBox txtPkgPrice = null!;
        private TextBox txtPkgMin = null!;
        private TextBox txtPkgDesc = null!;
        private CheckBox chkPkgActive = null!;

        private DataGridView dgvVenues = null!;
        private int? _selectedVenueId;
        private TextBox txtVenueName = null!;
        private TextBox txtVenueArea = null!;
        private TextBox txtVenueAddress = null!;
        private TextBox txtVenueCap = null!;
        private TextBox txtVenueDesc = null!;
        private CheckBox chkVenueActive = null!;

        private DataGridView dgvStylings = null!;
        private int? _selectedStylingId;
        private TextBox txtStyleName = null!;
        private TextBox txtStyleTheme = null!;
        private TextBox txtStyleFee = null!;
        private TextBox txtStyleDesc = null!;
        private CheckBox chkStyleActive = null!;

        public AdminDashboard()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            UiHelper.HideTabHeaders(tabControl1);
            FormClosed += AdminDashboard_FormClosed;

            SetupHeader();
            BuildInquiriesUi();
            BuildServiceInfoUi();
            LoadBookings();
            LoadAllServices();
        }

        private void AdminDashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
                Application.Exit();
        }

        private void SetupHeader()
        {
            button3.Location = new Point(1260, 22);
            button3.Cursor = Cursors.Hand;
            UiHelper.AddCloseButton(panel1, rightMargin: 18, top: 24);

            var lblUser = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(220, 36),
                Text = $"Signed in as: {UserSession.FullName} (Admin)"
            };
            panel1.Controls.Add(lblUser);

            button1.BackColor = Color.SeaShell;
            button1.ForeColor = Color.Maroon;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Cursor = Cursors.Hand;

            button2.BackColor = Color.SeaShell;
            button2.ForeColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Cursor = Cursors.Hand;
        }

        private void BuildInquiriesUi()
        {
            panel3.BackColor = Color.White;

            // Search and filter bar
            var lblSearch = new Label
            {
                Text = "Search:",
                Location = new Point(24, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            txtSearchBooking = new TextBox
            {
                Location = new Point(84, 18),
                Size = new Size(230, 27),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Name, email, or venue..."
            };
            txtSearchBooking.TextChanged += (_, _) => LoadBookings();

            var lblStatusFilter = new Label
            {
                Text = "Status:",
                Location = new Point(328, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            cmbFilterStatus = new ComboBox
            {
                Location = new Point(386, 18),
                Size = new Size(140, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterStatus.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Completed", "Cancelled" });
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndexChanged += (_, _) => LoadBookings();

            var btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(540, 16),
                Size = new Size(95, 30),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (_, _) => LoadBookings();

            lblBookingSummary = new Label
            {
                Location = new Point(650, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Text = ""
            };

            panel3.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearchBooking, lblStatusFilter, cmbFilterStatus, btnRefresh, lblBookingSummary
            });

            // Resize DataGridView to make space for editor panel
            dataGridView1.Location = new Point(24, 58);
            dataGridView1.Size = new Size(740, 536);
            UiHelper.StyleGrid(dataGridView1);
            dataGridView1.CellDoubleClick += (_, _) => LoadSelectedBookingToEditor();

            // Editor panel between grid (x=778) and action buttons (x=1090)
            var editorPanel = new Panel
            {
                Location = new Point(776, 58),
                Size = new Size(300, 536),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Snow,
                AutoScroll = true
            };

            var lblEditorTitle = new Label
            {
                Text = "Booking Details Editor",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(12, 10),
                AutoSize = true
            };
            editorPanel.Controls.Add(lblEditorTitle);

            int y = 40;
            txtEditId = AddEditorTextBox(editorPanel, "Booking ID", 12, ref y, 260, readOnly: true);
            txtEditName = AddEditorTextBox(editorPanel, "Customer Name", 12, ref y, 260);
            txtEditEmail = AddEditorTextBox(editorPanel, "Email", 12, ref y, 260);
            txtEditContact = AddEditorTextBox(editorPanel, "Contact #", 12, ref y, 260);
            cmbEditEventType = AddEditorComboBox(editorPanel, "Event Type", 12, ref y, 260,
                new[] { "Wedding", "Debut", "Corporate", "Kiddie Party", "Private Event" });

            var lblDate = new Label { Text = "Event Date", Location = new Point(12, y), AutoSize = true, Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            dtpEditDate = new DateTimePicker { Location = new Point(12, y + 17), Size = new Size(260, 26), Format = DateTimePickerFormat.Short };
            editorPanel.Controls.Add(lblDate);
            editorPanel.Controls.Add(dtpEditDate);
            y += 50;

            txtEditGuests = AddEditorTextBox(editorPanel, "Estimated Guests", 12, ref y, 260);
            cmbEditPackage = AddEditorComboBox(editorPanel, "Package", 12, ref y, 260, Array.Empty<string>());
            cmbEditStyling = AddEditorComboBox(editorPanel, "Styling", 12, ref y, 260, Array.Empty<string>());
            cmbEditVenue = AddEditorComboBox(editorPanel, "Venue", 12, ref y, 260, Array.Empty<string>());
            cmbEditStatus = AddEditorComboBox(editorPanel, "Status", 12, ref y, 260,
                new[] { "Pending", "Confirmed", "Completed", "Cancelled" });
            txtEditTotal = AddEditorTextBox(editorPanel, "Estimated Total (₱)", 12, ref y, 260);
            txtEditNotes = AddEditorTextBox(editorPanel, "Admin Notes", 12, ref y, 260, multiline: true, height: 55);

            panel3.Controls.Add(editorPanel);

            // Style existing action buttons
            foreach (Button btn in new[] { button6, button4, button5, button7 })
            {
                btn.Location = new Point(1095, btn.Location.Y);
                btn.Cursor = Cursors.Hand;
                btn.ForeColor = Color.Maroon;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            // Quick status action button below Delete
            var btnConfirmQuick = new Button
            {
                Text = "QUICK CONFIRM",
                Location = new Point(1095, 360),
                Size = new Size(129, 48),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnConfirmQuick.Click += BtnConfirmQuick_Click;
            panel3.Controls.Add(btnConfirmQuick);

            RefreshEditorLookups();
        }

        private void RefreshEditorLookups()
        {
            cmbEditPackage.Items.Clear();
            cmbEditStyling.Items.Clear();
            cmbEditVenue.Items.Clear();

            try
            {
                foreach (var p in DatabaseHelper.GetActivePackages()) cmbEditPackage.Items.Add(p.Name);
                foreach (var s in DatabaseHelper.GetActiveStylings()) cmbEditStyling.Items.Add(s.Name);
                foreach (var v in DatabaseHelper.GetActiveVenues()) cmbEditVenue.Items.Add(v.Name);
            }
            catch
            {
                // Ignore if DB unavailable
            }
        }

        private static TextBox AddEditorTextBox(Panel parent, string label, int x, ref int y, int width,
            bool readOnly = false, bool multiline = false, int height = 25)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };
            var tb = new TextBox
            {
                Location = new Point(x, y + 17),
                Size = new Size(width, height),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = readOnly,
                Multiline = multiline,
                BackColor = readOnly ? Color.WhiteSmoke : Color.White
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(tb);
            y += height + 24;
            return tb;
        }

        private static ComboBox AddEditorComboBox(Panel parent, string label, int x, ref int y, int width, string[] items)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };
            var cb = new ComboBox
            {
                Location = new Point(x, y + 17),
                Size = new Size(width, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            if (items.Length > 0)
                cb.Items.AddRange(items);
            parent.Controls.Add(lbl);
            parent.Controls.Add(cb);
            y += 50;
            return cb;
        }

        private void LoadBookings()
        {
            try
            {
                string search = txtSearchBooking.Text.Trim();
                string status = cmbFilterStatus.SelectedItem?.ToString() ?? "All";

                var conditions = new List<string>();
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(search))
                {
                    conditions.Add("(full_name LIKE @search OR email LIKE @search OR venue_location LIKE @search OR catering_package LIKE @search)");
                    parameters.Add(new MySqlParameter("@search", $"%{search}%"));
                }

                if (!string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    conditions.Add("status = @status");
                    parameters.Add(new MySqlParameter("@status", status));
                }

                string where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
                string sql = $@"SELECT booking_id AS `ID`,
                                       full_name AS `Customer`,
                                       email AS `Email`,
                                       contact_number AS `Contact`,
                                       event_type AS `Event Type`,
                                       DATE_FORMAT(event_date, '%Y-%m-%d') AS `Event Date`,
                                       estimated_guests AS `Guests`,
                                       catering_package AS `Package`,
                                       event_styling AS `Styling`,
                                       venue_location AS `Venue`,
                                       estimated_total AS `Total`,
                                       status AS `Status`,
                                       COALESCE(message, '') AS `Customer Message`,
                                       COALESCE(admin_notes, '') AS `Admin Notes`
                                FROM bookings
                                {where}
                                ORDER BY booking_id DESC;";

                DataTable dt = DatabaseHelper.ExecuteDataTable(sql, parameters.ToArray());
                dataGridView1.DataSource = dt;
                lblBookingSummary.Text = $"Showing {dt.Rows.Count} inquiry(ies)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSelectedBookingToEditor()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking row first.", "Select Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RefreshEditorLookups();
            DataGridViewRow row = dataGridView1.SelectedRows[0];
            _selectedBookingId = Convert.ToInt32(row.Cells["ID"].Value);

            txtEditId.Text = _selectedBookingId.ToString();
            txtEditName.Text = row.Cells["Customer"].Value?.ToString() ?? "";
            txtEditEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtEditContact.Text = row.Cells["Contact"].Value?.ToString() ?? "";
            SelectComboValue(cmbEditEventType, row.Cells["Event Type"].Value?.ToString());

            if (DateTime.TryParse(row.Cells["Event Date"].Value?.ToString(), out DateTime dt))
                dtpEditDate.Value = dt;

            txtEditGuests.Text = row.Cells["Guests"].Value?.ToString() ?? "";
            SelectComboValue(cmbEditPackage, row.Cells["Package"].Value?.ToString());
            SelectComboValue(cmbEditStyling, row.Cells["Styling"].Value?.ToString());
            SelectComboValue(cmbEditVenue, row.Cells["Venue"].Value?.ToString());
            SelectComboValue(cmbEditStatus, row.Cells["Status"].Value?.ToString());
            txtEditTotal.Text = row.Cells["Total"].Value?.ToString() ?? "0";
            txtEditNotes.Text = row.Cells["Admin Notes"].Value?.ToString() ?? "";
        }

        private static void SelectComboValue(ComboBox combo, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i]?.ToString(), value, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.Items.Add(value);
            combo.SelectedIndex = combo.Items.Count - 1;
        }

        private void ClearBookingEditor()
        {
            _selectedBookingId = null;
            txtEditId.Clear();
            txtEditName.Clear();
            txtEditEmail.Clear();
            txtEditContact.Clear();
            txtEditGuests.Clear();
            txtEditTotal.Clear();
            txtEditNotes.Clear();
            cmbEditEventType.SelectedIndex = -1;
            cmbEditPackage.SelectedIndex = -1;
            cmbEditStyling.SelectedIndex = -1;
            cmbEditVenue.SelectedIndex = -1;
            cmbEditStatus.SelectedIndex = -1;
            dataGridView1.ClearSelection();
        }

        private void button6_Click(object? sender, EventArgs e) // EDIT
        {
            LoadSelectedBookingToEditor();
        }

        private void button4_Click(object? sender, EventArgs e) // UPDATE
        {
            if (!_selectedBookingId.HasValue)
            {
                MessageBox.Show("Click EDIT (or double-click a row) to load a booking first.", "No Booking Loaded",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtEditGuests.Text.Trim(), out int guests) || guests <= 0)
            {
                MessageBox.Show("Estimated guests must be a positive integer.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtEditTotal.Text.Trim(), out decimal total) || total < 0)
            {
                MessageBox.Show("Estimated total must be a valid non-negative number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                const string sql = @"UPDATE bookings
                                     SET full_name = @name,
                                         email = @email,
                                         contact_number = @contact,
                                         event_type = @etype,
                                         event_date = @edate,
                                         estimated_guests = @guests,
                                         catering_package = @pkg,
                                         event_styling = @styling,
                                         venue_location = @venue,
                                         estimated_total = @total,
                                         status = @status,
                                         admin_notes = @notes
                                     WHERE booking_id = @id;";

                DatabaseHelper.ExecuteNonQuery(
                    sql,
                    new MySqlParameter("@name", txtEditName.Text.Trim()),
                    new MySqlParameter("@email", txtEditEmail.Text.Trim().ToLowerInvariant()),
                    new MySqlParameter("@contact", txtEditContact.Text.Trim()),
                    new MySqlParameter("@etype", cmbEditEventType.SelectedItem?.ToString() ?? ""),
                    new MySqlParameter("@edate", dtpEditDate.Value.Date),
                    new MySqlParameter("@guests", guests),
                    new MySqlParameter("@pkg", cmbEditPackage.SelectedItem?.ToString() ?? ""),
                    new MySqlParameter("@styling", cmbEditStyling.SelectedItem?.ToString() ?? ""),
                    new MySqlParameter("@venue", cmbEditVenue.SelectedItem?.ToString() ?? ""),
                    new MySqlParameter("@total", total),
                    new MySqlParameter("@status", cmbEditStatus.SelectedItem?.ToString() ?? "Pending"),
                    new MySqlParameter("@notes", txtEditNotes.Text.Trim()),
                    new MySqlParameter("@id", _selectedBookingId.Value));

                LoadBookings();
                MessageBox.Show($"Booking #{_selectedBookingId.Value} updated successfully.", "Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating booking: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object? sender, EventArgs e) // CLEAR
        {
            ClearBookingEditor();
        }

        private void button7_Click(object? sender, EventArgs e) // DELETE
        {
            int? idToDelete = _selectedBookingId;
            if (!idToDelete.HasValue && dataGridView1.SelectedRows.Count > 0)
                idToDelete = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);

            if (!idToDelete.HasValue)
            {
                MessageBox.Show("Please select a booking to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Permanently delete Booking #{idToDelete.Value}?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM bookings WHERE booking_id = @id;",
                    new MySqlParameter("@id", idToDelete.Value));
                ClearBookingEditor();
                LoadBookings();
                MessageBox.Show("Booking deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting booking: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnConfirmQuick_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a booking row to confirm.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookingId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE bookings SET status = 'Confirmed' WHERE booking_id = @id;",
                    new MySqlParameter("@id", bookingId));
                LoadBookings();
                MessageBox.Show($"Booking #{bookingId} marked as Confirmed.", "Confirmed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error confirming booking: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== SERVICE INFORMATION (TAB 2) ====================
        private void BuildServiceInfoUi()
        {
            tabPage2.BackColor = Color.White;
            var subTabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var tabPackages = new TabPage("Catering Packages") { BackColor = Color.White };
            var tabVenues = new TabPage("Venues") { BackColor = Color.White };
            var tabStylings = new TabPage("Event Stylings") { BackColor = Color.White };

            BuildPackagesSubTab(tabPackages);
            BuildVenuesSubTab(tabVenues);
            BuildStylingsSubTab(tabStylings);

            subTabs.TabPages.AddRange(new[] { tabPackages, tabVenues, tabStylings });
            tabPage2.Controls.Add(subTabs);
        }

        private void BuildPackagesSubTab(TabPage page)
        {
            dgvPackages = new DataGridView { Location = new Point(20, 20), Size = new Size(800, 540) };
            UiHelper.StyleGrid(dgvPackages);
            dgvPackages.CellClick += (_, _) =>
            {
                if (dgvPackages.SelectedRows.Count == 0) return;
                var r = dgvPackages.SelectedRows[0];
                _selectedPackageId = Convert.ToInt32(r.Cells["ID"].Value);
                txtPkgName.Text = r.Cells["Package Name"].Value?.ToString() ?? "";
                txtPkgPrice.Text = r.Cells["Price/Guest"].Value?.ToString() ?? "";
                txtPkgMin.Text = r.Cells["Min Guests"].Value?.ToString() ?? "";
                txtPkgDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
                chkPkgActive.Checked = Convert.ToBoolean(r.Cells["Active"].Value);
            };

            var editor = new Panel { Location = new Point(840, 20), Size = new Size(390, 540), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.Snow };
            int y = 20;
            txtPkgName = AddEditorTextBox(editor, "Package Name*", 18, ref y, 350);
            txtPkgPrice = AddEditorTextBox(editor, "Price Per Guest (₱)*", 18, ref y, 350);
            txtPkgMin = AddEditorTextBox(editor, "Minimum Guests*", 18, ref y, 350);
            txtPkgDesc = AddEditorTextBox(editor, "Description", 18, ref y, 350, multiline: true, height: 80);
            chkPkgActive = new CheckBox { Text = "Active (Available in Booking Form)", Location = new Point(18, y), AutoSize = true, Checked = true };
            editor.Controls.Add(chkPkgActive);
            y += 40;

            AddCrudButtons(editor, y,
                onAdd: SaveNewPackage,
                onUpdate: UpdatePackage,
                onDelete: DeletePackage,
                onClear: () =>
                {
                    _selectedPackageId = null;
                    txtPkgName.Clear(); txtPkgPrice.Clear(); txtPkgMin.Clear(); txtPkgDesc.Clear(); chkPkgActive.Checked = true;
                });

            page.Controls.Add(dgvPackages);
            page.Controls.Add(editor);
        }

        private void BuildVenuesSubTab(TabPage page)
        {
            dgvVenues = new DataGridView { Location = new Point(20, 20), Size = new Size(800, 540) };
            UiHelper.StyleGrid(dgvVenues);
            dgvVenues.CellClick += (_, _) =>
            {
                if (dgvVenues.SelectedRows.Count == 0) return;
                var r = dgvVenues.SelectedRows[0];
                _selectedVenueId = Convert.ToInt32(r.Cells["ID"].Value);
                txtVenueName.Text = r.Cells["Venue Name"].Value?.ToString() ?? "";
                txtVenueArea.Text = r.Cells["Area"].Value?.ToString() ?? "";
                txtVenueAddress.Text = r.Cells["Address"].Value?.ToString() ?? "";
                txtVenueCap.Text = r.Cells["Max Capacity"].Value?.ToString() ?? "";
                txtVenueDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
                chkVenueActive.Checked = Convert.ToBoolean(r.Cells["Active"].Value);
            };

            var editor = new Panel { Location = new Point(840, 20), Size = new Size(390, 540), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.Snow };
            int y = 16;
            txtVenueName = AddEditorTextBox(editor, "Venue Name*", 18, ref y, 350);
            txtVenueArea = AddEditorTextBox(editor, "Province / Area*", 18, ref y, 350);
            txtVenueAddress = AddEditorTextBox(editor, "Complete Address*", 18, ref y, 350);
            txtVenueCap = AddEditorTextBox(editor, "Max Capacity*", 18, ref y, 350);
            txtVenueDesc = AddEditorTextBox(editor, "Description", 18, ref y, 350, multiline: true, height: 60);
            chkVenueActive = new CheckBox { Text = "Active (Available in Booking Form)", Location = new Point(18, y), AutoSize = true, Checked = true };
            editor.Controls.Add(chkVenueActive);
            y += 35;

            AddCrudButtons(editor, y,
                onAdd: SaveNewVenue,
                onUpdate: UpdateVenue,
                onDelete: DeleteVenue,
                onClear: () =>
                {
                    _selectedVenueId = null;
                    txtVenueName.Clear(); txtVenueArea.Clear(); txtVenueAddress.Clear(); txtVenueCap.Clear(); txtVenueDesc.Clear(); chkVenueActive.Checked = true;
                });

            page.Controls.Add(dgvVenues);
            page.Controls.Add(editor);
        }

        private void BuildStylingsSubTab(TabPage page)
        {
            dgvStylings = new DataGridView { Location = new Point(20, 20), Size = new Size(800, 540) };
            UiHelper.StyleGrid(dgvStylings);
            dgvStylings.CellClick += (_, _) =>
            {
                if (dgvStylings.SelectedRows.Count == 0) return;
                var r = dgvStylings.SelectedRows[0];
                _selectedStylingId = Convert.ToInt32(r.Cells["ID"].Value);
                txtStyleName.Text = r.Cells["Styling Name"].Value?.ToString() ?? "";
                txtStyleTheme.Text = r.Cells["Theme Category"].Value?.ToString() ?? "";
                txtStyleFee.Text = r.Cells["Additional Fee"].Value?.ToString() ?? "";
                txtStyleDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
                chkStyleActive.Checked = Convert.ToBoolean(r.Cells["Active"].Value);
            };

            var editor = new Panel { Location = new Point(840, 20), Size = new Size(390, 540), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.Snow };
            int y = 20;
            txtStyleName = AddEditorTextBox(editor, "Styling Name*", 18, ref y, 350);
            txtStyleTheme = AddEditorTextBox(editor, "Theme Category*", 18, ref y, 350);
            txtStyleFee = AddEditorTextBox(editor, "Additional Fee (₱)*", 18, ref y, 350);
            txtStyleDesc = AddEditorTextBox(editor, "Description", 18, ref y, 350, multiline: true, height: 80);
            chkStyleActive = new CheckBox { Text = "Active (Available in Booking Form)", Location = new Point(18, y), AutoSize = true, Checked = true };
            editor.Controls.Add(chkStyleActive);
            y += 40;

            AddCrudButtons(editor, y,
                onAdd: SaveNewStyling,
                onUpdate: UpdateStyling,
                onDelete: DeleteStyling,
                onClear: () =>
                {
                    _selectedStylingId = null;
                    txtStyleName.Clear(); txtStyleTheme.Clear(); txtStyleFee.Clear(); txtStyleDesc.Clear(); chkStyleActive.Checked = true;
                });

            page.Controls.Add(dgvStylings);
            page.Controls.Add(editor);
        }

        private static void AddCrudButtons(Panel editor, int y, Action onAdd, Action onUpdate, Action onDelete, Action onClear)
        {
            var btnAdd = new Button { Text = "Add", Location = new Point(18, y), Size = new Size(80, 38), BackColor = Color.Maroon, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            var btnUpd = new Button { Text = "Update", Location = new Point(108, y), Size = new Size(80, 38), BackColor = Color.SeaShell, ForeColor = Color.Maroon, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            var btnDel = new Button { Text = "Delete", Location = new Point(198, y), Size = new Size(80, 38), BackColor = Color.SeaShell, ForeColor = Color.Maroon, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            var btnClr = new Button { Text = "Clear", Location = new Point(288, y), Size = new Size(80, 38), BackColor = Color.White, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };

            btnAdd.Click += (_, _) => onAdd();
            btnUpd.Click += (_, _) => onUpdate();
            btnDel.Click += (_, _) => onDelete();
            btnClr.Click += (_, _) => onClear();

            editor.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel, btnClr });
        }

        private void LoadAllServices()
        {
            try
            {
                dgvPackages.DataSource = DatabaseHelper.ExecuteDataTable(
                    "SELECT package_id AS `ID`, package_name AS `Package Name`, price_per_guest AS `Price/Guest`, min_guests AS `Min Guests`, COALESCE(description, '') AS `Description`, is_active AS `Active` FROM catering_packages ORDER BY package_id;");

                dgvVenues.DataSource = DatabaseHelper.ExecuteDataTable(
                    "SELECT venue_id AS `ID`, venue_name AS `Venue Name`, location_area AS `Area`, address AS `Address`, max_capacity AS `Max Capacity`, COALESCE(description, '') AS `Description`, is_active AS `Active` FROM venues ORDER BY venue_id;");

                dgvStylings.DataSource = DatabaseHelper.ExecuteDataTable(
                    "SELECT styling_id AS `ID`, styling_name AS `Styling Name`, theme_category AS `Theme Category`, additional_fee AS `Additional Fee`, COALESCE(description, '') AS `Description`, is_active AS `Active` FROM event_stylings ORDER BY styling_id;");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading service information: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveNewPackage()
        {
            if (string.IsNullOrWhiteSpace(txtPkgName.Text) ||
                !decimal.TryParse(txtPkgPrice.Text.Trim(), out decimal price) || price < 0 ||
                !int.TryParse(txtPkgMin.Text.Trim(), out int min) || min <= 0)
            {
                MessageBox.Show("Enter valid Package Name, Price, and Minimum Guests.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO catering_packages (package_name, price_per_guest, min_guests, description, is_active) VALUES (@n, @p, @m, @d, @a);",
                    new MySqlParameter("@n", txtPkgName.Text.Trim()),
                    new MySqlParameter("@p", price),
                    new MySqlParameter("@m", min),
                    new MySqlParameter("@d", txtPkgDesc.Text.Trim()),
                    new MySqlParameter("@a", chkPkgActive.Checked ? 1 : 0));
                LoadAllServices();
                RefreshEditorLookups();
                MessageBox.Show("Package added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error adding package: " + ex.Message); }
        }

        private void UpdatePackage()
        {
            if (!_selectedPackageId.HasValue) { MessageBox.Show("Select a package row first."); return; }
            if (string.IsNullOrWhiteSpace(txtPkgName.Text) ||
                !decimal.TryParse(txtPkgPrice.Text.Trim(), out decimal price) || price < 0 ||
                !int.TryParse(txtPkgMin.Text.Trim(), out int min) || min <= 0)
            {
                MessageBox.Show("Enter valid Package Name, Price, and Minimum Guests.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE catering_packages SET package_name=@n, price_per_guest=@p, min_guests=@m, description=@d, is_active=@a WHERE package_id=@id;",
                    new MySqlParameter("@n", txtPkgName.Text.Trim()),
                    new MySqlParameter("@p", price),
                    new MySqlParameter("@m", min),
                    new MySqlParameter("@d", txtPkgDesc.Text.Trim()),
                    new MySqlParameter("@a", chkPkgActive.Checked ? 1 : 0),
                    new MySqlParameter("@id", _selectedPackageId.Value));
                LoadAllServices();
                RefreshEditorLookups();
                MessageBox.Show("Package updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error updating package: " + ex.Message); }
        }

        private void DeletePackage()
        {
            if (!_selectedPackageId.HasValue) { MessageBox.Show("Select a package row first."); return; }
            if (MessageBox.Show("Delete selected package?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM catering_packages WHERE package_id=@id;", new MySqlParameter("@id", _selectedPackageId.Value));
                _selectedPackageId = null;
                LoadAllServices();
                RefreshEditorLookups();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting package: " + ex.Message); }
        }

        private void SaveNewVenue()
        {
            if (string.IsNullOrWhiteSpace(txtVenueName.Text) || string.IsNullOrWhiteSpace(txtVenueArea.Text) ||
                string.IsNullOrWhiteSpace(txtVenueAddress.Text) || !int.TryParse(txtVenueCap.Text.Trim(), out int cap) || cap <= 0)
            {
                MessageBox.Show("Enter valid Venue Name, Area, Address, and Capacity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO venues (venue_name, location_area, address, max_capacity, description, is_active) VALUES (@n, @ar, @ad, @c, @d, @ac);",
                    new MySqlParameter("@n", txtVenueName.Text.Trim()),
                    new MySqlParameter("@ar", txtVenueArea.Text.Trim()),
                    new MySqlParameter("@ad", txtVenueAddress.Text.Trim()),
                    new MySqlParameter("@c", cap),
                    new MySqlParameter("@d", txtVenueDesc.Text.Trim()),
                    new MySqlParameter("@ac", chkVenueActive.Checked ? 1 : 0));
                LoadAllServices();
                RefreshEditorLookups();
                MessageBox.Show("Venue added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error adding venue: " + ex.Message); }
        }

        private void UpdateVenue()
        {
            if (!_selectedVenueId.HasValue) { MessageBox.Show("Select a venue row first."); return; }
            if (string.IsNullOrWhiteSpace(txtVenueName.Text) || string.IsNullOrWhiteSpace(txtVenueArea.Text) ||
                string.IsNullOrWhiteSpace(txtVenueAddress.Text) || !int.TryParse(txtVenueCap.Text.Trim(), out int cap) || cap <= 0)
            {
                MessageBox.Show("Enter valid Venue Name, Area, Address, and Capacity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE venues SET venue_name=@n, location_area=@ar, address=@ad, max_capacity=@c, description=@d, is_active=@ac WHERE venue_id=@id;",
                    new MySqlParameter("@n", txtVenueName.Text.Trim()),
                    new MySqlParameter("@ar", txtVenueArea.Text.Trim()),
                    new MySqlParameter("@ad", txtVenueAddress.Text.Trim()),
                    new MySqlParameter("@c", cap),
                    new MySqlParameter("@d", txtVenueDesc.Text.Trim()),
                    new MySqlParameter("@ac", chkVenueActive.Checked ? 1 : 0),
                    new MySqlParameter("@id", _selectedVenueId.Value));
                LoadAllServices();
                RefreshEditorLookups();
                MessageBox.Show("Venue updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error updating venue: " + ex.Message); }
        }

        private void DeleteVenue()
        {
            if (!_selectedVenueId.HasValue) { MessageBox.Show("Select a venue row first."); return; }
            if (MessageBox.Show("Delete selected venue?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM venues WHERE venue_id=@id;", new MySqlParameter("@id", _selectedVenueId.Value));
                _selectedVenueId = null;
                LoadAllServices();
                RefreshEditorLookups();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting venue: " + ex.Message); }
        }

        private void SaveNewStyling()
        {
            if (string.IsNullOrWhiteSpace(txtStyleName.Text) || string.IsNullOrWhiteSpace(txtStyleTheme.Text) ||
                !decimal.TryParse(txtStyleFee.Text.Trim(), out decimal fee) || fee < 0)
            {
                MessageBox.Show("Enter valid Styling Name, Theme Category, and Additional Fee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO event_stylings (styling_name, theme_category, additional_fee, description, is_active) VALUES (@n, @t, @f, @d, @a);",
                    new MySqlParameter("@n", txtStyleName.Text.Trim()),
                    new MySqlParameter("@t", txtStyleTheme.Text.Trim()),
                    new MySqlParameter("@f", fee),
                    new MySqlParameter("@d", txtStyleDesc.Text.Trim()),
                    new MySqlParameter("@a", chkStyleActive.Checked ? 1 : 0));
                LoadAllServices();
                RefreshEditorLookups();
                MessageBox.Show("Event styling added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error adding styling: " + ex.Message); }
        }

        private void UpdateStyling()
        {
            if (!_selectedStylingId.HasValue) { MessageBox.Show("Select a styling row first."); return; }
            if (string.IsNullOrWhiteSpace(txtStyleName.Text) || string.IsNullOrWhiteSpace(txtStyleTheme.Text) ||
                !decimal.TryParse(txtStyleFee.Text.Trim(), out decimal fee) || fee < 0)
            {
                MessageBox.Show("Enter valid Styling Name, Theme Category, and Additional Fee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE event_stylings SET styling_name=@n, theme_category=@t, additional_fee=@f, description=@d, is_active=@a WHERE styling_id=@id;",
                    new MySqlParameter("@n", txtStyleName.Text.Trim()),
                    new MySqlParameter("@t", txtStyleTheme.Text.Trim()),
                    new MySqlParameter("@f", fee),
                    new MySqlParameter("@d", txtStyleDesc.Text.Trim()),
                    new MySqlParameter("@a", chkStyleActive.Checked ? 1 : 0),
                    new MySqlParameter("@id", _selectedStylingId.Value));
                LoadAllServices();
                RefreshEditorLookups();
                MessageBox.Show("Event styling updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error updating styling: " + ex.Message); }
        }

        private void DeleteStyling()
        {
            if (!_selectedStylingId.HasValue) { MessageBox.Show("Select a styling row first."); return; }
            if (MessageBox.Show("Delete selected styling?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM event_stylings WHERE styling_id=@id;", new MySqlParameter("@id", _selectedStylingId.Value));
                _selectedStylingId = null;
                LoadAllServices();
                RefreshEditorLookups();
            }
            catch (Exception ex) { MessageBox.Show("Error deleting styling: " + ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _isLoggingOut = true;
            UserSession.ReturnToLogin(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            LoadBookings();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            LoadAllServices();
        }
    }
}
