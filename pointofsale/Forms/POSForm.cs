using pointofsale.Data;
using pointofsale.Models;
using System.Drawing.Printing;

namespace pointofsale.Forms
{
    public partial class POSForm : Form
    {
        private readonly Employee _employee;
        private readonly List<CartItem> _cart = new();
        private decimal _discountPercent = 0;
        private const decimal TaxRate = 0.10m;

        public POSForm(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            lblCashier.Text = $"Cashier: {employee.FullName}";
            SetupCartColumns();
            txtBarcode.Focus();
        }

        private void SetupCartColumns()
        {
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Code",
                HeaderText = "Code",
                FillWeight = 20,
                ReadOnly = false
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Product Name",
                FillWeight = 35,
                ReadOnly = true
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Qty",
                HeaderText = "Qty",
                FillWeight = 12,
                ReadOnly = false
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                HeaderText = "Price",
                FillWeight = 18,
                ReadOnly = false
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                HeaderText = "Total",
                FillWeight = 15,
                ReadOnly = true
            });
        }

        private void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                var barcode = txtBarcode.Text.Trim();
                if (string.IsNullOrEmpty(barcode)) return;

                var product = DatabaseHelper.GetProductByBarcode(barcode);
                if (product != null)
                {
                    AddToCart(product);
                    lblProductInfo.Text = $"Last: {product.Name}\nBuy: {CurrencyHelper.FormatPkr(product.PurchasePrice)} | Sell: {CurrencyHelper.FormatPkr(product.Price)}";
                }
                else
                {
                    MessageBox.Show("Product not found.", "Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                txtBarcode.Clear();
                txtBarcode.Focus();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void AddToCart(Product product)
        {
            var existing = _cart.FirstOrDefault(c => c.ProductId == product.Id);
            if (existing != null)
            {
                if (existing.Quantity >= product.StockQuantity)
                {
                    MessageBox.Show("Not enough stock.", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity++;
            }
            else
            {
                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show("Out of stock.", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Barcode = product.Barcode,
                    UnitPrice = product.Price,
                    PurchasePrice = product.PurchasePrice,
                    Quantity = 1,
                    MaxStock = product.StockQuantity
                });
            }
            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.CellEndEdit -= dgvCart_CellEndEdit;
            dgvCart.Rows.Clear();
            foreach (var c in _cart)
            {
                var idx = dgvCart.Rows.Add(c.Barcode, c.ProductName, c.Quantity, c.UnitPrice, CurrencyHelper.FormatPkr(c.UnitPrice * c.Quantity));
                dgvCart.Rows[idx].Tag = c;
            }
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;

            var subTotal = _cart.Sum(c => c.UnitPrice * c.Quantity);
            var discount = subTotal * (_discountPercent / 100);
            var afterDiscount = subTotal - discount;
            var tax = afterDiscount * TaxRate;
            var total = afterDiscount + tax;

            lblSubTotal.Text = $"Subtotal: {CurrencyHelper.FormatPkr(subTotal)}";
            lblDiscount.Text = $"Discount ({_discountPercent}%): -{CurrencyHelper.FormatPkr(discount)}";
            lblTax.Text = $"Tax ({TaxRate * 100}%): {CurrencyHelper.FormatPkr(tax)}";
            lblTotal.Text = $"TOTAL: {CurrencyHelper.FormatPkr(total)}";
        }

        private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;

            var cartItem = _cart[e.RowIndex];
            var row = dgvCart.Rows[e.RowIndex];

            if (e.ColumnIndex == dgvCart.Columns["Qty"]?.Index)
            {
                if (int.TryParse(row.Cells["Qty"].Value?.ToString(), out var qty) && qty > 0)
                {
                    if (qty > cartItem.MaxStock)
                    {
                        MessageBox.Show($"Max stock: {cartItem.MaxStock}", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        qty = cartItem.MaxStock;
                    }
                    cartItem.Quantity = qty;
                }
            }
            else if (e.ColumnIndex == dgvCart.Columns["UnitPrice"]?.Index)
            {
                if (decimal.TryParse(row.Cells["UnitPrice"].Value?.ToString(), out var price) && price >= 0)
                {
                    cartItem.UnitPrice = price;
                }
            }
            else if (e.ColumnIndex == dgvCart.Columns["Code"]?.Index)
            {
                var newBarcode = row.Cells["Code"].Value?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(newBarcode) && newBarcode != cartItem.Barcode)
                {
                    var product = DatabaseHelper.GetProductByBarcode(newBarcode);
                    if (product != null)
                    {
                        var existing = _cart.FirstOrDefault(c => c.ProductId == product.Id && c != cartItem);
                        if (existing != null)
                        {
                            existing.Quantity += cartItem.Quantity;
                            _cart.Remove(cartItem);
                            lblProductInfo.Text = $"Merged: {product.Name}\nBuy: {CurrencyHelper.FormatPkr(product.PurchasePrice)} | Sell: {CurrencyHelper.FormatPkr(product.Price)}";
                        }
                        else
                        {
                            cartItem.ProductId = product.Id;
                            cartItem.ProductName = product.Name;
                            cartItem.Barcode = product.Barcode;
                            cartItem.UnitPrice = product.Price;
                            cartItem.PurchasePrice = product.PurchasePrice;
                            cartItem.MaxStock = product.StockQuantity;
                            lblProductInfo.Text = $"Switched: {product.Name}\nBuy: {CurrencyHelper.FormatPkr(product.PurchasePrice)} | Sell: {CurrencyHelper.FormatPkr(product.Price)}";
                        }
                    }
                    else
                    {
                        MessageBox.Show("Product not found for this barcode.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        row.Cells["Code"].Value = cartItem.Barcode;
                    }
                }
            }

            row.Cells["Total"].Value = CurrencyHelper.FormatPkr(cartItem.UnitPrice * cartItem.Quantity);
            RefreshCart();
        }

        private void dgvCart_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvCart.CurrentRow != null)
            {
                btnRemoveItem_Click(sender, e);
                e.Handled = true;
            }
        }

        private void btnAddManual_Click(object? sender, EventArgs e)
        {
            var products = DatabaseHelper.GetAllProducts();
            using var selectForm = new Form
            {
                Text = "Select Product",
                Size = new Size(600, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var listBox = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11F) };
            foreach (var p in products)
            {
                listBox.Items.Add($"{p.Name} - Sell: {CurrencyHelper.FormatPkr(p.Price)} | Buy: {CurrencyHelper.FormatPkr(p.PurchasePrice)} (Stock: {p.StockQuantity})");
            }

            var btnAdd = new Button { Text = "Add Selected", Dock = DockStyle.Bottom, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White };
            btnAdd.Click += (s, ev) =>
            {
                if (listBox.SelectedIndex >= 0)
                {
                    AddToCart(products[listBox.SelectedIndex]);
                    var p = products[listBox.SelectedIndex];
                    lblProductInfo.Text = $"Added: {p.Name}\nBuy: {CurrencyHelper.FormatPkr(p.PurchasePrice)} | Sell: {CurrencyHelper.FormatPkr(p.Price)}";
                    selectForm.Close();
                }
            };

            selectForm.Controls.Add(listBox);
            selectForm.Controls.Add(btnAdd);
            selectForm.ShowDialog();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null && dgvCart.CurrentRow.Index >= 0 && dgvCart.CurrentRow.Index < _cart.Count)
            {
                _cart.RemoveAt(dgvCart.CurrentRow.Index);
                RefreshCart();
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            _cart.Clear();
            _discountPercent = 0;
            txtDiscount.Text = "0";
            lblProductInfo.Text = "";
            RefreshCart();
        }

        private void txtDiscount_TextChanged(object? sender, EventArgs e)
        {
            if (decimal.TryParse(txtDiscount.Text, out var disc))
            {
                _discountPercent = Math.Clamp(disc, 0, 100);
                RefreshCart();
            }
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var subTotal = _cart.Sum(c => c.UnitPrice * c.Quantity);
            var discount = subTotal * (_discountPercent / 100);
            var afterDiscount = subTotal - discount;
            var tax = afterDiscount * TaxRate;
            var total = afterDiscount + tax;

            var confirmMsg = $"Subtotal: {CurrencyHelper.FormatPkr(subTotal)}\nDiscount: -{CurrencyHelper.FormatPkr(discount)}\nTax: {CurrencyHelper.FormatPkr(tax)}\nTotal: {CurrencyHelper.FormatPkr(total)}\n\nConfirm sale?";
            if (MessageBox.Show(confirmMsg, "Confirm Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var paymentMethods = new[] { "Cash", "Credit Card", "Debit Card", "Mobile Pay" };
            string selectedMethod = "Cash";

            using var payForm = new Form
            {
                Text = "Select Payment Method",
                Size = new Size(350, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var cmbPayment = new ComboBox
            {
                Location = new Point(30, 30),
                Size = new Size(270, 30),
                Font = new Font("Segoe UI", 12F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPayment.Items.AddRange(paymentMethods);
            cmbPayment.SelectedIndex = 0;

            var btnConfirmPay = new Button
            {
                Text = "Confirm",
                Location = new Point(30, 90),
                Size = new Size(270, 40),
                BackColor = Color.FromArgb(0, 150, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            btnConfirmPay.Click += (s, ev) =>
            {
                selectedMethod = cmbPayment.SelectedItem?.ToString() ?? "Cash";
                payForm.DialogResult = DialogResult.OK;
                payForm.Close();
            };

            payForm.Controls.Add(cmbPayment);
            payForm.Controls.Add(btnConfirmPay);

            if (payForm.ShowDialog() != DialogResult.OK) return;

            var sale = new Sale
            {
                EmployeeId = _employee.Id,
                SubTotal = subTotal,
                DiscountAmount = discount,
                TaxAmount = tax,
                Total = total,
                PaymentMethod = selectedMethod,
                Items = _cart.Select(c => new SaleItem
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice,
                    TotalPrice = c.UnitPrice * c.Quantity
                }).ToList()
            };

            var saleId = DatabaseHelper.CreateSale(sale);

            foreach (var item in sale.Items)
            {
                DatabaseHelper.LogInventoryChange(item.ProductId, item.ProductName, -item.Quantity, $"Sale #{saleId}");
            }

            var slipText = GeneratePosSlip(saleId, sale, selectedMethod);
            using var slipForm = new ReceiptPreviewForm(slipText, saleId);
            slipForm.ShowDialog();

            _cart.Clear();
            _discountPercent = 0;
            txtDiscount.Text = "0";
            lblProductInfo.Text = "";
            RefreshCart();
        }

        private string GeneratePosSlip(int saleId, Sale sale, string paymentMethod)
        {
            var sb = new System.Text.StringBuilder();
            var line = new string('-', 48);
            var doubleLine = new string('=', 48);

            sb.AppendLine(doubleLine);
            sb.AppendLine(CenterText("MALIK TUC SHOP"));
            sb.AppendLine(CenterText("POINT OF SALE"));
            sb.AppendLine(doubleLine);
            sb.AppendLine($"Date: {sale.SaleDate:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Receipt #: {saleId:D6}");
            sb.AppendLine($"Cashier: {_employee.FullName}");
            sb.AppendLine($"Payment: {paymentMethod}");
            sb.AppendLine(line);
            sb.AppendLine($"{PadRight("Item", 22)}{"Qty",5}{"Price",10}{"Total",10}");
            sb.AppendLine(line);

            foreach (var item in sale.Items)
            {
                var name = item.ProductName.Length > 21 ? item.ProductName[..21] + "." : item.ProductName;
                sb.AppendLine($"{PadRight(name, 22)}{item.Quantity,5}{PadRight(CurrencyHelper.FormatPkr(item.UnitPrice), 10)}{PadRight(CurrencyHelper.FormatPkr(item.TotalPrice), 10)}");
            }

            sb.AppendLine(line);
            sb.AppendLine($"{PadRight("Subtotal:", 38)}{PadRight(CurrencyHelper.FormatPkr(sale.SubTotal), 8)}");
            if (sale.DiscountAmount > 0)
                sb.AppendLine($"{PadRight($"Discount ({_discountPercent}%):", 38)}-{PadRight(CurrencyHelper.FormatPkr(sale.DiscountAmount), 7)}");
            sb.AppendLine($"{PadRight($"Tax ({TaxRate * 100}%):", 38)}{PadRight(CurrencyHelper.FormatPkr(sale.TaxAmount), 8)}");
            sb.AppendLine(doubleLine);
            sb.AppendLine($"{PadRight("TOTAL:", 38)}{PadRight(CurrencyHelper.FormatPkr(sale.Total), 8)}");
            sb.AppendLine(doubleLine);
            sb.AppendLine();
            sb.AppendLine(CenterText("Thank you for shopping!"));
            sb.AppendLine(CenterText("Come again soon"));
            sb.AppendLine();
            sb.AppendLine(doubleLine);

            return sb.ToString();
        }

        private static string CenterText(string text)
        {
            int pad = (48 - text.Length) / 2;
            return pad > 0 ? new string(' ', pad) + text : text;
        }

        private static string PadRight(string text, int width)
        {
            return text.Length >= width ? text[..width] : text + new string(' ', width - text.Length);
        }

        private class CartItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public string Barcode { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
            public decimal PurchasePrice { get; set; }
            public int Quantity { get; set; }
            public int MaxStock { get; set; }
        }
    }
}
