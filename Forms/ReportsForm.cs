using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using GreenLifeStore.Database;

namespace GreenLifeStore.Forms
{
    /// <summary>
    /// Admin form: Generate sales, stock, and customer order history reports.
    /// Supports export to CSV format.
    /// </summary>
    public class ReportsForm : Form
    {
        private TabControl tabReports;
        private DataGridView dgvSales, dgvStock, dgvCustomerHistory;
        private Button btnExportSales, btnExportStock, btnExportHistory;
        private DateTimePicker dtpFrom, dtpTo;
        private Label lblSalesSummary;

        public ReportsForm()
        {
            InitializeComponent();
            LoadStockReport();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin — Reports";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(230, 81, 0) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "📈 Store Reports",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            });

            tabReports = new TabControl
            {
                Location = new Point(10, 65),
                Size = new Size(920, 545),
                Font = new Font("Segoe UI", 10)
            };

            // ─── Tab 1: Sales Report ─────────────────────────────────────
            TabPage tabSales = new TabPage("💰 Sales Report");
            tabSales.BackColor = Color.White;

            Panel pnlDateRange = new Panel { Location = new Point(5, 5), Size = new Size(900, 40) };
            pnlDateRange.Controls.Add(new Label { Text = "From:", Location = new Point(0, 8), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpFrom = new DateTimePicker { Location = new Point(45, 5), Size = new Size(150, 26), Format = DateTimePickerFormat.Short };
            dtpFrom.Value = DateTime.Now.AddMonths(-1);
            pnlDateRange.Controls.Add(new Label { Text = "To:", Location = new Point(205, 8), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpTo = new DateTimePicker { Location = new Point(225, 5), Size = new Size(150, 26), Format = DateTimePickerFormat.Short };

            Button btnLoadSales = new Button
            {
                Text = "📊 Load Report",
                Location = new Point(385, 5),
                Size = new Size(130, 30),
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLoadSales.FlatAppearance.BorderSize = 0;
            btnLoadSales.Click += (s, e) => LoadSalesReport();
            pnlDateRange.Controls.AddRange(new Control[] { dtpFrom, dtpTo, btnLoadSales });

            lblSalesSummary = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                Location = new Point(5, 50),
                AutoSize = true
            };

            dgvSales = CreateGrid(new Point(5, 72), new Size(900, 390));

            btnExportSales = CreateExportBtn(new Point(5, 470));
            btnExportSales.Click += (s, e) => ExportToCSV(dgvSales, "SalesReport");

            tabSales.Controls.AddRange(new Control[]
            {
                pnlDateRange, lblSalesSummary, dgvSales, btnExportSales
            });

            // ─── Tab 2: Stock Report ─────────────────────────────────────
            TabPage tabStock = new TabPage("📦 Stock Report");
            tabStock.BackColor = Color.White;

            dgvStock = CreateGrid(new Point(5, 5), new Size(900, 460));

            btnExportStock = CreateExportBtn(new Point(5, 472));
            btnExportStock.Click += (s, e) => ExportToCSV(dgvStock, "StockReport");
            btnExportStock.Text = "📥 Export Stock CSV";

            tabStock.Controls.AddRange(new Control[] { dgvStock, btnExportStock });

            // ─── Tab 3: Customer Order History ───────────────────────────
            TabPage tabHistory = new TabPage("👥 Customer Order History");
            tabHistory.BackColor = Color.White;

            dgvCustomerHistory = CreateGrid(new Point(5, 5), new Size(900, 460));
            Button btnLoadHistory = new Button
            {
                Text = "🔄 Load History",
                Location = new Point(5, 472),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLoadHistory.FlatAppearance.BorderSize = 0;
            btnLoadHistory.Click += (s, e) => LoadCustomerHistory();

            btnExportHistory = CreateExportBtn(new Point(165, 472));
            btnExportHistory.Click += (s, e) => ExportToCSV(dgvCustomerHistory, "CustomerHistory");
            btnExportHistory.Text = "📥 Export History CSV";

            tabHistory.Controls.AddRange(new Control[] { dgvCustomerHistory, btnLoadHistory, btnExportHistory });

            tabReports.TabPages.AddRange(new TabPage[] { tabSales, tabStock, tabHistory });
            this.Controls.AddRange(new Control[] { pnlHeader, tabReports });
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
                Font = new Font("Segoe UI", 9)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 81, 0);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private Button CreateExportBtn(Point location)
        {
            Button btn = new Button
            {
                Text = "📥 Export Sales CSV",
                Location = location,
                Size = new Size(155, 30),
                BackColor = Color.FromArgb(27, 94, 32),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadSalesReport()
        {
            string query = @"
                SELECT o.OrderID, c.FullName AS Customer,
                       FORMAT(o.OrderDate,'dd/MM/yyyy') AS [Date],
                       o.TotalAmount AS [Total ($)], o.Status
                FROM Orders o
                JOIN Customers c ON o.CustomerID = c.CustomerID
                WHERE o.OrderDate BETWEEN @from AND @to
                ORDER BY o.OrderDate DESC";

            var parameters = new SqlParameter[]
      {
    new SqlParameter("@from", dtpFrom.Value.Date),
    new SqlParameter("@to",   dtpTo.Value.Date.AddDays(1))
      };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            var parameters2 = new SqlParameter[]
            {
    new SqlParameter("@from", dtpFrom.Value.Date),
    new SqlParameter("@to",   dtpTo.Value.Date.AddDays(1))
            };

            object totalSales = DatabaseHelper.ExecuteScalar(@"
    SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders
    WHERE Status='Delivered' AND OrderDate BETWEEN @from AND @to",
                parameters2);

            lblSalesSummary.Text =
                $"Total Delivered Sales: ${Convert.ToDecimal(totalSales):N2}  |  {dt.Rows.Count} order(s)";
        }

        private void LoadStockReport()
        {
            string query = @"
                SELECT p.ProductID, p.ProductName, c.CategoryName,
                       p.Stock, p.Price,
                       CASE WHEN p.Stock < 10 THEN 'LOW STOCK ⚠️' ELSE 'OK' END AS [Stock Status]
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                WHERE p.IsActive = 1
                ORDER BY p.Stock ASC";

            dgvStock.DataSource = DatabaseHelper.ExecuteQuery(query);

            // Highlight low-stock rows
            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                string status = row.Cells["Stock Status"].Value?.ToString();
                if (status != null && status.Contains("LOW"))
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 205, 210);
            }
        }

        private void LoadCustomerHistory()
        {
            string query = @"
                SELECT c.CustomerID, c.FullName, c.Email,
                       COUNT(o.OrderID) AS [Total Orders],
                       ISNULL(SUM(o.TotalAmount), 0) AS [Total Spent ($)]
                FROM Customers c
                LEFT JOIN Orders o ON c.CustomerID = o.CustomerID
                GROUP BY c.CustomerID, c.FullName, c.Email
                ORDER BY [Total Spent ($)] DESC";

            dgvCustomerHistory.DataSource = DatabaseHelper.ExecuteQuery(query);
        }

        private void ExportToCSV(DataGridView dgv, string reportName)
        {
            if (dgv.Rows.Count == 0)
            { MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            SaveFileDialog sfd = new SaveFileDialog
            {
                FileName = $"{reportName}_{DateTime.Now:yyyyMMdd}.csv",
                Filter = "CSV Files (*.csv)|*.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                // Headers
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    sb.Append(dgv.Columns[i].HeaderText);
                    if (i < dgv.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();

                // Rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        string val = row.Cells[i].Value?.ToString()?.Replace(",", ";") ?? "";
                        sb.Append(val);
                        if (i < dgv.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show($"✅ Exported to:\n{sfd.FileName}",
                    "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
