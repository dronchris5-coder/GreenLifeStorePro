using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GreenLifeStore.Helpers
{
    /// <summary>
    /// Provides input validation methods for all forms.
    /// Centralises validation logic to avoid code duplication.
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Returns true if string is not null or whitespace.
        /// </summary>
        public static bool IsNotEmpty(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Returns true if string is a valid positive decimal number.
        /// </summary>
        public static bool IsValidDecimal(string value, out decimal result)
        {
            return decimal.TryParse(value, out result) && result >= 0;
        }

        /// <summary>
        /// Returns true if string is a valid positive integer.
        /// </summary>
        public static bool IsValidPositiveInt(string value, out int result)
        {
            return int.TryParse(value, out result) && result >= 0;
        }

        /// <summary>
        /// Returns true if email format is valid (basic check).
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true; // optional field
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>
        /// Returns true if password meets minimum length requirement.
        /// </summary>
        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }

        /// <summary>
        /// Highlights a TextBox in red if invalid, green if valid.
        /// </summary>
        public static void SetFieldState(TextBox textBox, bool isValid)
        {
            textBox.BackColor = isValid
                ? System.Drawing.Color.White
                : System.Drawing.Color.FromArgb(255, 220, 220);
        }

        /// <summary>
        /// Validates a product form. Returns true if all fields are valid.
        /// </summary>
        public static bool ValidateProductForm(
            string name, string priceStr, string stockStr,
            out decimal price, out int stock, out string errorMessage)
        {
            price = 0; stock = 0; errorMessage = "";

            if (!IsNotEmpty(name))
            { errorMessage = "Product name is required."; return false; }

            if (!IsValidDecimal(priceStr, out price) || price <= 0)
            { errorMessage = "Price must be a valid positive number."; return false; }

            if (!IsValidPositiveInt(stockStr, out stock))
            { errorMessage = "Stock must be a valid non-negative number."; return false; }

            return true;
        }

        /// <summary>
        /// Validates login fields. Returns true if both are filled.
        /// </summary>
        public static bool ValidateLoginForm(string username, string password, out string error)
        {
            error = "";
            if (!IsNotEmpty(username)) { error = "Username is required."; return false; }
            if (!IsNotEmpty(password)) { error = "Password is required."; return false; }
            return true;
        }

        /// <summary>
        /// Shows a styled error message box.
        /// </summary>
        public static void ShowError(string message, string title = "Validation Error")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Shows a success message box.
        /// </summary>
        public static void ShowSuccess(string message, string title = "Success")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
