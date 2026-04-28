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
    /// Admin form: Add, Update, Delete products.
    /// Includes low-stock highlighting and search filtering.
    /// </summary>
    public class ManageProductsForm : Form
    {
        private DataGridView dgvProducts;
        private TextBox txtSearch, txtName, txtPrice, txtStock, txtDesc, txtDiscount;
        private ComboBox cmbCategory, cmbSupplier;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private Label lblStatus;
        private int selectedProductId = -1;

        public ManageProductsForm()
        {
            InitializeComponent();
            LoadCategories();
            LoadSuppliers();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin — Manage Products";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);

            // ─── Header ──────────────────────────────────────────────────
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(46, 125, 50)
            };
            Label lblTitle = new Label
            {
                Text = "📦 Product Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            // ─── Search bar ──────────────────────────────────────────────
            Panel pnlSearch = new Panel
            {
                Location = new Point(10, 65),
                Size = new Size(660, 35)
            };
            txtSearch = new TextBox
            {
                Location = new Point(0, 5),
                Size = new Size(450, 28),
                Font = new Font("Segoe UI", 10),
                
            };
            btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(460, 4),
                Size = new Size(90, 28),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;
            pnlSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch });

            // ─── Product Grid ─────────────────────────────────────────────
            dgvProducts = new DataGridView
            {
                Location = new Point(10, 108),
                Size = new Size(660, 510),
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
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(46, 125, 50);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;

            // ─── Form Panel (right side) ─────────────────────────────────
            Panel pnlForm = new Panel
            {
                Location = new Point(685, 65),
                Size = new Size(390, 560),
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Label lblFormTitle = new Label
            {
                Text = "Product Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(15, 10),
                AutoSize = true
            };

            // Helper: creates labeled control
            int fy = 40;
            Action<string, Control> addFormField = (label, ctrl) =>
            {
                var lbl = new Label
                {
                    Text = label,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(33, 33, 33),
                    Location = new Point(15, fy),
                    AutoSize = true
                };
                ctrl.Location = new Point(15, fy + 18);
                ctrl.Size = new Size(355, 26);
                pnlForm.Controls.AddRange(new Control[] { lbl, ctrl });
                fy += 55;
            };

            txtName = new TextBox { Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            cmbCategory = new ComboBox { Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSupplier = new ComboBox { Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            txtPrice = new TextBox { Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtStock = new TextBox { Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtDiscount = new TextBox { Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Text = "0" };
            txtDesc = new TextBox { Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            addFormField("Product Name *", txtName);
            addFormField("Category *", cmbCategory);
            addFormField("Supplier", cmbSupplier);
            addFormField("Price ($) *", txtPrice);
            addFormField("Stock *", txtStock);
            addFormField("Discount (%)", txtDiscount);
            addFormField("Description", txtDesc);

            // Status label
            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                Location = new Point(15, fy),
                Size = new Size(355, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlForm.Controls.AddRange(new Control[] { lblFormTitle, lblStatus });

            fy += 25;

            // Action Buttons
            btnAdd = CreateButton("➕ Add", Color.FromArgb(46, 125, 50), new Point(15, fy));
            btnUpdate = CreateButton("✏️ Update", Color.FromArgb(21, 101, 192), new Point(105, fy));
            btnDelete = CreateButton("🗑️ Delete", Color.FromArgb(183, 28, 28), new Point(195, fy));
            btnClear = CreateButton("🔄 Clear", Color.Gray, new Point(285, fy));

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, ev) => ClearForm();

            pnlForm.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, pnlSearch, dgvProducts, pnlForm
            });
        }

        private Button CreateButton(string text, Color color, Point location)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(82, 32),
                Location = location,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadProducts(string filter = "")
        {
            string query = @"
                SELECT p.ProductID, p.ProductName, c.CategoryName, p.Price,
                       p.Stock, s.SupplierName, p.Discount, p.IsActive
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE p.IsActive = 1";

            SqlParameter[] parameters = null;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                query += " AND p.ProductName LIKE @filter";
                parameters = new SqlParameter[] { new SqlParameter("@filter", "%" + filter + "%") };
            }

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            dgvProducts.DataSource = dt;

            // Highlight low-stock rows in orange
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (Convert.ToInt32(row.Cells["Stock"].Value) < 10)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
            }
        }

        private void LoadCategories()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT CategoryID, CategoryName FROM Categories");
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.DataSource = dt;
        }

        private void LoadSuppliers()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT SupplierID, SupplierName FROM Suppliers");
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierID";
            cmbSupplier.DataSource = dt;
        }

        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgvProducts.SelectedRows[0];

            selectedProductId = Convert.ToInt32(row.Cells["ProductID"].Value);
            txtName.Text      = row.Cells["ProductName"].Value.ToString();
            txtPrice.Text     = row.Cells["Price"].Value.ToString();
            txtStock.Text     = row.Cells["Stock"].Value.ToString();
            txtDiscount.Text  = row.Cells["Discount"].Value.ToString();
        }

        private bool ValidateAndBuild(out Product product)
        {
            product = null;
            if (!ValidationHelper.ValidateProductForm(txtName.Text, txtPrice.Text, txtStock.Text,
                out decimal price, out int stock, out string error))
            {
                lblStatus.Text = "❌ " + error;
                return false;
            }

            decimal.TryParse(txtDiscount.Text, out decimal discount);

            product = new Product
            {
                ProductName = txtName.Text.Trim(),
                CategoryID  = (int)cmbCategory.SelectedValue,
                SupplierID  = (int)cmbSupplier.SelectedValue,
                Price       = price,
                Stock       = stock,
                Discount    = discount,
                Description = txtDesc.Text.Trim()
            };
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            if (!ValidateAndBuild(out Product p)) return;

            string query = @"INSERT INTO Products (ProductName, CategoryID, Price, Stock, SupplierID, Description, Discount)
                             VALUES (@n, @c, @pr, @s, @sup, @d, @disc)";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@n",    p.ProductName),
                new SqlParameter("@c",    p.CategoryID),
                new SqlParameter("@pr",   p.Price),
                new SqlParameter("@s",    p.Stock),
                new SqlParameter("@sup",  p.SupplierID),
                new SqlParameter("@d",    p.Description),
                new SqlParameter("@disc", p.Discount)
            };

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "✅ Product added successfully.";
                LoadProducts();
                ClearForm();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            if (selectedProductId == -1) { lblStatus.Text = "❌ Select a product first."; return; }
            if (!ValidateAndBuild(out Product p)) return;

            string query = @"UPDATE Products SET ProductName=@n, CategoryID=@c, Price=@pr,
                             Stock=@s, SupplierID=@sup, Description=@d, Discount=@disc
                             WHERE ProductID=@id";
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@n",    p.ProductName),
                new SqlParameter("@c",    p.CategoryID),
                new SqlParameter("@pr",   p.Price),
                new SqlParameter("@s",    p.Stock),
                new SqlParameter("@sup",  p.SupplierID),
                new SqlParameter("@d",    p.Description),
                new SqlParameter("@disc", p.Discount),
                new SqlParameter("@id",   selectedProductId)
            };

            if (DatabaseHelper.ExecuteNonQuery(query, parameters) > 0)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "✅ Product updated.";
                LoadProducts();
                ClearForm();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) { lblStatus.Text = "❌ Select a product first."; return; }

            if (MessageBox.Show("Delete this product?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Soft delete: set IsActive = 0
                string query = "UPDATE Products SET IsActive=0 WHERE ProductID=@id";
                if (DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter[] { new SqlParameter("@id", selectedProductId) }) > 0)
                {
                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = "✅ Product removed.";
                    LoadProducts();
                    ClearForm();
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }

        private void ClearForm()
        {
            selectedProductId = -1;
            txtName.Text = txtPrice.Text = txtStock.Text = txtDesc.Text = "";
            txtDiscount.Text = "0";
            lblStatus.Text = "";
        }
    }
}
