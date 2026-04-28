using GreenLifeStore.Models;

namespace GreenLifeStore.Helpers
{
    /// <summary>
    /// Manages the current logged-in user session.
    /// Static class accessible from all forms throughout the application.
    /// </summary>
    public static class SessionManager
    {
        // Current logged-in customer (null if not logged in as customer)
        public static Customer CurrentCustomer { get; private set; }

        // Current logged-in admin (null if not logged in as admin)
        public static Admin CurrentAdmin { get; private set; }

        /// <summary>
        /// Returns true if any user is currently logged in.
        /// </summary>
        public static bool IsLoggedIn =>
            CurrentCustomer != null || CurrentAdmin != null;

        /// <summary>
        /// Returns true if current user is an Admin.
        /// </summary>
        public static bool IsAdmin => CurrentAdmin != null;

        /// <summary>
        /// Returns true if current user is a Customer.
        /// </summary>
        public static bool IsCustomer => CurrentCustomer != null;

        /// <summary>
        /// Sets the session for a logged-in customer.
        /// </summary>
        public static void LoginAsCustomer(Customer customer)
        {
            CurrentCustomer = customer;
            CurrentAdmin = null;
        }

        /// <summary>
        /// Sets the session for a logged-in admin.
        /// </summary>
        public static void LoginAsAdmin(Admin admin)
        {
            CurrentAdmin = admin;
            CurrentCustomer = null;
        }

        /// <summary>
        /// Clears the current session (logout).
        /// </summary>
        public static void Logout()
        {
            CurrentCustomer = null;
            CurrentAdmin = null;
        }

        /// <summary>
        /// Returns the display name of the current user.
        /// </summary>
        public static string GetCurrentUserName()
        {
            if (IsAdmin) return CurrentAdmin.FullName;
            if (IsCustomer) return CurrentCustomer.FullName;
            return "Guest";
        }

        /// <summary>
        /// Returns the role of the current user.
        /// </summary>
        public static string GetCurrentRole()
        {
            if (IsAdmin) return "Admin";
            if (IsCustomer) return "Customer";
            return "None";
        }
    }
}
