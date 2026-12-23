namespace GUI
{
    partial class FormDangNhap
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private TextBox txtMaNV = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkHienMatKhau = null!;
        private Button btnDangNhap = null!;
        private Button btnThoat = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            pnlHeader = new Panel { BackColor = Color.FromArgb(27, 67, 50), Dock = DockStyle.Top, Height = 64 };
            lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = "ĐĂNG NHẬP – QUẢN LÝ BOARD GAME",
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblTitle);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(28, 22, 28, 18)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var lblMaNV = new Label { Text = "Mã nhân viên:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 8, 14, 8) };
            txtMaNV = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Text = "NV01", Margin = new Padding(0, 6, 0, 6) };

            var lblPassword = new Label { Text = "Mật khẩu:", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 8, 14, 8) };
            txtPassword = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Text = "admin", UseSystemPasswordChar = true, Margin = new Padding(0, 6, 0, 6) };

            chkHienMatKhau = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 4, 0, 10) };
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

            var flowBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false, Margin = new Padding(0, 6, 0, 0) };
            btnDangNhap = new Button
            {
                Text = "Đăng nhập",
                AutoSize = true,
                MinimumSize = new Size(115, 36),
                BackColor = Color.FromArgb(27, 67, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            btnDangNhap.Click += btnDangNhap_Click;

            btnThoat = new Button
            {
                Text = "Thoát",
                AutoSize = true,
                MinimumSize = new Size(100, 36),
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            btnThoat.Click += btnThoat_Click;
            flowBtns.Controls.AddRange([btnDangNhap, btnThoat]);

            layout.Controls.Add(lblMaNV, 0, 0);
            layout.Controls.Add(txtMaNV, 1, 0);
            layout.Controls.Add(lblPassword, 0, 1);
            layout.Controls.Add(txtPassword, 1, 1);
            layout.Controls.Add(chkHienMatKhau, 1, 2);
            layout.Controls.Add(flowBtns, 1, 3);

            AcceptButton = btnDangNhap;
            CancelButton = btnThoat;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 275);
            Controls.Add(layout);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống";
            ResumeLayout(false);
        }
    }
}
