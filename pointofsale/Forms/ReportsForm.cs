using pointofsale.Data;

namespace pointofsale.Forms
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            dtpStart.Value = DateTime.Today.AddDays(-7);
            dtpEnd.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            LoadReport();
        }

        private void LoadReport()
        {
            var sales = DatabaseHelper.GetSalesByDateRange(dtpStart.Value, dtpEnd.Value);

            dgvSales.DataSource = sales.Select(s => new
            {
                s.Id,
                Date = s.SaleDate.ToString("g"),
                Items = s.Items.Count,
                SubTotal = CurrencyHelper.FormatPkr(s.SubTotal),
                Discount = CurrencyHelper.FormatPkr(s.DiscountAmount),
                Tax = CurrencyHelper.FormatPkr(s.TaxAmount),
                Total = CurrencyHelper.FormatPkr(s.Total),
                s.PaymentMethod
            }).ToList();

            var totalSales = sales.Sum(s => s.Total);
            var totalTransactions = sales.Count;
            var avgTransaction = totalTransactions > 0 ? totalSales / totalTransactions : 0;

            lblSummary.Text = $"Transactions: {totalTransactions}  |  Total Revenue: {CurrencyHelper.FormatPkr(totalSales)}  |  Avg Transaction: {CurrencyHelper.FormatPkr(avgTransaction)}";

            var cashTotal = sales.Where(s => s.PaymentMethod == "Cash").Sum(s => s.Total);
            var cardTotal = sales.Where(s => s.PaymentMethod is "Credit Card" or "Debit Card").Sum(s => s.Total);
            var mobileTotal = sales.Where(s => s.PaymentMethod == "Mobile Pay").Sum(s => s.Total);

            lblPayments.Text = $"Cash: {CurrencyHelper.FormatPkr(cashTotal)}  |  Cards: {CurrencyHelper.FormatPkr(cardTotal)}  |  Mobile: {CurrencyHelper.FormatPkr(mobileTotal)}";
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnToday_Click(object? sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            LoadReport();
        }

        private void btnLast7_Click(object? sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(-7);
            dtpEnd.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            LoadReport();
        }

        private void btnLast30_Click(object? sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(-30);
            dtpEnd.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            LoadReport();
        }
    }
}
