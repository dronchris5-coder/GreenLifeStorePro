using System;
using System.Collections.Generic;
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
    /// Customer form: Confirm and place an order from cart items.
    /// Inserts Order + OrderItems into the database and reduces stock.
    /// </summary>
    public class PlaceOrderForm : Form
    {
        private List<OrderItem> cartItems;
        private ListView lvOrderSummary;
        private Label lblTotal, lblStatus;
        private TextBox txtNotes;
        private Button btnConfirm, btnCancel;

        public PlaceOrderForm() : this(new List<OrderItem>()) { }

        public PlaceOrderForm(List<OrderItem> items)
        {
            cartItems = items;
            InitializeComponent();
            LoadOrderSummary();
        }

        private void InitializeComponent()
        {
            this.Text = "Place Order — Confirm";
            this.Size = new Size(600, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);
            this.DialogResult = DialogResult.Cancel;

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(21, 101, 192) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "🛒 Confirm Your Order",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            });

            Label lblSummaryTitle = new Label
            {
                Text = "Order Summary:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 70),
                AutoSize = true
            };

            lvOrderSummary = new ListView
            {
                Location = new Point(20, 95),
                Size = new Size(545, 220),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9)
            };
            lvOrderSummary.Columns.Add("Product", 200);
            lvOrderSummary.Columns.Add("Qty", 70);
            lvOrderSummary.Columns.Add("Unit Price", 100);
            lvOrderSummary.Columns.Add("Subtotal", 100);

            lblTotal = new Label
            {
                Text = "Total: $0.00",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                Location = new Point(20, 325),
                AutoSize = true
            };

            Label lblNotes = new Label
            {
                Text = "Order Notes (optional):",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(20, 360),
                AutoSize = true
            };

            txtNotes = new TextBox
            {
                Location = new Point(20, 378),
                Size = new Size(545, 28),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                
            };

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                Location = new Point(20, 415),
                AutoSize = true
            };

            btnConfirm = new Button
            {
                Text = "✅ CONFIRM ORDER",
                Location = new Point(20, 438),
                Size = new Size(270, 42),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            btnCancel = new Button
            {
                Text = "❌ CANCEL",
                Location = new Point(300, 438),
                Size = new Size(265, 42),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblSummaryTitle, lvOrderSummary,
                lblTotal, lblNotes, txtNotes, lblStatus, btnConfirm, btnCancel
            });
        }

        private void LoadOrderSummary()
        {
            lvOrderSummary.Items.Clear();
            decimal total = 0;
            foreach (var item in cartItems)
            {
                ListViewItem lvi = new ListViewItem(item.ProductName);
                lvi.SubItems.Add(item.Quantity.ToString());
                lvi.SubItems.Add("$" + item.UnitPrice.ToString("F2"));
                lvi.SubItems.Add("$" + item.Subtotal.ToString("F2"));
                lvOrderSummary.Items.Add(lvi);
                total += item.Subtotal;
            }
            lblTotal.Text = $"Total: ${total:F2}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0) return;

            decimal total = 0;
            foreach (var item in cartItems) total += item.Subtotal;

            // Insert Order header
            string orderQuery = @"
                INSERT INTO Orders (CustomerID, TotalAmount, Status, Notes)
                VALUES (@cid, @total, 'Pending', @notes);
                SELECT SCOPE_IDENTITY();";

            var orderParams = new SqlParameter[]
            {
                new SqlParameter("@cid",   SessionManager.CurrentCustomer.ID),
                new SqlParameter("@total", total),
                new SqlParameter("@notes", txtNotes.Text.Trim())
            };

            object orderIdObj = DatabaseHelper.ExecuteScalar(orderQuery, orderParams);
            if (orderIdObj == null) { lblStatus.Text = "❌ Failed to place order."; return; }

            int orderId = Convert.ToInt32(orderIdObj);

            // Insert each OrderItem and reduce stock
            foreach (var item in cartItems)
            {
                string itemQuery = @"
                    INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice)
                    VALUES (@oid, @pid, @qty, @price)";
                DatabaseHelper.ExecuteNonQuery(itemQuery, new SqlParameter[]
                {
                    new SqlParameter("@oid",   orderId),
                    new SqlParameter("@pid",   item.ProductID),
                    new SqlParameter("@qty",   item.Quantity),
                    new SqlParameter("@price", item.UnitPrice)
                });

                // Reduce stock
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Products SET Stock = Stock - @qty WHERE ProductID = @pid",
                    new SqlParameter[]
                    {
                        new SqlParameter("@qty", item.Quantity),
                        new SqlParameter("@pid", item.ProductID)
                    });
            }

            MessageBox.Show($"✅ Order #{orderId} placed successfully!\nStatus: Pending",
                "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Customer form: View and track their own order history with status.
    /// </summary>
    public class TrackOrdersForm : Form
    {
        private DataGridView dgvOrders, dgvItems;

        public TrackOrdersForm()
        {
            InitializeComponent();
            LoadMyOrders();
        }

        private void InitializeComponent()
        {
            this.Text = "Track My Orders";
            this.Size = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(123, 31, 162) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "📦 My Orders",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            });

            dgvOrders = CreateGrid(new Point(10, 65), new Size(860, 240), Color.FromArgb(123, 31, 162));
            dgvOrders.SelectionChanged += (s, e) => LoadOrderItems();

            Label lblItems = new Label
            {
                Text = "Order Items:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(10, 315),
                AutoSize = true
            };

            dgvItems = CreateGrid(new Point(10, 340), new Size(860, 220), Color.FromArgb(123, 31, 162));

            this.Controls.AddRange(new Control[] { pnlHeader, dgvOrders, lblItems, dgvItems });
        }

        private DataGridView CreateGrid(Point location, Size size, Color headerColor)
        {
            DataGridView dgv = new DataGridView
            {
                Location = location,
                Size = size,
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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private void LoadMyOrders()
        {
            string query = @"
                SELECT OrderID, FORMAT(OrderDate,'dd/MM/yyyy HH:mm') AS [Date],
                       TotalAmount AS [Total ($)], Status, Notes
                FROM Orders
                WHERE CustomerID = @cid
                ORDER BY OrderDate DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@cid", SessionManager.CurrentCustomer.ID) });
            dgvOrders.DataSource = dt;

            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                switch (row.Cells["Status"].Value?.ToString())
                {
                    case "Pending":   row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205); break;
                    case "Shipped":   row.DefaultCellStyle.BackColor = Color.FromArgb(207, 226, 255); break;
                    case "Delivered": row.DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 201); break;
                }
            }
        }

        private void LoadOrderItems()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

            string query = @"
                SELECT p.ProductName, oi.Quantity,
                       oi.UnitPrice AS [Unit Price ($)],
                       (oi.Quantity * oi.UnitPrice) AS [Subtotal ($)]
                FROM OrderItems oi
                JOIN Products p ON oi.ProductID = p.ProductID
                WHERE oi.OrderID = @id";

            dgvItems.DataSource = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@id", orderId) });
        }
    }

    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Customer form: View and update personal profile details.
    /// </summary>
    public class CustomerProfileForm : Form
    {
        private TextBox txtFullName, txtEmail, txtPhone, txtAddress, txtNewPassword;
        private Button btnUpdate;
        private Label lblStatus;

        public CustomerProfileForm()
        {
            InitializeComponent();
            LoadProfile();
        }

        private void InitializeComponent()
        {
            this.Text = "My Profile";
            this.Size = new Size(480, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(183, 28, 28) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "👤 My Profile",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            });

            int y = 70;
            Action<string, TextBox> addField = (label, txt) =>
            {
                this.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(30, y), AutoSize = true });
                txt.Location = new Point(30, y + 18);
                txt.Size = new Size(400, 26);
                txt.Font = new Font("Segoe UI", 10);
                txt.BorderStyle = BorderStyle.FixedSingle;
                this.Controls.Add(txt);
                y += 55;
            };

            txtFullName    = new TextBox();
            txtEmail       = new TextBox();
            txtPhone       = new TextBox();
            txtAddress     = new TextBox();
            txtNewPassword = new TextBox { PasswordChar = '●' };

            addField("Full Name", txtFullName);
            addField("Email", txtEmail);
            addField("Phone", txtPhone);
            addField("Address", txtAddress);
            addField("New Password (leave blank to keep)", txtNewPassword);

            lblStatus = new Label { Text = "", Font = new Font("Segoe UI", 9), ForeColor = Color.Green, Location = new Point(30, y), AutoSize = true };
            y += 25;

            btnUpdate = new Button
            {
                Text = "✏️ UPDATE PROFILE",
                Location = new Point(30, y),
                Size = new Size(400, 40),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            this.Controls.AddRange(new Control[] { pnlHeader, lblStatus, btnUpdate });
        }

        private void LoadProfile()
        {
            var c = SessionManager.CurrentCustomer;
            if (c == null) return;
            txtFullName.Text = c.FullName;
            txtEmail.Text    = c.Email;
            txtPhone.Text    = c.Phone;
            txtAddress.Text  = c.Address;
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE Customers SET FullName=@fn, Email=@em, Phone=@ph, Address=@ad";
            var paramList = new List<SqlParameter>
            {
                new SqlParameter("@fn", txtFullName.Text.Trim()),
                new SqlParameter("@em", txtEmail.Text.Trim()),
                new SqlParameter("@ph", txtPhone.Text.Trim()),
                new SqlParameter("@ad", txtAddress.Text.Trim())
            };

            if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                if (txtNewPassword.Text.Length < 6)
                { lblStatus.ForeColor = Color.Red; lblStatus.Text = "❌ Password must be 6+ chars."; return; }
                query += ", Password=@pw";
                paramList.Add(new SqlParameter("@pw", txtNewPassword.Text));
            }

            query += " WHERE CustomerID=@id";
            paramList.Add(new SqlParameter("@id", SessionManager.CurrentCustomer.ID));

            if (DatabaseHelper.ExecuteNonQuery(query, paramList.ToArray()) > 0)
            {
                SessionManager.CurrentCustomer.FullName = txtFullName.Text.Trim();
                SessionManager.CurrentCustomer.Email    = txtEmail.Text.Trim();
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "✅ Profile updated!";
            }
        }
    }
}
