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
    /// Customer form: Browse and search products using Linear and Binary search.
    /// Allows adding items to cart and placing an order.
    /// </summary>
    public class SearchProductsForm : Form
    {
        private DataGridView dgvProducts;
        private TextBox txtName, txtMinPrice, txtMaxPrice;
        private ComboBox cmbCategory;
        private Button btnSearch, btnBinary, btnViewCart, btnAddToCart;
        private Label lblStatus, lblSearchType;
        private ListBox lstCart;
        private Label lblCartTotal;
        private List<Product> allProducts;
        private List<OrderItem> cartItems;

        public SearchProductsForm()
        {
            allProducts = new List<Product>();
            cartItems = new List<OrderItem>();
            InitializeComponent();
            LoadAllProducts();
            LoadCategories();
        }

        private void InitializeComponent()
        {
            this.Text = "Browse & Search Products";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 250, 245);

            // Header
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(46, 125, 50) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "🔍 Search Products",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 14),
                AutoSize = true
            });

            // Search panel
            Panel pnlSearch = new Panel
            {
                Location = new Point(10, 65),
                Size = new Size(680, 95),
                BackColor = Color.White
            };

            // Name search
            pnlSearch.Controls.Add(new Label { Text = "Product Name:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, 8), AutoSize = true });
            txtName = new TextBox { Location = new Point(10, 24), Size = new Size(180, 26), Font = new Font("Segoe UI", 9) };

            // Category
            pnlSearch.Controls.Add(new Label { Text = "Category:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(200, 8), AutoSize = true });
            cmbCategory = new ComboBox { Location = new Point(200, 24), Size = new Size(150, 26), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };

            // Price range
            pnlSearch.Controls.Add(new Label { Text = "Min Price:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(360, 8), AutoSize = true });
            txtMinPrice = new TextBox { Location = new Point(360, 24), Size = new Size(70, 26), Font = new Font("Segoe UI", 9) };
            pnlSearch.Controls.Add(new Label { Text = "Max:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(440, 8), AutoSize = true });
            txtMaxPrice = new TextBox { Location = new Point(440, 24), Size = new Size(70, 26), Font = new Font("Segoe UI", 9) };

            pnlSearch.Controls.AddRange(new Control[] { txtName, cmbCategory, txtMinPrice, txtMaxPrice });

            // Search buttons
            btnSearch = new Button
            {
                Text = "🔍 Linear Search",
                Location = new Point(10, 58),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnLinearSearch_Click;

            btnBinary = new Button
            {
                Text = "⚡ Binary Search",
                Location = new Point(170, 58),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btnBinary.FlatAppearance.BorderSize = 0;
            btnBinary.Click += BtnBinarySearch_Click;

            Button btnReset = new Button
            {
                Text = "🔄 Show All",
                Location = new Point(330, 58),
                Size = new Size(100, 30),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += (s, e) => DisplayProducts(allProducts);

            lblSearchType = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(440, 63),
                Size = new Size(230, 20)
            };

            pnlSearch.Controls.AddRange(new Control[] { btnSearch, btnBinary, btnReset, lblSearchType });

            // Products grid
            dgvProducts = new DataGridView
            {
                Location = new Point(10, 170),
                Size = new Size(680, 310),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9)
            };
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(46, 125, 50);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvProducts.EnableHeadersVisualStyles = false;

            // Add to cart button
            btnAddToCart = new Button
            {
                Text = "➕ Add to Cart",
                Location = new Point(10, 500),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.Click += BtnAddToCart_Click;

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Green,
                Location = new Point(170, 508),
                AutoSize = true
            };

            // ─── Cart Panel ──────────────────────────────────────────────
            Panel pnlCart = new Panel
            {
                Location = new Point(700, 65),
                Size = new Size(370, 560),
                BackColor = Color.White
            };

            Label lblCartTitle = new Label
            {
                Text = "🛒 My Cart",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(10, 10),
                AutoSize = true
            };

            lstCart = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(345, 380),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblCartTotal = new Label
            {
                Text = "Total: $0.00",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                Location = new Point(10, 428),
                AutoSize = true
            };

            Button btnRemove = new Button
            {
                Text = "🗑️ Remove Item",
                Location = new Point(10, 460),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += BtnRemoveFromCart_Click;

            btnViewCart = new Button
            {
                Text = "✅ Place Order",
                Location = new Point(180, 460),
                Size = new Size(175, 35),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnViewCart.FlatAppearance.BorderSize = 0;
            btnViewCart.Click += BtnPlaceOrder_Click;

            pnlCart.Controls.AddRange(new Control[] { lblCartTitle, lstCart, lblCartTotal, btnRemove, btnViewCart });

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, pnlSearch, dgvProducts,
                btnAddToCart, lblStatus, pnlCart
            });
        }

        private void LoadAllProducts()
        {
            string query = @"
                SELECT p.ProductID, p.ProductName, c.CategoryName, p.Price,
                       p.Stock, p.Discount, p.Description, p.CategoryID
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                WHERE p.IsActive=1 AND p.Stock > 0";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            allProducts.Clear();

            foreach (DataRow row in dt.Rows)
            {
                allProducts.Add(new Product
                {
                    ProductID   = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString(),
                    CategoryName = row["CategoryName"].ToString(),
                    CategoryID  = Convert.ToInt32(row["CategoryID"]),
                    Price       = Convert.ToDecimal(row["Price"]),
                    Stock       = Convert.ToInt32(row["Stock"]),
                    Discount    = Convert.ToDecimal(row["Discount"]),
                    Description = row["Description"].ToString()
                });
            }

            DisplayProducts(allProducts);
        }

        private void LoadCategories()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT CategoryID, CategoryName FROM Categories");
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            var emptyRow = dt.NewRow();
            emptyRow["CategoryID"] = -1;
            emptyRow["CategoryName"] = "-- All Categories --";
            dt.Rows.InsertAt(emptyRow, 0);
            cmbCategory.DataSource = dt;
        }

        private void DisplayProducts(List<Product> products)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Product Name");
            dt.Columns.Add("Category");
            dt.Columns.Add("Price ($)", typeof(decimal));
            dt.Columns.Add("Discount (%)");
            dt.Columns.Add("Final Price ($)", typeof(decimal));
            dt.Columns.Add("Stock", typeof(int));

            foreach (var p in products)
            {
                dt.Rows.Add(p.ProductID, p.ProductName, p.CategoryName,
                    p.Price, p.Discount + "%", p.GetDiscountedPrice(), p.Stock);
            }

            dgvProducts.DataSource = dt;
            lblStatus.Text = $"{products.Count} product(s) found.";
        }

        // ─── Search: Linear ──────────────────────────────────────────────
        private void BtnLinearSearch_Click(object sender, EventArgs e)
        {
            int catId = cmbCategory.SelectedValue != null ? Convert.ToInt32(cmbCategory.SelectedValue) : -1;

            if (!SearchHelper.ValidatePriceRange(txtMinPrice.Text, txtMaxPrice.Text,
                out decimal min, out decimal max, out string err))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "❌ " + err;
                return;
            }

            // Uses LINEAR SEARCH with combined filters
            List<Product> results = SearchHelper.AdvancedSearch(
                allProducts, txtName.Text.Trim(), catId, min, max);

            lblSearchType.Text = $"🔍 Linear Search — O(n), checked {allProducts.Count} items";
            DisplayProducts(results);
        }

        // ─── Search: Binary ──────────────────────────────────────────────
        private void BtnBinarySearch_Click(object sender, EventArgs e)
        {
            string keyword = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Enter an exact product name for Binary Search.",
                    "Binary Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Sort first, then binary search
            List<Product> sorted = SearchHelper.SortByName(allProducts);
            Product result = SearchHelper.BinarySearchByName(sorted, keyword);

            if (result != null)
            {
                lblSearchType.Text = $"⚡ Binary Search — O(log n), sorted {sorted.Count} items";
                DisplayProducts(new List<Product> { result });
            }
            else
            {
                lblSearchType.Text = "⚡ Binary Search — not found (exact match required)";
                DisplayProducts(new List<Product>());
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            { lblStatus.Text = "❌ Select a product first."; return; }

            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ID"].Value);
            string name   = dgvProducts.SelectedRows[0].Cells["Product Name"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvProducts.SelectedRows[0].Cells["Final Price ($)"].Value);
            int stock     = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["Stock"].Value);

            // Quantity prompt
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"How many '{name}' do you want? (Available: {stock})", "Quantity", "1");

            if (!int.TryParse(input, out int qty) || qty <= 0 || qty > stock)
            { lblStatus.Text = "❌ Invalid quantity."; lblStatus.ForeColor = Color.Red; return; }

            // Check if already in cart
            OrderItem existing = cartItems.Find(c => c.ProductID == productId);
            if (existing != null)
                existing.Quantity += qty;
            else
                cartItems.Add(new OrderItem(productId, name, qty, price));

            UpdateCartDisplay();
            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = $"✅ {name} x{qty} added.";
        }

        private void BtnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (lstCart.SelectedIndex < 0) return;
            cartItems.RemoveAt(lstCart.SelectedIndex);
            UpdateCartDisplay();
        }

        private void UpdateCartDisplay()
        {
            lstCart.Items.Clear();
            decimal total = 0;
            foreach (var item in cartItems)
            {
                lstCart.Items.Add(item.ToString());
                total += item.Subtotal;
            }
            lblCartTotal.Text = $"Total: ${total:F2}";
        }

        private void BtnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            { MessageBox.Show("Cart is empty.", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // Open PlaceOrderForm with cart
            PlaceOrderForm orderForm = new PlaceOrderForm(cartItems);
            if (orderForm.ShowDialog(this) == DialogResult.OK)
            {
                cartItems.Clear();
                UpdateCartDisplay();
                lblStatus.Text = "✅ Order placed!";
            }
        }
    }
}
