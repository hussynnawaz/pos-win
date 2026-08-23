namespace pointofsale.Forms
{
    partial class ReportsForm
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
            lblTitle = new Label();
            lblFrom = new Label();
            lblTo = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            btnRefresh = new Button();
            btnToday = new Button();
            btnLast7 = new Button();
            btnLast30 = new Button();
            lblSummary = new Label();
            lblPayments = new Label();
            dgvSales = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.Text = "Sales Reports";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Size = new Size(300, 35);

            // Date controls
            lblFrom.Text = "From:";
            lblFrom.Location = new Point(15, 65);
            lblFrom.Size = new Size(50, 25);

            dtpStart.Location = new Point(70, 62);
            dtpStart.Size = new Size(200, 25);
            dtpStart.Format = DateTimePickerFormat.Short;

            lblTo.Text = "To:";
            lblTo.Location = new Point(290, 65);
            lblTo.Size = new Size(30, 25);

            dtpEnd.Location = new Point(320, 62);
            dtpEnd.Size = new Size(200, 25);
            dtpEnd.Format = DateTimePickerFormat.Short;

            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(540, 60);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.BackColor = Color.FromArgb(0, 122, 204);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Click += btnRefresh_Click;

            btnToday.Text = "Today";
            btnToday.Location = new Point(15, 100);
            btnToday.Size = new Size(80, 30);
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.Click += btnToday_Click;

            btnLast7.Text = "Last 7 Days";
            btnLast7.Location = new Point(105, 100);
            btnLast7.Size = new Size(100, 30);
            btnLast7.FlatStyle = FlatStyle.Flat;
            btnLast7.Click += btnLast7_Click;

            btnLast30.Text = "Last 30 Days";
            btnLast30.Location = new Point(215, 100);
            btnLast30.Size = new Size(110, 30);
            btnLast30.FlatStyle = FlatStyle.Flat;
            btnLast30.Click += btnLast30_Click;

            // Summary labels
            lblSummary.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSummary.Location = new Point(15, 145);
            lblSummary.Size = new Size(750, 30);
            lblSummary.Text = "Transactions: 0  |  Total Revenue: $0.00  |  Avg: $0.00";

            lblPayments.Font = new Font("Segoe UI", 10F);
            lblPayments.ForeColor = Color.FromArgb(80, 80, 80);
            lblPayments.Location = new Point(15, 175);
            lblPayments.Size = new Size(750, 25);
            lblPayments.Text = "Cash: $0.00  |  Cards: $0.00  |  Mobile: $0.00";

            // dgvSales
            dgvSales.Location = new Point(15, 210);
            dgvSales.Size = new Size(750, 370);
            dgvSales.ReadOnly = true;
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.White;
            dgvSales.RowHeadersVisible = false;

            // ReportsForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 600);
            Controls.Add(lblTitle);
            Controls.Add(lblFrom);
            Controls.Add(dtpStart);
            Controls.Add(lblTo);
            Controls.Add(dtpEnd);
            Controls.Add(btnRefresh);
            Controls.Add(btnToday);
            Controls.Add(btnLast7);
            Controls.Add(btnLast30);
            Controls.Add(lblSummary);
            Controls.Add(lblPayments);
            Controls.Add(dgvSales);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales Reports";

            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
        }

        private Label lblTitle;
        private Label lblFrom;
        private Label lblTo;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Button btnRefresh;
        private Button btnToday;
        private Button btnLast7;
        private Button btnLast30;
        private Label lblSummary;
        private Label lblPayments;
        private DataGridView dgvSales;
    }
}
