using System.Windows.Forms;

namespace Group2System
{
    public static class UserSession
    {
        public static int? UserId { get; private set; }
        public static string FirstName { get; private set; } = string.Empty;
        public static string LastName { get; private set; } = string.Empty;
        public static string Email { get; private set; } = string.Empty;
        public static string Role { get; private set; } = "Guest";
        public static bool IsGuest { get; private set; } = true;

        public static LoginForm? MainLoginForm { get; set; }

        public static string FullName =>
            IsGuest ? "Guest" : $"{FirstName} {LastName}".Trim();

        public static void SetUser(int userId, string firstName, string lastName, string email, string role)
        {
            UserId = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Role = string.IsNullOrWhiteSpace(role) ? "Customer" : role.Trim();
            IsGuest = false;
        }

        public static void SetGuest()
        {
            UserId = null;
            FirstName = "Guest";
            LastName = string.Empty;
            Email = string.Empty;
            Role = "Guest";
            IsGuest = true;
        }

        public static void Clear()
        {
            UserId = null;
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            Role = "Guest";
            IsGuest = true;
        }

        public static void ReturnToLogin(Form currentForm)
        {
            Clear();
            if (MainLoginForm != null && !MainLoginForm.IsDisposed)
            {
                MainLoginForm.ResetInputs();
                MainLoginForm.Show();
                MainLoginForm.BringToFront();
            }
            else
            {
                var login = new LoginForm();
                MainLoginForm = login;
                login.Show();
            }
            currentForm.Close();
        }
    }
}
