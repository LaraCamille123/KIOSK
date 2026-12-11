using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public partial class BookingForm : Form
    {
        private readonly string? _preselectedPackage;
        private readonly string? _preselectedVenue;
        private readonly string? _preselectedStyling;

        private readonly Dictionary<string, (decimal Price, int MinGuests)> _packageInfo =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, decimal> _stylingFees =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _venueCapacities =
            new(StringComparer.OrdinalIgnoreCase);

        private DateTimePicker dtpEventDate = null!;
        private Label lblEstimatedTotal = null!;
        private Label lblBookingHint = null!;

        public BookingForm(
            string? preselectedPackage = null,
            string? preselectedVenue = null,
            string? preselectedStyling = null)
        {
            _preselectedPackage = preselectedPackage;
            _preselectedVenue = preselectedVenue;
            _preselectedStyling = preselectedStyling;

            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            ConfigureBookingFields();
            LoadLookupData();
            PrefillDefaults();
            UpdateEstimatedTotal();
        }

        private void ConfigureBookingFields()
        {
            comboBox5.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox6.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox7.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox8.DropDownStyle = ComboBoxStyle.DropDownList;

            textBox9.Multiline = true;
            textBox9.Size = new Size(615, 72);
            textBox9.ScrollBars = ScrollBars.Vertical;

            var lblDate = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Regular),
                Location = new Point(72, 362),
                Text = "EVENT DATE*"
            };
            dtpEventDate = new DateTimePicker
            {
                Location = new Point(72, 382),
                Size = new Size(264, 27),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today.AddDays(1),
                Value = DateTime.Today.AddDays(7)
            };

            var lblTotalTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Regular),
                Location = new Point(407, 362),
                Text = "ESTIMATED TOTAL"
            };
            lblEstimatedTotal = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(407, 382),
                Text = "₱0.00"
            };
            lblBookingHint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(72, 524),
                Text = ""
            };

            panel3.Controls.Add(lblDate);
            panel3.Controls.Add(dtpEventDate);
            panel3.Controls.Add(lblTotalTitle);
            panel3.Controls.Add(lblEstimatedTotal);
            panel3.Controls.Add(lblBookingHint);

            textBox7.TextChanged += (_, _) => UpdateEstimatedTotal();
            comboBox7.SelectedIndexChanged += (_, _) => UpdateEstimatedTotal();
            comboBox6.SelectedIndexChanged += (_, _) => UpdateEstimatedTotal();
            comboBox5.SelectedIndexChanged += (_, _) => UpdateEstimatedTotal();

            button1.Cursor = Cursors.Hand;
            button2.Cursor = Cursors.Hand;
        }

        private void LoadLookupData()
        {
            comboBox7.Items.Clear();
            comboBox6.Items.Clear();
            comboBox5.Items.Clear();
            _packageInfo.Clear();
            _stylingFees.Clear();
            _venueCapacities.Clear();

            try
            {
                foreach (var pkg in DatabaseHelper.GetActivePackages())
                {
                    _packageInfo[pkg.Name] = (pkg.PricePerGuest, pkg.MinGuests);
                    comboBox7.Items.Add(pkg.Name);
                }

                foreach (var styling in DatabaseHelper.GetActiveStylings())
                {
                    _stylingFees[styling.Name] = styling.AdditionalFee;
                    comboBox6.Items.Add(styling.Name);
                }

                foreach (var venue in DatabaseHelper.GetActiveVenues())
                {
                    _venueCapacities[venue.Name] = venue.MaxCapacity;
                    comboBox5.Items.Add(venue.Name);
                }
            }
            catch
            {
                // Fallback defaults if database lookup fails
            }

            if (comboBox7.Items.Count == 0)
            {
                var defaults = new (string, decimal, int)[]
                {
                    ("Imperial Maroon Feast", 4250m, 100),
                    ("Classic Champagne Buffet", 3250m, 100),
                    ("Intimate Soiree Plated", 2500m, 20),
                    ("Grand Royal Debutante Gala", 3750m, 100),
                    ("Executive and Family Celebration", 2250m, 50)
                };
                foreach (var d in defaults)
                {
                    _packageInfo[d.Item1] = (d.Item2, d.Item3);
                    comboBox7.Items.Add(d.Item1);
                }
            }

            if (comboBox6.Items.Count == 0)
            {
                var defaults = new (string, decimal)[]
                {
                    ("Velvet & Candlelight", 12500m),
                    ("Botanical Conservatory", 10000m),
                    ("Modern Minimalist Gala", 11000m),
                    ("Champagne Chandelier Royale", 17500m),
                    ("Whimsical Pastel Pavilion", 9000m)
                };
                foreach (var d in defaults)
                {
                    _stylingFees[d.Item1] = d.Item2;
                    comboBox6.Items.Add(d.Item1);
                }
            }

            if (comboBox5.Items.Count == 0)
            {
                var defaults = new (string, int)[]
                {
                    ("The Glass Pavilion", 350),
                    ("Hacienda Solange", 450),
                    ("Casa Bella Ridge Estates", 250),
                    ("Nuvali Lakeside Conservatory", 400),
                    ("Alfonso Pines Manor", 300)
                };
                foreach (var d in defaults)
                {
                    _venueCapacities[d.Item1] = d.Item2;
                    comboBox5.Items.Add(d.Item1);
                }
            }
        }

        private void PrefillDefaults()
        {
            if (!UserSession.IsGuest)
            {
                textBox8.Text = UserSession.FullName;
                textBox5.Text = UserSession.Email;
            }

            if (comboBox8.Items.Count > 0 && comboBox8.SelectedIndex < 0)
                comboBox8.SelectedIndex = 0;

            SelectComboItem(comboBox7, _preselectedPackage);
            SelectComboItem(comboBox5, _preselectedVenue);
            SelectComboItem(comboBox6, _preselectedStyling);

            if (comboBox7.SelectedIndex < 0 && comboBox7.Items.Count > 0)
                comboBox7.SelectedIndex = 0;
            if (comboBox6.SelectedIndex < 0 && comboBox6.Items.Count > 0)
                comboBox6.SelectedIndex = 0;
            if (comboBox5.SelectedIndex < 0 && comboBox5.Items.Count > 0)
                comboBox5.SelectedIndex = 0;

            if (string.IsNullOrWhiteSpace(textBox7.Text))
                textBox7.Text = "100";
        }

        private static void SelectComboItem(ComboBox combo, string? target)
        {
            if (string.IsNullOrWhiteSpace(target)) return;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                string item = combo.Items[i]?.ToString() ?? string.Empty;
                if (string.Equals(item, target, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private decimal CalculateEstimatedTotal(out int guests, out int minGuests, out int maxCapacity)
        {
            int.TryParse(textBox7.Text.Trim(), out guests);
            string pkgName = comboBox7.SelectedItem?.ToString() ?? string.Empty;
            string stylingName = comboBox6.SelectedItem?.ToString() ?? string.Empty;
            string venueName = comboBox5.SelectedItem?.ToString() ?? string.Empty;

            decimal pricePerGuest = _packageInfo.TryGetValue(pkgName, out var pkg) ? pkg.Price : 0m;
            minGuests = _packageInfo.TryGetValue(pkgName, out var pkgMin) ? pkgMin.MinGuests : 1;
            decimal stylingFee = _stylingFees.TryGetValue(stylingName, out decimal fee) ? fee : 0m;
            maxCapacity = _venueCapacities.TryGetValue(venueName, out int cap) ? cap : 1000;

            if (guests <= 0) return 0m;
            return (guests * pricePerGuest) + stylingFee;
        }

        private void UpdateEstimatedTotal()
        {
            decimal total = CalculateEstimatedTotal(out int guests, out int minGuests, out int maxCap);
            string pkgName = comboBox7.SelectedItem?.ToString() ?? string.Empty;
            string stylingName = comboBox6.SelectedItem?.ToString() ?? string.Empty;
            decimal pricePerGuest = _packageInfo.TryGetValue(pkgName, out var pkg) ? pkg.Price : 0m;
            decimal stylingFee = _stylingFees.TryGetValue(stylingName, out decimal fee) ? fee : 0m;

            lblEstimatedTotal.Text = guests > 0
                ? $"₱{total:N2}"
                : "₱0.00";

            lblBookingHint.Text =
                $"Package: ₱{pricePerGuest:N0}/guest (Min {minGuests} pax)  •  Styling: +₱{stylingFee:N0}  •  Venue Max: {maxCap} guests";
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateEstimatedTotal();
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            string fullName = textBox8.Text.Trim();
            string email = textBox5.Text.Trim().ToLowerInvariant();
            string contact = textBox6.Text.Trim();
            string eventType = comboBox8.SelectedItem?.ToString() ?? string.Empty;
            string packageName = comboBox7.SelectedItem?.ToString() ?? string.Empty;
            string stylingName = comboBox6.SelectedItem?.ToString() ?? string.Empty;
            string venueName = comboBox5.SelectedItem?.ToString() ?? string.Empty;
            string message = textBox9.Text.Trim();
            DateTime eventDate = dtpEventDate.Value.Date;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(contact) || string.IsNullOrEmpty(eventType) ||
                string.IsNullOrEmpty(packageName) || string.IsNullOrEmpty(stylingName) ||
                string.IsNullOrEmpty(venueName))
            {
                MessageBox.Show("Please complete all required fields marked with *.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return;
            }

            string digitsOnly = new string(contact.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 7)
            {
                MessageBox.Show("Please enter a valid contact number (at least 7 digits).", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox6.Focus();
                return;
            }

            if (!int.TryParse(textBox7.Text.Trim(), out int guests) || guests <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for Estimated Guests.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox7.Focus();
                return;
            }

            decimal estimatedTotal = CalculateEstimatedTotal(out _, out int minGuests, out int maxCapacity);

            if (guests < minGuests)
            {
                MessageBox.Show(
                    $"'{packageName}' requires a minimum of {minGuests} guests.",
                    "Minimum Guests Requirement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox7.Focus();
                return;
            }

            if (guests > maxCapacity)
            {
                MessageBox.Show(
                    $"'{venueName}' has a maximum capacity of {maxCapacity} guests. Please reduce guest count or pick a larger venue.",
                    "Venue Capacity Exceeded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox7.Focus();
                return;
            }

            try
            {
                const string sql = @"INSERT INTO bookings
                    (user_id, full_name, email, contact_number, event_type, event_date, estimated_guests,
                     catering_package, event_styling, venue_location, estimated_total, message, status)
                    VALUES
                    (@uid, @name, @email, @contact, @etype, @edate, @guests,
                     @pkg, @styling, @venue, @total, @msg, 'Pending');";

                long bookingId = DatabaseHelper.ExecuteInsertAndGetId(
                    sql,
                    new MySqlParameter("@uid", UserSession.UserId.HasValue ? UserSession.UserId.Value : DBNull.Value),
                    new MySqlParameter("@name", fullName),
                    new MySqlParameter("@email", email),
                    new MySqlParameter("@contact", contact),
                    new MySqlParameter("@etype", eventType),
                    new MySqlParameter("@edate", eventDate),
                    new MySqlParameter("@guests", guests),
                    new MySqlParameter("@pkg", packageName),
                    new MySqlParameter("@styling", stylingName),
                    new MySqlParameter("@venue", venueName),
                    new MySqlParameter("@total", estimatedTotal),
                    new MySqlParameter("@msg", string.IsNullOrEmpty(message) ? DBNull.Value : message));

                MessageBox.Show(
                    $"Booking Inquiry Submitted!\n\n" +
                    $"Reference #: {bookingId}\n" +
                    $"Event: {eventType} on {eventDate:MMM dd, yyyy}\n" +
                    $"Package: {packageName}\n" +
                    $"Venue: {venueName}\n" +
                    $"Estimated Total: ₱{estimatedTotal:N2}\n" +
                    $"Status: Pending\n\n" +
                    $"Our Admin team will review and confirm your booking shortly.",
                    "Booking Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to submit booking: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
