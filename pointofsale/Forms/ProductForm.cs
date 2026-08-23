using pointofsale.Data;
using pointofsale.Models;

namespace pointofsale.Forms
{
    public partial class ProductForm : Form
    {
        private List<Product> _products = new();

        public ProductForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            _products = DatabaseHelper.GetAllProducts();
            dgvProducts.DataSource = _products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Barcode,
                Price = CurrencyHelper.FormatPkr(p.Price),
                PurchasePrice = CurrencyHelper.FormatPkr(p.PurchasePrice),
                Stock = p.StockQuantity,
                p.Category
            }).ToList();
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtBarcode.Clear();
            txtPrice.Clear();
            txtPurchasePrice.Clear();
            txtStock.Clear();
            txtCategory.Clear();
            txtId.Text = "";
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _products.Count)
            {
                var p = _products[e.RowIndex];
                txtId.Text = p.Id.ToString();
                txtName.Text = p.Name;
                txtBarcode.Text = p.Barcode;
                txtPrice.Text = p.Price.ToString();
                txtPurchasePrice.Text = p.PurchasePrice.ToString();
                txtStock.Text = p.StockQuantity.ToString();
                txtCategory.Text = p.Category;
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            var product = new Product
            {
                Name = txtName.Text.Trim(),
                Barcode = txtBarcode.Text.Trim(),
                Price = decimal.Parse(txtPrice.Text),
                PurchasePrice = decimal.TryParse(txtPurchasePrice.Text, out var pp) ? pp : 0,
                StockQuantity = int.Parse(txtStock.Text),
                Category = txtCategory.Text.Trim()
            };

            DatabaseHelper.AddProduct(product);
            DatabaseHelper.LogInventoryChange(0, product.Name, product.StockQuantity, "Initial stock");
            MessageBox.Show("Product added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadProducts();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || !ValidateInputs()) return;

            var product = new Product
            {
                Id = int.Parse(txtId.Text),
                Name = txtName.Text.Trim(),
                Barcode = txtBarcode.Text.Trim(),
                Price = decimal.Parse(txtPrice.Text),
                PurchasePrice = decimal.TryParse(txtPurchasePrice.Text, out var pp) ? pp : 0,
                StockQuantity = int.Parse(txtStock.Text),
                Category = txtCategory.Text.Trim()
            };

            DatabaseHelper.UpdateProduct(product);
            MessageBox.Show("Product updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadProducts();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;

            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.DeleteProduct(int.Parse(txtId.Text));
                MessageBox.Show("Product deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnGenerateBarcode_Click(object? sender, EventArgs e)
        {
            txtBarcode.Text = DateTime.Now.Ticks.ToString()[^12..];
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text, out _) || decimal.Parse(txtPrice.Text) < 0)
            {
                MessageBox.Show("Valid price is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtStock.Text, out _) || int.Parse(txtStock.Text) < 0)
            {
                MessageBox.Show("Valid stock quantity is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
