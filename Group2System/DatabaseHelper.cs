using System;
using System.Collections.Generic;
using System.Data;
using CateringSystem;
using MySql.Data.MySqlClient;

namespace Group2System
{
    public static class DatabaseHelper
    {
        private const string ServerConnectionString = "server=localhost;uid=root;pwd=;";
        public const string ConnectionString = "server=localhost;database=catering_booking_db;uid=root;pwd=;";

        public static MySqlConnection GetOpenConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static void EnsureDatabaseSetup()
        {
            using (var serverConn = new MySqlConnection(ServerConnectionString))
            {
                serverConn.Open();
                using var createDb = new MySqlCommand(
                    "CREATE DATABASE IF NOT EXISTS `catering_booking_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
                    serverConn);
                createDb.ExecuteNonQuery();
            }

            using var conn = GetOpenConnection();

            string[] ddlStatements =
            {
                @"CREATE TABLE IF NOT EXISTS `users` (
                    `user_id` INT NOT NULL AUTO_INCREMENT,
                    `first_name` VARCHAR(100) NOT NULL,
                    `last_name` VARCHAR(100) NOT NULL,
                    `email` VARCHAR(150) NOT NULL,
                    `password` VARCHAR(255) NOT NULL,
                    `Role` VARCHAR(20) NOT NULL DEFAULT 'Customer',
                    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    PRIMARY KEY (`user_id`),
                    UNIQUE KEY `uq_users_email` (`email`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",

                @"CREATE TABLE IF NOT EXISTS `catering_packages` (
                    `package_id` INT NOT NULL AUTO_INCREMENT,
                    `package_name` VARCHAR(150) NOT NULL,
                    `price_per_guest` DECIMAL(10,2) NOT NULL,
                    `min_guests` INT NOT NULL DEFAULT 50,
                    `description` TEXT NULL,
                    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
                    PRIMARY KEY (`package_id`),
                    UNIQUE KEY `uq_package_name` (`package_name`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",

                @"CREATE TABLE IF NOT EXISTS `venues` (
                    `venue_id` INT NOT NULL AUTO_INCREMENT,
                    `venue_name` VARCHAR(150) NOT NULL,
                    `location_area` VARCHAR(100) NOT NULL,
                    `address` VARCHAR(255) NOT NULL,
                    `max_capacity` INT NOT NULL DEFAULT 300,
                    `description` TEXT NULL,
                    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
                    PRIMARY KEY (`venue_id`),
                    UNIQUE KEY `uq_venue_name` (`venue_name`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",

                @"CREATE TABLE IF NOT EXISTS `event_stylings` (
                    `styling_id` INT NOT NULL AUTO_INCREMENT,
                    `styling_name` VARCHAR(150) NOT NULL,
                    `theme_category` VARCHAR(100) NOT NULL,
                    `description` TEXT NULL,
                    `additional_fee` DECIMAL(10,2) NOT NULL DEFAULT 0.00,
                    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
                    PRIMARY KEY (`styling_id`),
                    UNIQUE KEY `uq_styling_name` (`styling_name`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;",

                @"CREATE TABLE IF NOT EXISTS `bookings` (
                    `booking_id` INT NOT NULL AUTO_INCREMENT,
                    `user_id` INT NULL,
                    `full_name` VARCHAR(150) NOT NULL,
                    `email` VARCHAR(150) NOT NULL,
                    `contact_number` VARCHAR(50) NOT NULL,
                    `event_type` VARCHAR(100) NOT NULL,
                    `event_date` DATE NOT NULL,
                    `estimated_guests` INT NOT NULL,
                    `catering_package` VARCHAR(150) NOT NULL,
                    `event_styling` VARCHAR(150) NOT NULL,
                    `venue_location` VARCHAR(150) NOT NULL,
                    `estimated_total` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
                    `message` TEXT NULL,
                    `status` VARCHAR(30) NOT NULL DEFAULT 'Pending',
                    `admin_notes` TEXT NULL,
                    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    PRIMARY KEY (`booking_id`),
                    KEY `idx_bookings_user_id` (`user_id`),
                    KEY `idx_bookings_email` (`email`),
                    KEY `idx_bookings_status` (`status`)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
            };

            foreach (string sql in ddlStatements)
            {
                using var cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }

            SeedDefaultPackages(conn);
            SeedDefaultVenues(conn);
            SeedDefaultStylings(conn);
            MigrateLegacyUsdSeedPrices(conn);
            SeedDefaultAdminAccounts(conn);
        }

        private static void MigrateLegacyUsdSeedPrices(MySqlConnection conn)
        {
            using var checkCmd = new MySqlCommand(
                "SELECT COUNT(*) FROM catering_packages WHERE package_name = 'Imperial Maroon Feast' AND price_per_guest = 85.00;",
                conn);
            if (Convert.ToInt64(checkCmd.ExecuteScalar()) == 0)
                return;

            var pkgUpdates = new (string Name, decimal Price)[]
            {
                ("Imperial Maroon Feast", 4250.00m),
                ("Classic Champagne Buffet", 3250.00m),
                ("Intimate Soiree Plated", 2500.00m),
                ("Grand Royal Debutante Gala", 3750.00m),
                ("Executive and Family Celebration", 2250.00m)
            };
            foreach (var p in pkgUpdates)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE catering_packages SET price_per_guest = @p WHERE package_name = @n AND price_per_guest < 500;",
                    conn);
                cmd.Parameters.AddWithValue("@p", p.Price);
                cmd.Parameters.AddWithValue("@n", p.Name);
                cmd.ExecuteNonQuery();
            }

            var styleUpdates = new (string Name, decimal Fee)[]
            {
                ("Velvet & Candlelight", 12500.00m),
                ("Botanical Conservatory", 10000.00m),
                ("Modern Minimalist Gala", 11000.00m),
                ("Champagne Chandelier Royale", 17500.00m),
                ("Whimsical Pastel Pavilion", 9000.00m)
            };
            foreach (var s in styleUpdates)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE event_stylings SET additional_fee = @f WHERE styling_name = @n AND additional_fee < 1000;",
                    conn);
                cmd.Parameters.AddWithValue("@f", s.Fee);
                cmd.Parameters.AddWithValue("@n", s.Name);
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultPackages(MySqlConnection conn)
        {
            using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM catering_packages;", conn);
            long count = Convert.ToInt64(countCmd.ExecuteScalar());
            if (count > 0) return;

            var packages = new (string Name, decimal Price, int MinGuests, string Desc)[]
            {
                ("Imperial Maroon Feast", 4250.00m, 100, "Vogue Tier multi-course gourmet banquet with complete event setup & amenities."),
                ("Classic Champagne Buffet", 3250.00m, 100, "Elegant champagne buffet spread with carving station & formal table service."),
                ("Intimate Soiree Plated", 2500.00m, 20, "Curated plated fine dining ideal for intimate milestones and private gatherings."),
                ("Grand Royal Debutante Gala", 3750.00m, 100, "Full debut ballroom banquet with 18 Roses & 18 Shots coordination setup."),
                ("Executive and Family Celebration", 2250.00m, 50, "Refined corporate luncheons and warm family celebration buffet.")
            };

            const string sql = @"INSERT INTO catering_packages (package_name, price_per_guest, min_guests, description, is_active)
                                 VALUES (@name, @price, @min, @desc, 1);";
            foreach (var p in packages)
            {
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", p.Name);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@min", p.MinGuests);
                cmd.Parameters.AddWithValue("@desc", p.Desc);
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultVenues(MySqlConnection conn)
        {
            using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM venues;", conn);
            long count = Convert.ToInt64(countCmd.ExecuteScalar());
            if (count > 0) return;

            var venues = new (string Name, string Area, string Address, int Capacity, string Desc)[]
            {
                ("The Glass Pavilion", "Laguna", "Lot 14 Maharlika Highway, Brgy. San Vicente, San Pedro, Laguna 4023", 350, "Floor-to-ceiling glass conservatory surrounded by manicured gardens."),
                ("Hacienda Solange", "Cavite", "Km. 48 Emilio Aguinaldo Highway, Brgy. Lalaan II, Silang, Cavite 4118", 450, "Spanish-colonial estate with vaulted timber ceilings and breezy verandas."),
                ("Casa Bella Ridge Estates", "Batangas", "Tagaytay-Nasugbu Ridge Road, Brgy. Laurel, Talisay, Batangas 4220", 250, "Panoramic highlands terrace overlooking Taal Lake for sunset celebrations."),
                ("Nuvali Lakeside Conservatory", "Laguna", "Lakeside Drive, Brgy. Canlubang, Santa Rosa, Laguna 4026", 400, "Expansive waterfront glass hall and open-air lawn."),
                ("Alfonso Pines Manor", "Cavite", "Luksuhin-Mangas Road, Brgy. Buck Estate, Alfonso, Cavite 4123", 300, "Cool mountain-breeze sanctuary framed by towering pine trees and stone courtyards.")
            };

            const string sql = @"INSERT INTO venues (venue_name, location_area, address, max_capacity, description, is_active)
                                 VALUES (@name, @area, @addr, @cap, @desc, 1);";
            foreach (var v in venues)
            {
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", v.Name);
                cmd.Parameters.AddWithValue("@area", v.Area);
                cmd.Parameters.AddWithValue("@addr", v.Address);
                cmd.Parameters.AddWithValue("@cap", v.Capacity);
                cmd.Parameters.AddWithValue("@desc", v.Desc);
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultStylings(MySqlConnection conn)
        {
            using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM event_stylings;", conn);
            long count = Convert.ToInt64(countCmd.ExecuteScalar());
            if (count > 0) return;

            var stylings = new (string Name, string Theme, string Desc, decimal Fee)[]
            {
                ("Velvet & Candlelight", "OXBLOOD AND BURNISHED GOLD", "Lush burgundy florals, gold-rimmed chargers, tapered candles, and draped velvet accents.", 12500.00m),
                ("Botanical Conservatory", "GARDEN ELEGANCE", "Cascading white orchids, organic greenery arches, crystal glassware, and natural accents.", 10000.00m),
                ("Modern Minimalist Gala", "ARCHITECTURAL EDITORIAL", "Sculptural monochromatic arrangements, sleek seating, and warm ambient uplighting.", 11000.00m),
                ("Champagne Chandelier Royale", "CLASSIC BALLROOM LUXURY", "Crystal ceiling chandeliers, mirrored aisle runners, and ivory rose centerpieces.", 17500.00m),
                ("Whimsical Pastel Pavilion", "DEBUT AND KIDDIE CELEBRATION", "Custom backdrop installations, pastel floral clouds, dessert pedestals, and themed props.", 9000.00m)
            };

            const string sql = @"INSERT INTO event_stylings (styling_name, theme_category, description, additional_fee, is_active)
                                 VALUES (@name, @theme, @desc, @fee, 1);";
            foreach (var s in stylings)
            {
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", s.Name);
                cmd.Parameters.AddWithValue("@theme", s.Theme);
                cmd.Parameters.AddWithValue("@desc", s.Desc);
                cmd.Parameters.AddWithValue("@fee", s.Fee);
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultAdminAccounts(MySqlConnection conn)
        {
            EnsureRoleAccount(conn, "Admin", "TomBites", "Admin", "admin@tombites.com", "Admin@123");
            EnsureRoleAccount(conn, "SuperAdmin", "TomBites", "SuperAdmin", "superadmin@tombites.com", "SuperAdmin@123");
        }

        private static void EnsureRoleAccount(MySqlConnection conn, string role, string firstName, string lastName, string email, string plainPassword)
        {
            using var checkRoleCmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE LOWER(Role) = LOWER(@role);", conn);
            checkRoleCmd.Parameters.AddWithValue("@role", role);
            if (Convert.ToInt64(checkRoleCmd.ExecuteScalar()) > 0)
                return;

            using var checkEmailCmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE LOWER(email) = LOWER(@email);", conn);
            checkEmailCmd.Parameters.AddWithValue("@email", email);
            if (Convert.ToInt64(checkEmailCmd.ExecuteScalar()) > 0)
                return;

            const string insertSql = @"INSERT INTO users (first_name, last_name, email, password, Role)
                                       VALUES (@fn, @ln, @email, @pwd, @role);";
            using var insertCmd = new MySqlCommand(insertSql, conn);
            insertCmd.Parameters.AddWithValue("@fn", firstName);
            insertCmd.Parameters.AddWithValue("@ln", lastName);
            insertCmd.Parameters.AddWithValue("@email", email.ToLowerInvariant());
            insertCmd.Parameters.AddWithValue("@pwd", PasswordHelper.HashPassword(plainPassword));
            insertCmd.Parameters.AddWithValue("@role", role);
            insertCmd.ExecuteNonQuery();
        }

        public static DataTable ExecuteDataTable(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters is { Length: > 0 })
                cmd.Parameters.AddRange(parameters);

            using var adapter = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters is { Length: > 0 })
                cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters is { Length: > 0 })
                cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }

        public static long ExecuteInsertAndGetId(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters is { Length: > 0 })
                cmd.Parameters.AddRange(parameters);
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        public static List<(string Name, decimal PricePerGuest, int MinGuests)> GetActivePackages()
        {
            var list = new List<(string, decimal, int)>();
            DataTable dt = ExecuteDataTable(
                "SELECT package_name, price_per_guest, min_guests FROM catering_packages WHERE is_active = 1 ORDER BY package_id;");
            foreach (DataRow row in dt.Rows)
            {
                list.Add((
                    row["package_name"].ToString() ?? "",
                    Convert.ToDecimal(row["price_per_guest"]),
                    Convert.ToInt32(row["min_guests"])));
            }
            return list;
        }

        public static List<(string Name, decimal AdditionalFee)> GetActiveStylings()
        {
            var list = new List<(string, decimal)>();
            DataTable dt = ExecuteDataTable(
                "SELECT styling_name, additional_fee FROM event_stylings WHERE is_active = 1 ORDER BY styling_id;");
            foreach (DataRow row in dt.Rows)
            {
                list.Add((
                    row["styling_name"].ToString() ?? "",
                    Convert.ToDecimal(row["additional_fee"])));
            }
            return list;
        }

        public static List<(string Name, int MaxCapacity)> GetActiveVenues()
        {
            var list = new List<(string, int)>();
            DataTable dt = ExecuteDataTable(
                "SELECT venue_name, max_capacity FROM venues WHERE is_active = 1 ORDER BY venue_id;");
            foreach (DataRow row in dt.Rows)
            {
                list.Add((
                    row["venue_name"].ToString() ?? "",
                    Convert.ToInt32(row["max_capacity"])));
            }
            return list;
        }
    }
}
