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
    /// Admin Dashboard: shows overview stats and navigation to all admin modules.
    /// Displays total sales, active orders, product count, and low-stock alerts.
    /// </summary>
    public class AdminDashboardForm : Form
    {
        private Panel pnlSidebar, pnlMain, pnlHeader;
        private Label lblWelcome, lblDateTime;
        private Panel[] statCards;
        private System.Windows.Forms.Timer clockTimer;

        public AdminDashboardForm()
        {
            InitializeComponent();
            LoadDashboardStats();
            StartClock();
        }

        private void InitializeComponent()
        {
            this.Text = "GreenLife — Admin Dashboard";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 240);
            this.MinimumSize = new Size(900, 600);

            // ─── Sidebar ─────────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(27, 94, 32)
            };

            // Logo area in sidebar
            var pnlLogo = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 70, 25)
            };
            var lblLogo = new Label
            {
                Text = "🌿 GreenLife",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(pnlLogo);

            // Admin info label
            var lblAdminInfo = new Label
            {
                Text = $"👔 {SessionManager.GetCurrentUserName()}\nAdministrator",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 230, 200),
                Location = new Point(10, 90),
                Size = new Size(200, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblAdminInfo);

            // Sidebar menu buttons
            string[] menuItems = {
                "📊 Dashboard",
                "📦 Manage Products",
                "👥 Manage Customers",
                "🛒 Manage Orders",
                "📈 Reports",
                "🚪 Logout"
            };

            int btnY = 145;
            foreach (string item in menuItems)
            {
                Button btn = new Button
                {
                    Text = item,
                    Size = new Size(220, 48),
                    Location = new Point(0, btnY),
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(15, 0, 0, 0),
                    Cursor = Cursors.Hand,
                    Tag = item
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 125, 50);
                btn.Click += SidebarBtn_Click;
                pnlSidebar.Controls.Add(btn);
                btnY += 50;
            }

            // ─── Main Content Area ───────────────────────────────────────
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 245, 240),
                Padding = new Padding(20)
            };

            // Header bar
            pnlHeader = new Panel
            {
                Height = 70,
                Dock = DockStyle.Top,
                BackColor = Color.White,
                Padding = new Padding(20, 0, 20, 0)
            };

            lblWelcome = new Label
            {
                Text = $"Welcome back, {SessionManager.GetCurrentUserName()}!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                Location = new Point(20, 22),
                AutoSize = true
            };

            lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy — HH:mm"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                AutoSize = true
            };
            lblDateTime.Location = new Point(pnlHeader.Width - 300, 28);

            pnlHeader.Controls.AddRange(new Control[] { lblWelcome, lblDateTime });

            // Section title
            var lblSection = new Label
            {
                Text = "📊 Dashboard Overview",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(20, 85),
                AutoSize = true
            };

            // ─── Stat Cards ──────────────────────────────────────────────
            string[] cardTitles = { "Total Sales", "Active Orders", "Total Products", "Low Stock" };
            Color[] cardColors = {
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(21, 101, 192),
                Color.FromArgb(123, 31, 162),
                Color.FromArgb(183, 28, 28)
            };
            string[] cardIcons = { "💰", "📦", "🏷️", "⚠️" };

            statCards = new Panel[4];
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Panel card = new Panel
                {
                    Size = new Size(210, 120),
                    Location = new Point(10 + i * 218, 115),
                    BackColor = cardColors[i],
                    Tag = i
                };

                Label icon = new Label
                {
                    Text = cardIcons[i],
                    Font = new Font("Segoe UI", 22),
                    ForeColor = Color.White,
                    Location = new Point(8, 8),
                    AutoSize = true
                };

                Label title = new Label
                {
                    Text = cardTitles[i],
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(220, 255, 220),
                    Location = new Point(8, 48),
                    Size = new Size(224, 20),
                    AutoSize = false,
                    Name = "lbl_title_" + i
                };

                Label value = new Label
                {
                    Text = "...",
                    Font = new Font("Segoe UI", 22, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(130, 8),
                    AutoSize = true,
                    Name = "lbl_value_" + i
                };

                card.Controls.AddRange(new Control[] { icon, title, value });
                statCards[i] = card;
                pnlMain.Controls.Add(card);
            }

            // Recent Orders Table
            var lblRecent = new Label
            {
                Text = "📋 Recent Orders",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(20, 245),
                AutoSize = true
            };

            DataGridView dgvOrders = new DataGridView
            {
                Location = new Point(20, 275),
                Size = new Size(840, 300),
                Name = "dgvRecentOrders",
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                GridColor = Color.FromArgb(220, 230, 220)
            };
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(46, 125, 50);
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvOrders.EnableHeadersVisualStyles = false;
            dgvOrders.Name = "dgvRecentOrders";

            pnlMain.Controls.AddRange(new Control[] { pnlHeader, lblSection, lblRecent, dgvOrders });

            this.Controls.AddRange(new Control[] { pnlMain, pnlSidebar });
        }

        private void LoadDashboardStats()
        {
            try
            {
                // Total Sales
                object totalSales = DatabaseHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders WHERE Status='Delivered'");
                UpdateStatCard(0, "$" + Convert.ToDecimal(totalSales).ToString("N2"));

                // Active Orders (Pending + Shipped)
                object activeOrders = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Orders WHERE Status IN ('Pending','Shipped')");
                UpdateStatCard(1, activeOrders.ToString());

                // Total Products
                object totalProducts = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Products WHERE IsActive=1");
                UpdateStatCard(2, totalProducts.ToString());

                // Low Stock (under 10)
                object lowStock = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Products WHERE Stock < 10 AND IsActive=1");
                UpdateStatCard(3, lowStock.ToString());

                // Recent Orders table
                DataTable dtOrders = DatabaseHelper.ExecuteQuery(@"
                    SELECT TOP 10 o.OrderID, c.FullName AS Customer,
                           o.OrderDate, o.TotalAmount, o.Status
                    FROM Orders o
                    JOIN Customers c ON o.CustomerID = c.CustomerID
                    ORDER BY o.OrderDate DESC");

                var dgv = (DataGridView)pnlMain.Controls["dgvRecentOrders"];
                if (dgv != null) dgv.DataSource = dtOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        private void UpdateStatCard(int index, string value)
        {
            foreach (Control c in statCards[index].Controls)
            {
                if (c.Name == "lbl_value_" + index)
                    c.Text = value;
            }
        }

        private void StartClock()
        {
            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy — HH:mm:ss");
            };
            clockTimer.Start();
        }

        private void SidebarBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string tag = btn.Tag.ToString();

            switch (tag)
            {
                case "📊 Dashboard":
                    LoadDashboardStats();
                    break;
                case "📦 Manage Products":
                    new ManageProductsForm().ShowDialog(this);
                    break;
                case "👥 Manage Customers":
                    new ManageCustomersForm().ShowDialog(this);
                    break;
                case "🛒 Manage Orders":
                    new ManageOrdersForm().ShowDialog(this);
                    break;
                case "📈 Reports":
                    new ReportsForm().ShowDialog(this);
                    break;
                case "🚪 Logout":
                    SessionManager.Logout();
                    new LoginForm().Show();
                    this.Close();
                    break;
            }
        }
    }
}
