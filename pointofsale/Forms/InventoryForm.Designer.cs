namespace pointofsale.Forms
{
    partial class InventoryForm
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
            dgvInventory = new DataGridView();
            dgvLogs = new DataGridView();
            btnAdjust = new Button();
            btnRefresh = new Button();
            lblStock = new Label();
            lblLogs = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
            SuspendLayout();

            // lblStock
            lblStock.Text = "Stock Levels";
            lblStock.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStock.Location = new Point(15, 10);
            lblStock.Size = new Size(200, 25);

            // dgvInventory
            dgvInventory.Location = new Point(15, 40);
            dgvInventory.Size = new Size(750, 250);
            dgvInventory.ReadOnly = true;
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.RowHeadersVisible = false;

            // Buttons
            btnAdjust.Text = "Adjust Stock";
            btnAdjust.Location = new Point(15, 300);
            btnAdjust.Size = new Size(130, 35);
            btnAdjust.BackColor = Color.FromArgb(0, 122, 204);
            btnAdjust.ForeColor = Color.White;
            btnAdjust.FlatStyle = FlatStyle.Flat;
            btnAdjust.Click += btnAdjust_Click;

            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(160, 300);
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Click += btnRefresh_Click;

            // lblLogs
            lblLogs.Text = "Recent Inventory Logs";
            lblLogs.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLogs.Location = new Point(15, 350);
            lblLogs.Size = new Size(300, 25);

            // dgvLogs
            dgvLogs.Location = new Point(15, 380);
            dgvLogs.Size = new Size(750, 200);
            dgvLogs.ReadOnly = true;
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.AllowUserToDeleteRows = false;
            dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLogs.BackgroundColor = Color.White;
            dgvLogs.RowHeadersVisible = false;

            // InventoryForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 600);
            Controls.Add(lblStock);
            Controls.Add(dgvInventory);
            Controls.Add(btnAdjust);
            Controls.Add(btnRefresh);
            Controls.Add(lblLogs);
            Controls.Add(dgvLogs);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory Management";

            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvInventory;
        private DataGridView dgvLogs;
        private Button btnAdjust;
        private Button btnRefresh;
        private Label lblStock;
        private Label lblLogs;
    }
}
