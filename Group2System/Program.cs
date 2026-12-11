using System;
using System.Linq;
using System.Windows.Forms;
using CateringSystem;
using MySql.Data.MySqlClient;

namespace Group2System
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            if (args.Any(a => string.Equals(a, "--verify", StringComparison.OrdinalIgnoreCase)))
            {
                return RunSelfVerification();
            }

            try
            {
                DatabaseHelper.EnsureDatabaseSetup();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Warning: Could not initialize MySQL database.\nMake sure MySQL (XAMPP) is running on localhost:3306.\n\nDetails: " + ex.Message,
                    "Database Connection Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            var loginForm = new LoginForm();
            UserSession.MainLoginForm = loginForm;
            Application.Run(loginForm);
            return 0;
        }

        private static int RunSelfVerification()
        {
            DatabaseHelper.EnsureDatabaseSetup();

            string hash = PasswordHelper.HashPassword("Admin@123");
            if (!PasswordHelper.VerifyPassword("Admin@123", hash) || PasswordHelper.VerifyPassword("Wrong", hash))
                throw new InvalidOperationException("PasswordHelper verification failed.");

            var packages = DatabaseHelper.GetActivePackages();
            var stylings = DatabaseHelper.GetActiveStylings();
            var venues = DatabaseHelper.GetActiveVenues();
            if (packages.Count < 5 || stylings.Count < 5 || venues.Count < 5)
                throw new InvalidOperationException("Seeded lookup counts invalid.");

            long bookingId = DatabaseHelper.ExecuteInsertAndGetId(
                @"INSERT INTO bookings
                  (full_name, email, contact_number, event_type, event_date, estimated_guests,
                   catering_package, event_styling, venue_location, estimated_total, status)
                  VALUES
                  (@name, @email, @contact, @etype, @edate, @guests, @pkg, @styling, @venue, @total, 'Pending');",
                new MySqlParameter("@name", "Self Verify"),
                new MySqlParameter("@email", "verify@tombites.local"),
                new MySqlParameter("@contact", "09171234567"),
                new MySqlParameter("@etype", "Wedding"),
                new MySqlParameter("@edate", DateTime.Today.AddDays(10)),
                new MySqlParameter("@guests", 120),
                new MySqlParameter("@pkg", "Imperial Maroon Feast"),
                new MySqlParameter("@styling", "Velvet & Candlelight"),
                new MySqlParameter("@venue", "The Glass Pavilion"),
                new MySqlParameter("@total", 10450.00m));

            DatabaseHelper.ExecuteNonQuery("DELETE FROM bookings WHERE booking_id = @id;",
                new MySqlParameter("@id", bookingId));

            UserSession.SetUser(1, "Test", "Admin", "admin@tombites.com", "Admin");
            using (var f1 = new LoginForm())
            using (var f2 = new RegisterForm())
            using (var f3 = new Form2())
            using (var f4 = new BookingForm("Imperial Maroon Feast"))
            using (var f5 = new AdminDashboard())
            using (var f6 = new SuperAdminDashboard())
            {
                _ = (f1.Text, f2.Text, f3.Text, f4.Text, f5.Text, f6.Text);
            }
            UserSession.Clear();

            Console.WriteLine($"VERIFY_OK packages={packages.Count} stylings={stylings.Count} venues={venues.Count} testBookingId={bookingId}");
            return 0;
        }
    }
}
