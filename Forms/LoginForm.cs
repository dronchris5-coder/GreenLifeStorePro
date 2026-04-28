using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GreenLifeStore.Database;
using GreenLifeStore.Helpers;
using GreenLifeStore.Models;

namespace GreenLifeStore.Forms
{
    /// <summary>
    /// Login form for Admin and Customer authentication.
    /// Provides role-based login with secure validation.
    /// </summary>
    public class LoginForm : Form
    {
        // ─── Controls ───────────────────────────────────────────────────
        private Panel pnlHeader;
        private Label lblTitle, lblSubtitle;
        private RadioButton rbAdmin, rbCustomer;
        private Label lblUsername, lblPassword;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnRegister;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "GreenLife Organic Store — Login";
            this.Size = new Size(480, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 250, 245);

            // ─── Header Panel ───────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.FromArgb(46, 125, 50)
            };

            lblTitle = new Label
            {
                Text = "🌿 GreenLife Store",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            lblSubtitle = new Label
            {
                Text = "Organic • Eco-Friendly • Sustainable",
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                ForeColor = Color.FromArgb(200, 230, 200),
                AutoSize = true,
                Location = new Point(22, 68)
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

            // ─── Role Selection ─────────────────────────────────────────
            var lblRole = new Label
            {
                Text = "Login As:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(50, 145),
                AutoSize = true
            };

            rbAdmin = new RadioButton
            {
                Text = "👔 Admin",
                Font = new Font("Segoe UI", 10),
                Location = new Point(50, 168),
                AutoSize = true,
                ForeColor = Color.FromArgb(46, 125, 50)
            };

            rbCustomer = new RadioButton
            {
                Text = "🛒 Customer",
                Font = new Font("Segoe UI", 10),
                Location = new Point(180, 168),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(46, 125, 50)
            };

            // ─── Username ───────────────────────────────────────────────
            lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(50, 215),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 238),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            // ─── Password ───────────────────────────────────────────────
            lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(50, 285),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 308),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };

            // ─── Error Label ────────────────────────────────────────────
            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                Location = new Point(50, 350),
                Size = new Size(370, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ─── Login Button ───────────────────────────────────────────
            btnLogin = new Button
            {
                Text = "LOGIN",
                Size = new Size(370, 45),
                Location = new Point(50, 378),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // ─── Register Button ────────────────────────────────────────
            btnRegister = new Button
            {
                Text = "New Customer? Register Here",
                Size = new Size(370, 35),
                Location = new Point(50, 435),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(46, 125, 50),
                Font = new Font("Segoe UI", 10, FontStyle.Underline),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            // ─── Add all controls ───────────────────────────────────────
            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblRole, rbAdmin, rbCustomer,
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                lblError, btnLogin, btnRegister
            });
        }

        // ─── Event Handlers ──────────────────────────────────────────────

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validate fields
            if (!ValidationHelper.ValidateLoginForm(username, password, out string error))
            {
                lblError.Text = error;
                return;
            }

            if (rbAdmin.Checked)
                LoginAdmin(username, password);
            else
                LoginCustomer(username, password);
        }

        private void LoginAdmin(string username, string password)
        {
            string query = "SELECT * FROM Admins WHERE Username=@u AND Password=@p";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@u", username),
                new SqlParameter("@p", password)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                // Build admin object from DB row
                Admin admin = new Admin
                {
                    ID = Convert.ToInt32(dt.Rows[0]["AdminID"]),
                    Username = dt.Rows[0]["Username"].ToString(),
                    FullName = dt.Rows[0]["FullName"].ToString(),
                    Email = dt.Rows[0]["Email"].ToString()
                };

                SessionManager.LoginAsAdmin(admin);

                // Open Admin Dashboard
                AdminDashboardForm dashboard = new AdminDashboardForm();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "❌ Invalid admin credentials.";
            }
        }

        private void LoginCustomer(string username, string password)
        {
            string query = "SELECT * FROM Customers WHERE Username=@u AND Password=@p";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@u", username),
                new SqlParameter("@p", password)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                // Build customer object from DB row
                Customer customer = new Customer
                {
                    ID = Convert.ToInt32(dt.Rows[0]["CustomerID"]),
                    Username = dt.Rows[0]["Username"].ToString(),
                    FullName = dt.Rows[0]["FullName"].ToString(),
                    Email = dt.Rows[0]["Email"].ToString(),
                    Phone = dt.Rows[0]["Phone"].ToString(),
                    Address = dt.Rows[0]["Address"].ToString()
                };

                SessionManager.LoginAsCustomer(customer);

                // Open Customer Dashboard
                CustomerDashboardForm customerDash = new CustomerDashboardForm();
                customerDash.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "❌ Invalid username or password.";
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.ShowDialog(this);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}
