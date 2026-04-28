using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GreenLifeStore.Database;
using GreenLifeStore.Helpers;
using GreenLifeStore.Models;

namespace GreenLifeStore.Forms
{
    /// <summary>
    /// Registration form allowing new customers to create an account.
    /// Validates all fields and inserts customer record into database.
    /// </summary>
    public class RegisterForm : Form
    {
        private Panel pnlHeader;
        private Label lblTitle;
        private TextBox txtUsername, txtPassword, txtConfirmPass;
        private TextBox txtFullName, txtEmail, txtPhone, txtAddress;
        private Button btnRegister, btnCancel;
        private Label lblStatus;

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "GreenLife — New Customer Registration";
            this.Size = new Size(500, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 250, 245);

            // Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(56, 142, 60)
            };
            lblTitle = new Label
            {
                Text = "🌱 Create Your Account",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 18)
            };
            pnlHeader.Controls.Add(lblTitle);

            // Helper: creates labeled textbox pairs
            int y = 90;
            Func<string, bool, TextBox> addField = (label, isPass) =>
            {
                var lbl = new Label
                {
                    Text = label,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(33, 33, 33),
                    Location = new Point(40, y),
                    AutoSize = true
                };
                var txt = new TextBox
                {
                    Location = new Point(40, y + 20),
                    Size = new Size(400, 28),
                    Font = new Font("Segoe UI", 10),
                    BorderStyle = BorderStyle.FixedSingle
                };
                if (isPass) txt.PasswordChar = '●';
                this.Controls.AddRange(new Control[] { lbl, txt });
                y += 60;
                return txt;
            };

            txtFullName    = addField("Full Name *", false);
            txtUsername    = addField("Username *", false);
            txtPassword    = addField("Password * (min 6 chars)", true);
            txtConfirmPass = addField("Confirm Password *", true);
            txtEmail       = addField("Email", false);
            txtPhone       = addField("Phone", false);

            var lblAddr = new Label
            {
                Text = "Address",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(40, y),
                AutoSize = true
            };
            txtAddress = new TextBox
            {
                Location = new Point(40, y + 20),
                Size = new Size(400, 28),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            y += 60;

            // Status label
            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                Location = new Point(40, y),
                Size = new Size(400, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            y += 25;

            // Buttons
            btnRegister = new Button
            {
                Text = "CREATE ACCOUNT",
                Size = new Size(195, 42),
                Location = new Point(40, y),
                BackColor = Color.FromArgb(56, 142, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(195, 42),
                Location = new Point(245, y),
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblAddr, txtAddress, lblStatus, btnRegister, btnCancel
            });
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            // Build customer object from form inputs
            Customer customer = new Customer
            {
                FullName = txtFullName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                Email    = txtEmail.Text.Trim(),
                Phone    = txtPhone.Text.Trim(),
                Address  = txtAddress.Text.Trim()
            };

            // Validate using model method
            if (!customer.ValidateRegistration(out string error))
            {
                lblStatus.Text = "❌ " + error;
                return;
            }

            // Check password match
            if (txtPassword.Text != txtConfirmPass.Text)
            {
                lblStatus.Text = "❌ Passwords do not match.";
                return;
            }

            // Check username not already taken
            string checkQuery = "SELECT COUNT(*) FROM Customers WHERE Username=@u";
            object count = DatabaseHelper.ExecuteScalar(checkQuery,
                new SqlParameter[] { new SqlParameter("@u", customer.Username) });

            if (Convert.ToInt32(count) > 0)
            {
                lblStatus.Text = "❌ Username already taken. Choose another.";
                return;
            }

            // Insert into database
            string insertQuery = @"
                INSERT INTO Customers (Username, Password, FullName, Email, Phone, Address)
                VALUES (@u, @p, @fn, @em, @ph, @ad)";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@u",  customer.Username),
                new SqlParameter("@p",  customer.Password),
                new SqlParameter("@fn", customer.FullName),
                new SqlParameter("@em", customer.Email),
                new SqlParameter("@ph", customer.Phone),
                new SqlParameter("@ad", customer.Address)
            };

            int result = DatabaseHelper.ExecuteNonQuery(insertQuery, parameters);

            if (result > 0)
            {
                MessageBox.Show("✅ Account created successfully! You can now login.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                lblStatus.Text = "❌ Registration failed. Please try again.";
            }
        }
    }
}
