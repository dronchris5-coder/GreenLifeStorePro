using System;
using System.Drawing;
using System.Windows.Forms;
using GreenLifeStore.Helpers;

namespace GreenLifeStore.Forms
{
    /// <summary>
    /// Main customer interface with sidebar navigation.
    /// Allows customers to browse products, place and track orders, and manage profile.
    /// </summary>
    public class CustomerDashboardForm : Form
    {
        private Panel pnlSidebar;

        public CustomerDashboardForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "GreenLife — Customer Portal";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 240);

            // ─── Sidebar ─────────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(27, 94, 32)
            };

            Panel pnlLogo = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 70, 25)
            };
            pnlLogo.Controls.Add(new Label
            {
                Text = "🌿 GreenLife",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });
            pnlSidebar.Controls.Add(pnlLogo);

            pnlSidebar.Controls.Add(new Label
            {
                Text = $"🛒 {SessionManager.GetCurrentUserName()}\nCustomer",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 230, 200),
                Location = new Point(10, 90),
                Size = new Size(200, 40),
                TextAlign = ContentAlignment.MiddleCenter
            });

            string[] menuItems = {
                "🏠 Home",
                "🔍 Browse Products",
                "🛒 My Cart & Orders",
                "📦 Track My Orders",
                "👤 My Profile",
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

            // ─── Main area: welcome panel ─────────────────────────────────
            Panel pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 245, 240),
                Padding = new Padding(30)
            };

            Label lblWelcome = new Label
            {
                Text = $"Welcome, {SessionManager.CurrentCustomer?.FullName ?? "Customer"}! 🌱",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                Location = new Point(30, 30),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Discover fresh organic products and manage your orders below.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(30, 75),
                AutoSize = true
            };

            // Quick action buttons
            string[] actions = { "🔍 Browse Products", "🛒 Place Order", "📦 Track Orders", "👤 Profile" };
            Color[] colors = {
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(21, 101, 192),
                Color.FromArgb(123, 31, 162),
                Color.FromArgb(183, 28, 28)
            };

            for (int i = 0; i < actions.Length; i++)
            {
                int idx = i;
                Button btn = new Button
                {
                    Text = actions[i],
                    Size = new Size(170, 80),
                    Location = new Point(30 + i * 190, 120),
                    BackColor = colors[i],
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = "🔍 Browse Products|🛒 My Cart & Orders|📦 Track My Orders|👤 My Profile".Split('|')[i]
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += SidebarBtn_Click;
                pnlMain.Controls.Add(btn);
            }

            pnlMain.Controls.AddRange(new Control[] { lblWelcome, lblSub });
            this.Controls.AddRange(new Control[] { pnlMain, pnlSidebar });
        }

        private void SidebarBtn_Click(object sender, EventArgs e)
        {
            string tag = ((Button)sender).Tag?.ToString() ?? "";
            switch (tag)
            {
                case "🔍 Browse Products":
                    new SearchProductsForm().ShowDialog(this);
                    break;
                case "🛒 My Cart & Orders":
                    new PlaceOrderForm().ShowDialog(this);
                    break;
                case "📦 Track My Orders":
                    new TrackOrdersForm().ShowDialog(this);
                    break;
                case "👤 My Profile":
                    new CustomerProfileForm().ShowDialog(this);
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
