using pointofsale.Data;
using pointofsale.Models;

namespace pointofsale.Forms
{
    public partial class InventoryForm : Form
    {
        private List<Product> _products = new();

        public InventoryForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _products = DatabaseHelper.GetAllProducts();
            dgvInventory.DataSource = _products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Barcode,
                Stock = p.StockQuantity,
                p.Category,
                Status = p.StockQuantity == 0 ? "OUT OF STOCK" : p.StockQuantity <= 5 ? "LOW" : "OK"
            }).ToList();

            dgvLogs.DataSource = DatabaseHelper.GetInventoryLogs().Select(l => new
            {
                l.ProductName,
                l.QuantityChange,
                l.Reason,
                Date = l.LogDate.ToString("g")
            }).ToList();
        }

        private void btnAdjust_Click(object? sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null || dgvInventory.CurrentRow.Index >= _products.Count)
            {
                MessageBox.Show("Select a product first.", "Adjust Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = _products[dgvInventory.CurrentRow.Index];

            using var form = new Form
            {
                Text = $"Adjust Stock - {product.Name}",
                Size = new Size(400, 220),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblCurrent = new Label { Text = $"Current Stock: {product.StockQuantity}", Location = new Point(20, 20), Size = new Size(350, 25), Font = new Font("Segoe UI", 11F) };
            var lblChange = new Label { Text = "Quantity Change (+/-):", Location = new Point(20, 60), Size = new Size(200, 25) };
            var txtChange = new TextBox { Location = new Point(220, 57), Size = new Size(120, 25), Font = new Font("Segoe UI", 11F) };
            var lblReason = new Label { Text = "Reason:", Location = new Point(20, 100), Size = new Size(200, 25) };
            var txtReason = new TextBox { Location = new Point(220, 97), Size = new Size(120, 25) };

            var btnConfirm = new Button
            {
                Text = "Confirm",
                Location = new Point(100, 140),
                Size = new Size(200, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConfirm.Click += (s, ev) =>
            {
                if (!int.TryParse(txtChange.Text, out var change))
                {
                    MessageBox.Show("Enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtReason.Text))
                {
                    MessageBox.Show("Enter a reason.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newStock = product.StockQuantity + change;
                if (newStock < 0)
                {
                    MessageBox.Show("Stock cannot go below zero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                product.StockQuantity = newStock;
                DatabaseHelper.UpdateProduct(product);
                DatabaseHelper.LogInventoryChange(product.Id, product.Name, change, txtReason.Text.Trim());
                form.Close();
            };

            form.Controls.AddRange(new Control[] { lblCurrent, lblChange, txtChange, lblReason, txtReason, btnConfirm });
            form.ShowDialog();
            LoadData();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadData();
        }
    }
}
