namespace pointofsale.Forms
{
    partial class LoginForm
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
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(120, 30);
            lblTitle.Size = new Size(260, 45);
            lblTitle.Text = "Point of Sale";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblUsername
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(80, 100);
            lblUsername.Size = new Size(100, 25);
            lblUsername.Text = "Username:";

            // txtUsername
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.Location = new Point(80, 130);
            txtUsername.Size = new Size(340, 34);

            // lblPassword
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(80, 180);
            lblPassword.Size = new Size(100, 25);
            lblPassword.Text = "Password:";

            // txtPassword
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(80, 210);
            txtPassword.Size = new Size(340, 34);
            txtPassword.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.Location = new Point(80, 270);
            btnLogin.Size = new Size(340, 45);
            btnLogin.Text = "Login";
            btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Click += btnLogin_Click;

            // LoginForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 350);
            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POS System - Login";
            KeyDown += LoginForm_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}
