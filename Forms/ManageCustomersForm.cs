using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GreenLifeStore.Database;
using GreenLifeStore.Helpers;

namespace GreenLifeStore.Forms
{
    /// <summary>
    /// Admin form: View and update customer information.
    /// Shows customer list with order history lookup.
    /// </summary>
    public class ManageCustomersForm : Form
    {
        private DataGridView dgvCustomers, dgvCustomerOrders;
        private TextBox txtFullName, txtEmail, txtPhone, txtAddress, txtSearch;
        private Button btnUpdate, btnSearch;
        private Label lblStatus;
        private int selectedCustomerId = -1;

        public ManageCustomersForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin — Manage Customers";
            this.Size = new Size(1050, 660);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);

            // Header
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(74, 20, 140) };
            Label lblTitle = new Label
            {
                Text = "👥 Customer Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            // Search
            txtSearch = new TextBox
            {
                Location = new Point(10, 65),
                Size = new Size(350, 28),
                Font = new Font("Segoe UI", 10),
                
            };
            btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(370, 65),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(74, 20, 140),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadCustomers(txtSearch.Text.Trim());

            // Customers grid
            dgvCustomers = new DataGridView
            {
                Location = new Point(10, 100),
                Size = new Size(650, 280),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                MultiSelect = false
            };
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(74, 20, 140);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;

            // Order history
            Label lblOH = new Label
            {
                Text = "Order History:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 390),
                AutoSize = true
            };
            dgvCustomerOrders = new DataGridView
            {
                Location = new Point(10, 415),
                Size = new Size(650, 185),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9)
            };
            dgvCustomerOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(74, 20, 140);
            dgvCustomerOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomerOrders.EnableHeadersVisualStyles = false;

            // Right panel: edit customer
            Panel pnlEdit = new Panel
            {
                Location = new Point(675, 65),
                Size = new Size(350, 530),
                BackColor = Color.White
            };

            Label lblEditTitle = new Label
            {
                Text = "Edit Customer Info",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 20, 140),
                Location = new Point(15, 15),
                AutoSize = true
            };

            int ey = 50;
            Action<string, TextBox> addEditField = (label, txt) =>
            {
                var lbl = new Label
                {
                    Text = label,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Location = new Point(15, ey),
                    AutoSize = true
                };
                txt.Location = new Point(15, ey + 18);
                txt.Size = new Size(315, 26);
                txt.Font = new Font("Segoe UI", 10);
                txt.BorderStyle = BorderStyle.FixedSingle;
                pnlEdit.Controls.AddRange(new Control[] { lbl, txt });
                ey += 55;
            };

            txtFullName = new TextBox();
            txtEmail    = new TextBox();
            txtPhone    = new TextBox();
            txtAddress  = new TextBox();

            addEditField("Full Name", txtFullName);
            addEditField("Email", txtEmail);
            addEditField("Phone", txtPhone);
            addEditField("Address", txtAddress);

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Green,
                Location = new Point(15, ey),
                Size = new Size(315, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ey += 25;

            btnUpdate = new Button
            {
                Text = "✏️ Update Customer",
                Location = new Point(15, ey),
                Size = new Size(315, 40),
                BackColor = Color.FromArgb(74, 20, 140),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            pnlEdit.Controls.AddRange(new Control[] { lblEditTitle, lblStatus, btnUpdate });

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, txtSearch, btnSearch,
                dgvCustomers, lblOH, dgvCustomerOrders, pnlEdit
            });
        }

        private void LoadCustomers(string filter = "")
        {
            string query = @"SELECT CustomerID, FullName, Username, Email, Phone,
                                    RegisteredDate FROM Customers";
            SqlParameter[] parameters = null;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                query += " WHERE FullName LIKE @f OR Username LIKE @f";
                parameters = new SqlParameter[] { new SqlParameter("@f", "%" + filter + "%") };
            }
            dgvCustomers.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);
        }

        private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgvCustomers.SelectedRows[0];
            selectedCustomerId = Convert.ToInt32(row.Cells["CustomerID"].Value);

            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtEmail.Text    = row.Cells["Email"].Value?.ToString() ?? "";
            txtPhone.Text    = row.Cells["Phone"].Value?.ToString() ?? "";

            // Load order history
            string query = @"SELECT OrderID, FORMAT(OrderDate,'dd/MM/yyyy') AS [Date],
                                    TotalAmount AS [Total ($)], Status
                             FROM Orders WHERE CustomerID=@id ORDER BY OrderDate DESC";
            dgvCustomerOrders.DataSource = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@id", selectedCustomerId) });
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            { lblStatus.Text = "❌ Select a customer first."; lblStatus.ForeColor = Color.Red; return; }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            { lblStatus.Text = "❌ Invalid email."; lblStatus.ForeColor = Color.Red; return; }

            string query = "UPDATE Customers SET FullName=@fn, Email=@em, Phone=@ph WHERE CustomerID=@id";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@fn", txtFullName.Text.Trim()),
                new SqlParameter("@em", txtEmail.Text.Trim()),
                new SqlParameter("@ph", txtPhone.Text.Trim()),
                new SqlParameter("@id", selectedCustomerId)
            };

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "✅ Customer updated.";
                LoadCustomers();
            }
        }
    }
}
