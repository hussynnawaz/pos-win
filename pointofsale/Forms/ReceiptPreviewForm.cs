using System.Drawing.Printing;

namespace pointofsale.Forms
{
    public partial class ReceiptPreviewForm : Form
    {
        private readonly string _receiptText;
        private readonly int _saleId;

        public ReceiptPreviewForm(string receiptText, int saleId)
        {
            InitializeComponent();
            _receiptText = receiptText;
            _saleId = saleId;
            txtPreview.Text = receiptText;
            txtPreview.SelectAll();
            txtPreview.SelectionStart = 0;
        }

        private void btnPrint_Click(object? sender, EventArgs e)
        {
            try
            {
                using var printDoc = new PrintDocument();
                printDoc.DocumentName = $"Receipt #{_saleId}";

                var printerSettings = new PrinterSettings
                {
                    PrinterName = GetDefaultPrinter() ?? ""
                };

                if (string.IsNullOrEmpty(printerSettings.PrinterName))
                {
                    MessageBox.Show("No printer found. Please install a printer.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                printDoc.PrinterSettings = printerSettings;

                // Set paper size to 80mm thermal roll (315 pixels at 100dpi)
                printDoc.DefaultPageSettings.PaperSize = new PaperSize("80mm Thermal", 315, 1000);
                printDoc.DefaultPageSettings.Margins = new Margins(10, 10, 0, 0);

                printDoc.PrintPage += (s, ev) =>
                {
                    var font = new Font("Courier New", 9F, FontStyle.Regular);
                    var brush = Brushes.Black;
                    var x = ev.MarginBounds.Left;
                    var y = ev.MarginBounds.Top;
                    var lineHeight = ev.Graphics != null ? (int)font.GetHeight(ev.Graphics) : 14;

                    using var sr = new StringReader(_receiptText);
                    string? line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        ev.Graphics?.DrawString(line, font, brush, x, y);
                        y += lineHeight;
                    }

                    font.Dispose();
                };

                printDoc.Print();
                MessageBox.Show("Receipt sent to printer.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print error: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string? GetDefaultPrinter()
        {
            return PrinterSettings.InstalledPrinters.Count > 0
                ? PrinterSettings.InstalledPrinters[0]
                : null;
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
