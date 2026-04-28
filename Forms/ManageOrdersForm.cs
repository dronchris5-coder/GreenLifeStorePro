using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GreenLifeStore.Database;

namespace GreenLifeStore.Forms
{
    /// <summary>
    /// Admin form: View all orders and update their status.
    /// Color-coded status display and order item detail viewer.
    /// </summary>
    public class ManageOrdersForm : Form
    {
        private DataGridView dgvOrders, dgvOrderItems;
        private ComboBox cmbStatus;
        private Button btnUpdateStatus, btnRefresh;
        private Label lblOrderDetail, lblStatus;
        private TextBox txtSearchCustomer;
        private int selectedOrderId = -1;

        public ManageOrdersForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin — Manage Orders";
            this.Size = new Size(1050, 660);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);

            // Header
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(21, 101, 192)
            };
            Label lblTitle = new Label
            {
                Text = "🛒 Order Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            // Search
            txtSearchCustomer = new TextBox
            {
                Location = new Point(10, 65),
                Size = new Size(300, 28),
                Font = new Font("Segoe UI", 10),
                
            };
            Button btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(320, 65),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadOrders(txtSearchCustomer.Text.Trim());

            // Orders grid
            dgvOrders = CreateGrid(new Point(10, 100), new Size(660, 250));
            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

            // Status legend
            Panel pnlLegend = new Panel { Location = new Point(10, 360), Size = new Size(660, 30) };
            AddLegend(pnlLegend, "● Pending", Color.FromArgb(255, 165, 0), 0);
            AddLegend(pnlLegend, "● Shipped", Color.FromArgb(30, 144, 255), 130);
            AddLegend(pnlLegend, "● Delivered", Color.FromArgb(34, 139, 34), 260);

            // Order Items panel
            lblOrderDetail = new Label
            {
                Text = "Order Items:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(10, 400),
                AutoSize = true
            };
            dgvOrderItems = CreateGrid(new Point(10, 425), new Size(660, 170));

            // Right panel — status update
            Panel pnlRight = new Panel
            {
                Location = new Point(685, 65),
                Size = new Size(340, 530),
                BackColor = Color.White
            };

            Label lblUpdateTitle = new Label
            {
                Text = "Update Order Status",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label lblSelOrder = new Label
            {
                Text = "Selected Order:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(15, 55),
                AutoSize = true
            };

            Label lblOrderId = new Label
            {
                Text = "None",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(15, 73),
                Size = new Size(300, 25),
                Name = "lblOrderId"
            };

            Label lblNewStatus = new Label
            {
                Text = "New Status:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(15, 110),
                AutoSize = true
            };

            cmbStatus = new ComboBox
            {
                Location = new Point(15, 128),
                Size = new Size(300, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new[] { "Pending", "Shipped", "Delivered" });
            cmbStatus.SelectedIndex = 0;

            btnUpdateStatus = new Button
            {
                Text = "✅ Update Status",
                Location = new Point(15, 170),
                Size = new Size(300, 40),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUpdateStatus.FlatAppearance.BorderSize = 0;
            btnUpdateStatus.Click += BtnUpdateStatus_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Refresh Orders",
                Location = new Point(15, 222),
                Size = new Size(300, 36),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadOrders();

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Green,
                Location = new Point(15, 270),
                Size = new Size(300, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlRight.Controls.AddRange(new Control[]
            {
                lblUpdateTitle, lblSelOrder, lblOrderId,
                lblNewStatus, cmbStatus, btnUpdateStatus,
                btnRefresh, lblStatus
            });

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, txtSearchCustomer, btnSearch,
                dgvOrders, pnlLegend, lblOrderDetail,
                dgvOrderItems, pnlRight
            });
        }

        private DataGridView CreateGrid(Point location, Size size)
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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(21, 101, 192);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private void AddLegend(Panel panel, string text, Color color, int x)
        {
            panel.Controls.Add(new Label
            {
                Text = text,
                ForeColor = color,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(x, 5),
                AutoSize = true
            });
        }

        private void LoadOrders(string customerFilter = "")
        {
            string query = @"
                SELECT o.OrderID, c.FullName AS Customer,
                       FORMAT(o.OrderDate, 'dd/MM/yyyy') AS [Date],
                       o.TotalAmount AS [Total ($)], o.Status
                FROM Orders o
                JOIN Customers c ON o.CustomerID = c.CustomerID";

            SqlParameter[] parameters = null;
            if (!string.IsNullOrWhiteSpace(customerFilter))
            {
                query += " WHERE c.FullName LIKE @f";
                parameters = new SqlParameter[] { new SqlParameter("@f", "%" + customerFilter + "%") };
            }

            query += " ORDER BY o.OrderDate DESC";
            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            dgvOrders.DataSource = dt;

            // Color-code rows by status
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();
                switch (status)
                {
                    case "Pending":   row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205); break;
                    case "Shipped":   row.DefaultCellStyle.BackColor = Color.FromArgb(207, 226, 255); break;
                    case "Delivered": row.DefaultCellStyle.BackColor = Color.FromArgb(200, 230, 201); break;
                }
            }
        }

        private void DgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            selectedOrderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

            // Update label
            var lbl = (Label)this.Controls.Find("lblOrderId", true)[0];
            if (lbl != null) lbl.Text = "Order #" + selectedOrderId;

            // Load items for this order
            string query = @"
                SELECT p.ProductName, oi.Quantity,
                       oi.UnitPrice AS [Unit Price ($)],
                       (oi.Quantity * oi.UnitPrice) AS [Subtotal ($)]
                FROM OrderItems oi
                JOIN Products p ON oi.ProductID = p.ProductID
                WHERE oi.OrderID = @id";

            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@id", selectedOrderId) });
            dgvOrderItems.DataSource = dt;
        }

        private void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            { lblStatus.Text = "❌ Select an order first."; lblStatus.ForeColor = Color.Red; return; }

            string newStatus = cmbStatus.SelectedItem.ToString();
            string query = "UPDATE Orders SET Status=@s WHERE OrderID=@id";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@s",  newStatus),
                new SqlParameter("@id", selectedOrderId)
            };

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = $"✅ Order #{selectedOrderId} → {newStatus}";
                LoadOrders();
            }
        }
    }
}
