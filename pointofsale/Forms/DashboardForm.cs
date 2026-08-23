using pointofsale.Data;
using pointofsale.Models;

namespace pointofsale.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly Employee _employee;

        public DashboardForm(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            lblWelcome.Text = $"Welcome, {employee.FullName} ({employee.Role})";
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            var todayTotal = DatabaseHelper.GetDailyTotal(DateTime.Today);
            lblTodaySales.Text = $"Today's Sales: {CurrencyHelper.FormatPkr(todayTotal)}";
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            using var posForm = new POSForm(_employee);
            posForm.ShowDialog();
            LoadDashboardData();
        }

        private void btnProducts_Click(object? sender, EventArgs e)
        {
            using var form = new ProductForm();
            form.ShowDialog();
        }

        private void btnInventory_Click(object? sender, EventArgs e)
        {
            using var form = new InventoryForm();
            form.ShowDialog();
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            using var form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
