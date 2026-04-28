using System;

namespace GreenLifeStore.Models
{
    /// <summary>
    /// Represents a customer registered in GreenLife Organic Store.
    /// Inherits from User base class for shared login functionality.
    /// </summary>
    public abstract class User
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        // Abstract method: each user type must implement role label
        public abstract string GetRole();

        /// <summary>
        /// Validates that required login fields are not empty.
        /// </summary>
        public bool ValidateLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password);
        }
    }

    /// <summary>
    /// Customer user with shopping-specific properties.
    /// Inherits shared user fields from User base class.
    /// </summary>
    public class Customer : User
    {
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime RegisteredDate { get; set; }

        public Customer()
        {
            RegisteredDate = DateTime.Now;
        }

        public Customer(string username, string password, string fullName,
                        string email, string phone, string address)
        {
            Username = username;
            Password = password;
            FullName = fullName;
            Email = email;
            Phone = phone;
            Address = address;
            RegisteredDate = DateTime.Now;
        }

        public override string GetRole() => "Customer";

        /// <summary>
        /// Validates all registration fields.
        /// </summary>
        public bool ValidateRegistration(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Username))
            { errorMessage = "Username is required."; return false; }

            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
            { errorMessage = "Password must be at least 6 characters."; return false; }

            if (string.IsNullOrWhiteSpace(FullName))
            { errorMessage = "Full name is required."; return false; }

            if (!string.IsNullOrWhiteSpace(Email) && !Email.Contains("@"))
            { errorMessage = "Invalid email format."; return false; }

            return true;
        }

        public override string ToString()
        {
            return $"{FullName} (@{Username})";
        }
    }

    /// <summary>
    /// Admin user with elevated store management permissions.
    /// Inherits shared user fields from User base class.
    /// </summary>
    public class Admin : User
    {
        public DateTime CreatedDate { get; set; }

        public Admin()
        {
            CreatedDate = DateTime.Now;
        }

        public override string GetRole() => "Admin";

        public override string ToString()
        {
            return $"Admin: {FullName} (@{Username})";
        }
    }
}
