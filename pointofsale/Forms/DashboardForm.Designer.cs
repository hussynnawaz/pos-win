namespace pointofsale.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            lblTodaySales = new Label();
            btnPOS = new Button();
            btnProducts = new Button();
            btnInventory = new Button();
            btnReports = new Button();
            btnLogout = new Button();
            SuspendLayout();

            // lblWelcome
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(20, 20);
            lblWelcome.Size = new Size(760, 40);
            lblWelcome.Text = "Welcome, Admin";

            // lblTodaySales
            lblTodaySales.Font = new Font("Segoe UI", 14F);
            lblTodaySales.ForeColor = Color.FromArgb(0, 150, 50);
            lblTodaySales.Location = new Point(20, 70);
            lblTodaySales.Size = new Size(760, 35);
            lblTodaySales.Text = "Today's Sales: $0.00";

            // btnPOS
            btnPOS.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnPOS.Location = new Point(40, 140);
            btnPOS.Size = new Size(340, 120);
            btnPOS.Text = "🛒  Open POS";
            btnPOS.BackColor = Color.FromArgb(0, 122, 204);
            btnPOS.ForeColor = Color.White;
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Click += btnPOS_Click;

            // btnProducts
            btnProducts.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnProducts.Location = new Point(420, 140);
            btnProducts.Size = new Size(340, 120);
            btnProducts.Text = "📦  Products";
            btnProducts.BackColor = Color.FromArgb(60, 60, 60);
            btnProducts.ForeColor = Color.White;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Click += btnProducts_Click;

            // btnInventory
            btnInventory.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnInventory.Location = new Point(40, 290);
            btnInventory.Size = new Size(340, 120);
            btnInventory.Text = "📋  Inventory";
            btnInventory.BackColor = Color.FromArgb(60, 60, 60);
            btnInventory.ForeColor = Color.White;
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Click += btnInventory_Click;

            // btnReports
            btnReports.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnReports.Location = new Point(420, 290);
            btnReports.Size = new Size(340, 120);
            btnReports.Text = "📊  Reports";
            btnReports.BackColor = Color.FromArgb(60, 60, 60);
            btnReports.ForeColor = Color.White;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Click += btnReports_Click;

            // btnLogout
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.Location = new Point(650, 440);
            btnLogout.Size = new Size(110, 35);
            btnLogout.Text = "Logout";
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Click += btnLogout_Click;

            // DashboardForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 490);
            Controls.Add(lblWelcome);
            Controls.Add(lblTodaySales);
            Controls.Add(btnPOS);
            Controls.Add(btnProducts);
            Controls.Add(btnInventory);
            Controls.Add(btnReports);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POS System - Dashboard";
            ResumeLayout(false);
        }

        private Label lblWelcome;
        private Label lblTodaySales;
        private Button btnPOS;
        private Button btnProducts;
        private Button btnInventory;
        private Button btnReports;
        private Button btnLogout;
    }
}
