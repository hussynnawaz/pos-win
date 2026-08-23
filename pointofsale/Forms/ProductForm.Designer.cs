namespace pointofsale.Forms
{
    partial class ProductForm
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
            dgvProducts = new DataGridView();
            lblName = new Label();
            lblBarcode = new Label();
            lblPrice = new Label();
            lblPurchasePrice = new Label();
            lblStock = new Label();
            lblCategory = new Label();
            lblId = new Label();
            txtName = new TextBox();
            txtBarcode = new TextBox();
            txtPrice = new TextBox();
            txtPurchasePrice = new TextBox();
            txtStock = new TextBox();
            txtCategory = new TextBox();
            txtId = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnGenerateBarcode = new Button();
            grpInput = new GroupBox();

            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            grpInput.SuspendLayout();
            SuspendLayout();

            // dgvProducts
            dgvProducts.Dock = DockStyle.Top;
            dgvProducts.Height = 300;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // grpInput
            grpInput.Text = "Product Details";
            grpInput.Font = new Font("Segoe UI", 10F);
            grpInput.Location = new Point(20, 320);
            grpInput.Size = new Size(740, 260);

            var yStart = 25;
            var yStep = 35;
            var lblX = 15;
            var txtX = 140;
            var txtW = 250;

            lblId.Text = "ID:";
            lblId.Location = new Point(lblX, yStart + yStep * 0);
            lblId.Size = new Size(120, 25);
            txtId.Location = new Point(txtX, yStart + yStep * 0);
            txtId.Size = new Size(txtW, 25);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.LightGray;

            lblName.Text = "Product Name:";
            lblName.Location = new Point(lblX, yStart + yStep * 1);
            lblName.Size = new Size(120, 25);
            txtName.Location = new Point(txtX, yStart + yStep * 1);
            txtName.Size = new Size(txtW, 25);

            lblBarcode.Text = "Barcode:";
            lblBarcode.Location = new Point(lblX, yStart + yStep * 2);
            lblBarcode.Size = new Size(120, 25);
            txtBarcode.Location = new Point(txtX, yStart + yStep * 2);
            txtBarcode.Size = new Size(txtW, 25);

            btnGenerateBarcode.Text = "Generate";
            btnGenerateBarcode.Location = new Point(txtX + txtW + 10, yStart + yStep * 2);
            btnGenerateBarcode.Size = new Size(80, 25);
            btnGenerateBarcode.Click += btnGenerateBarcode_Click;

            lblPrice.Text = "Selling Price:";
            lblPrice.Location = new Point(lblX, yStart + yStep * 3);
            lblPrice.Size = new Size(120, 25);
            txtPrice.Location = new Point(txtX, yStart + yStep * 3);
            txtPrice.Size = new Size(txtW, 25);

            lblPurchasePrice.Text = "Purchase Price:";
            lblPurchasePrice.Location = new Point(lblX, yStart + yStep * 4);
            lblPurchasePrice.Size = new Size(120, 25);
            txtPurchasePrice.Location = new Point(txtX, yStart + yStep * 4);
            txtPurchasePrice.Size = new Size(txtW, 25);

            lblStock.Text = "Stock Quantity:";
            lblStock.Location = new Point(lblX, yStart + yStep * 5);
            lblStock.Size = new Size(120, 25);
            txtStock.Location = new Point(txtX, yStart + yStep * 5);
            txtStock.Size = new Size(txtW, 25);

            lblCategory.Text = "Category:";
            lblCategory.Location = new Point(lblX, yStart + yStep * 6);
            lblCategory.Size = new Size(120, 25);
            txtCategory.Location = new Point(txtX, yStart + yStep * 6);
            txtCategory.Size = new Size(txtW, 25);

            // Buttons
            var btnX = 450;
            var btnW = 130;
            var btnH = 35;

            btnAdd.Text = "Add New";
            btnAdd.Location = new Point(btnX, yStart);
            btnAdd.Size = new Size(btnW, btnH);
            btnAdd.BackColor = Color.FromArgb(0, 150, 50);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(btnX, yStart + 45);
            btnUpdate.Size = new Size(btnW, btnH);
            btnUpdate.BackColor = Color.FromArgb(0, 122, 204);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(btnX, yStart + 90);
            btnDelete.Size = new Size(btnW, btnH);
            btnDelete.BackColor = Color.FromArgb(200, 50, 50);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "Clear";
            btnClear.Location = new Point(btnX, yStart + 135);
            btnClear.Size = new Size(btnW, btnH);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Click += btnClear_Click;

            grpInput.Controls.AddRange(new Control[] {
                lblId, txtId, lblName, txtName, lblBarcode, txtBarcode,
                btnGenerateBarcode, lblPrice, txtPrice, lblPurchasePrice, txtPurchasePrice,
                lblStock, txtStock, lblCategory, txtCategory, btnAdd, btnUpdate, btnDelete, btnClear
            });

            // ProductForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 600);
            Controls.Add(dgvProducts);
            Controls.Add(grpInput);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Management";

            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridView dgvProducts;
        private Label lblName;
        private Label lblBarcode;
        private Label lblPrice;
        private Label lblPurchasePrice;
        private Label lblStock;
        private Label lblCategory;
        private Label lblId;
        private TextBox txtName;
        private TextBox txtBarcode;
        private TextBox txtPrice;
        private TextBox txtPurchasePrice;
        private TextBox txtStock;
        private TextBox txtCategory;
        private TextBox txtId;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnGenerateBarcode;
        private GroupBox grpInput;
    }
}
