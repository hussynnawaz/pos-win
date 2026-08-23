namespace pointofsale.Forms
{
    partial class POSForm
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
            lblCashier = new Label();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductInfo = new Label();
            dgvCart = new DataGridView();
            lblSubTotal = new Label();
            lblDiscount = new Label();
            lblTax = new Label();
            lblTotal = new Label();
            txtDiscount = new TextBox();
            lblDiscountLabel = new Label();
            btnAddManual = new Button();
            btnRemoveItem = new Button();
            btnClearCart = new Button();
            btnCheckout = new Button();
            panelTop = new Panel();
            panelCart = new Panel();
            panelBottom = new Panel();

            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelTop.SuspendLayout();
            panelCart.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();

            // panelTop
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 70;
            panelTop.BackColor = Color.FromArgb(45, 45, 48);
            panelTop.Controls.Add(lblCashier);
            panelTop.Controls.Add(lblBarcode);
            panelTop.Controls.Add(txtBarcode);
            panelTop.Controls.Add(lblProductInfo);

            // lblCashier
            lblCashier.Font = new Font("Segoe UI", 11F);
            lblCashier.ForeColor = Color.White;
            lblCashier.Location = new Point(15, 15);
            lblCashier.Size = new Size(300, 25);
            lblCashier.Text = "Cashier: Admin";

            // lblBarcode
            lblBarcode.Font = new Font("Segoe UI", 10F);
            lblBarcode.ForeColor = Color.White;
            lblBarcode.Location = new Point(400, 15);
            lblBarcode.Size = new Size(70, 25);
            lblBarcode.Text = "Barcode:";

            // txtBarcode
            txtBarcode.Font = new Font("Segoe UI", 14F);
            txtBarcode.Location = new Point(475, 10);
            txtBarcode.Size = new Size(280, 34);
            txtBarcode.PlaceholderText = "Scan or type barcode...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            // lblProductInfo
            lblProductInfo.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblProductInfo.ForeColor = Color.FromArgb(200, 200, 100);
            lblProductInfo.Location = new Point(770, 15);
            lblProductInfo.Size = new Size(320, 40);
            lblProductInfo.Text = "";
            lblProductInfo.TextAlign = ContentAlignment.MiddleLeft;

            // panelCart
            panelCart.Dock = DockStyle.Fill;
            panelCart.Controls.Add(dgvCart);
            panelCart.Controls.Add(panelBottom);

            // dgvCart
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.RowHeadersVisible = false;
            dgvCart.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 55);
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            dgvCart.KeyDown += dgvCart_KeyDown;

            // panelBottom
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 200;
            panelBottom.BackColor = Color.FromArgb(30, 30, 30);
            panelBottom.Padding = new Padding(10);

            var yPos = 10;
            var leftX = 10;
            var rightX = 350;
            var labelWidth = 130;

            // lblDiscountLabel
            lblDiscountLabel.Font = new Font("Segoe UI", 10F);
            lblDiscountLabel.ForeColor = Color.White;
            lblDiscountLabel.Location = new Point(leftX, yPos);
            lblDiscountLabel.Size = new Size(labelWidth, 25);
            lblDiscountLabel.Text = "Discount (%):";

            // txtDiscount
            txtDiscount.Font = new Font("Segoe UI", 11F);
            txtDiscount.Location = new Point(leftX + labelWidth + 10, yPos);
            txtDiscount.Size = new Size(80, 30);
            txtDiscount.Text = "0";
            txtDiscount.TextChanged += txtDiscount_TextChanged;

            yPos += 35;
            lblSubTotal.Font = new Font("Segoe UI", 10F);
            lblSubTotal.ForeColor = Color.White;
            lblSubTotal.Location = new Point(leftX, yPos);
            lblSubTotal.Size = new Size(labelWidth + 90, 25);
            lblSubTotal.Text = "Subtotal: $0.00";

            yPos += 28;
            lblDiscount.Font = new Font("Segoe UI", 10F);
            lblDiscount.ForeColor = Color.Orange;
            lblDiscount.Location = new Point(leftX, yPos);
            lblDiscount.Size = new Size(labelWidth + 90, 25);
            lblDiscount.Text = "Discount: -$0.00";

            yPos += 28;
            lblTax.Font = new Font("Segoe UI", 10F);
            lblTax.ForeColor = Color.White;
            lblTax.Location = new Point(leftX, yPos);
            lblTax.Size = new Size(labelWidth + 90, 25);
            lblTax.Text = "Tax: $0.00";

            yPos += 32;
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.LimeGreen;
            lblTotal.Location = new Point(leftX, yPos);
            lblTotal.Size = new Size(labelWidth + 90, 35);
            lblTotal.Text = "TOTAL: $0.00";

            // Buttons on right side
            var btnX = rightX;
            var btnW = 160;
            var btnH = 40;

            btnAddManual.Font = new Font("Segoe UI", 9F);
            btnAddManual.Location = new Point(btnX, 10);
            btnAddManual.Size = new Size(btnW, btnH);
            btnAddManual.Text = "Add Product...";
            btnAddManual.FlatStyle = FlatStyle.Flat;
            btnAddManual.Click += btnAddManual_Click;

            btnRemoveItem.Font = new Font("Segoe UI", 9F);
            btnRemoveItem.Location = new Point(btnX, 55);
            btnRemoveItem.Size = new Size(btnW, btnH);
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.BackColor = Color.FromArgb(200, 50, 50);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Click += btnRemoveItem_Click;

            btnClearCart.Font = new Font("Segoe UI", 9F);
            btnClearCart.Location = new Point(btnX, 100);
            btnClearCart.Size = new Size(btnW, btnH);
            btnClearCart.Text = "Clear Cart";
            btnClearCart.BackColor = Color.FromArgb(100, 100, 100);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Click += btnClearCart_Click;

            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.Location = new Point(btnX, 150);
            btnCheckout.Size = new Size(btnW, 40);
            btnCheckout.Text = "CHECKOUT";
            btnCheckout.BackColor = Color.FromArgb(0, 150, 50);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Click += btnCheckout_Click;

            panelBottom.Controls.Add(lblDiscountLabel);
            panelBottom.Controls.Add(txtDiscount);
            panelBottom.Controls.Add(lblSubTotal);
            panelBottom.Controls.Add(lblDiscount);
            panelBottom.Controls.Add(lblTax);
            panelBottom.Controls.Add(lblTotal);
            panelBottom.Controls.Add(btnAddManual);
            panelBottom.Controls.Add(btnRemoveItem);
            panelBottom.Controls.Add(btnClearCart);
            panelBottom.Controls.Add(btnCheckout);

            // POSForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 680);
            Controls.Add(panelCart);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POS - Checkout";

            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelCart.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblCashier;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblProductInfo;
        private DataGridView dgvCart;
        private Label lblSubTotal;
        private Label lblDiscount;
        private Label lblTax;
        private Label lblTotal;
        private TextBox txtDiscount;
        private Label lblDiscountLabel;
        private Button btnAddManual;
        private Button btnRemoveItem;
        private Button btnClearCart;
        private Button btnCheckout;
        private Panel panelTop;
        private Panel panelCart;
        private Panel panelBottom;
    }
}
