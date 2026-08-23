namespace pointofsale.Forms
{
    partial class ReceiptPreviewForm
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
            txtPreview = new TextBox();
            btnPrint = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            SuspendLayout();

            // lblTitle
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 35;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 150, 50);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Text = "POS Slip Preview";

            // txtPreview
            txtPreview.Dock = DockStyle.Fill;
            txtPreview.Font = new Font("Courier New", 10F, FontStyle.Regular);
            txtPreview.ReadOnly = true;
            txtPreview.BackColor = Color.White;
            txtPreview.Multiline = true;
            txtPreview.ScrollBars = ScrollBars.Vertical;
            txtPreview.WordWrap = false;
            txtPreview.BackColor = Color.WhiteSmoke;

            // btnPrint
            btnPrint.Dock = DockStyle.Bottom;
            btnPrint.Height = 45;
            btnPrint.Text = "PRINT RECEIPT";
            btnPrint.BackColor = Color.FromArgb(0, 150, 50);
            btnPrint.ForeColor = Color.White;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPrint.Click += btnPrint_Click;

            // btnClose
            btnClose.Dock = DockStyle.Bottom;
            btnClose.Height = 35;
            btnClose.Text = "Close";
            btnClose.BackColor = Color.FromArgb(100, 100, 100);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Click += btnClose_Click;

            // ReceiptPreviewForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 650);
            Controls.Add(txtPreview);
            Controls.Add(btnClose);
            Controls.Add(btnPrint);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "POS Slip";

            ResumeLayout(false);
        }

        private TextBox txtPreview;
        private Button btnPrint;
        private Button btnClose;
        private Label lblTitle;
    }
}
