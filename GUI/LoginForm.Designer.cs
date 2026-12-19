namespace GUI;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        cover = new CoverPanel();
        brand = new CafeArt();
        illustration = new CafeArt();
        lblCafe = new Label();
        lblDescription = new Label();
        loginPanel = new Panel();
        lblTitle = new Label();
        lblHint = new Label();
        lblEmployee = new Label();
        frameEmployeeId = new Surface();
        employeeId = new TextBox();
        lblPassword = new Label();
        framePassword = new Surface();
        password = new TextBox();
        btnEye = new ActionButton();
        lblError = new Label();
        btnLogin = new ActionButton();
        cover.SuspendLayout();
        loginPanel.SuspendLayout();
        frameEmployeeId.SuspendLayout();
        framePassword.SuspendLayout();
        SuspendLayout();
        // cover
        cover.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        cover.BackColor = Color.FromArgb(16, 60, 54);
        cover.Location = new Point(0, 0);
        cover.Name = "cover";
        cover.Size = new Size(532, 624);
        cover.TabIndex = 0;
        cover.Controls.Add(brand);
        cover.Controls.Add(illustration);
        cover.Controls.Add(lblCafe);
        cover.Controls.Add(lblDescription);
        // brand
        brand.Location = new Point(40, 37);
        brand.Name = "brand";
        brand.Size = new Size(190, 48);
        brand.TabIndex = 0;
        // illustration
        illustration.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        illustration.Kind = ArtworkKind.Scene;
        illustration.Location = new Point(0, 88);
        illustration.Name = "illustration";
        illustration.Size = new Size(532, 372);
        illustration.TabIndex = 1;
        // lblCafe
        lblCafe.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblCafe.AutoEllipsis = true;
        lblCafe.BackColor = Color.Transparent;
        lblCafe.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblCafe.ForeColor = Color.White;
        lblCafe.Text = "Quản lý Board Game";
        lblCafe.TextAlign = ContentAlignment.MiddleLeft;
        lblCafe.UseMnemonic = false;
        lblCafe.Location = new Point(42, 477);
        lblCafe.Name = "lblCafe";
        lblCafe.Size = new Size(480, 43);
        lblCafe.TabIndex = 2;
        // lblDescription
        lblDescription.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblDescription.AutoEllipsis = true;
        lblDescription.BackColor = Color.Transparent;
        lblDescription.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        lblDescription.ForeColor = Color.FromArgb(192, 219, 209);
        lblDescription.Text = "Kho game, hội viên và phiếu thuê tại quầy.";
        lblDescription.TextAlign = ContentAlignment.MiddleLeft;
        lblDescription.UseMnemonic = false;
        lblDescription.Location = new Point(43, 527);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(474, 28);
        lblDescription.TabIndex = 3;
        // loginPanel
        loginPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        loginPanel.BackColor = Color.White;
        loginPanel.Location = new Point(580, 126);
        loginPanel.Name = "loginPanel";
        loginPanel.Size = new Size(390, 380);
        loginPanel.TabIndex = 1;
        loginPanel.Controls.Add(lblTitle);
        loginPanel.Controls.Add(lblHint);
        loginPanel.Controls.Add(lblEmployee);
        loginPanel.Controls.Add(frameEmployeeId);
        loginPanel.Controls.Add(lblPassword);
        loginPanel.Controls.Add(framePassword);
        loginPanel.Controls.Add(lblError);
        loginPanel.Controls.Add(btnLogin);
        // lblTitle
        lblTitle.AutoEllipsis = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 24.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 47, 44);
        lblTitle.Text = "Đăng nhập";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        lblTitle.Location = new Point(2, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(372, 51);
        lblTitle.TabIndex = 0;
        // lblHint
        lblHint.AutoEllipsis = true;
        lblHint.BackColor = Color.Transparent;
        lblHint.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        lblHint.ForeColor = Color.FromArgb(96, 119, 116);
        lblHint.Text = "Dùng tài khoản nhân viên để vào ca làm việc.";
        lblHint.TextAlign = ContentAlignment.MiddleLeft;
        lblHint.UseMnemonic = false;
        lblHint.Location = new Point(4, 53);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(384, 27);
        lblHint.TabIndex = 1;
        // lblEmployee
        lblEmployee.AutoEllipsis = true;
        lblEmployee.BackColor = Color.Transparent;
        lblEmployee.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblEmployee.ForeColor = Color.FromArgb(23, 47, 44);
        lblEmployee.Text = "Mã nhân viên";
        lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
        lblEmployee.UseMnemonic = false;
        lblEmployee.Location = new Point(4, 109);
        lblEmployee.Name = "lblEmployee";
        lblEmployee.Size = new Size(372, 23);
        lblEmployee.TabIndex = 2;
        // frameEmployeeId
        frameEmployeeId.Fill = Color.White;
        frameEmployeeId.BorderColor = Color.FromArgb(206, 221, 215);
        frameEmployeeId.Radius = 10;
        frameEmployeeId.Glyph = "\uE77B";
        frameEmployeeId.Location = new Point(5, 139);
        frameEmployeeId.Name = "frameEmployeeId";
        frameEmployeeId.Size = new Size(372, 49);
        frameEmployeeId.TabIndex = 3;
        frameEmployeeId.Controls.Add(employeeId);
        // employeeId
        employeeId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        employeeId.AccessibleName = "Mã nhân viên";
        employeeId.BackColor = Color.White;
        employeeId.BorderStyle = BorderStyle.None;
        employeeId.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        employeeId.ForeColor = Color.FromArgb(23, 47, 44);
        employeeId.MaxLength = 20;
        employeeId.PlaceholderText = "Nhập mã nhân viên";
        employeeId.Location = new Point(43, 14);
        employeeId.Name = "employeeId";
        employeeId.Size = new Size(317, 20);
        employeeId.TabIndex = 0;
        // lblPassword
        lblPassword.AutoEllipsis = true;
        lblPassword.BackColor = Color.Transparent;
        lblPassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblPassword.ForeColor = Color.FromArgb(23, 47, 44);
        lblPassword.Text = "Mật khẩu";
        lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        lblPassword.UseMnemonic = false;
        lblPassword.Location = new Point(4, 208);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(372, 23);
        lblPassword.TabIndex = 4;
        // framePassword
        framePassword.Fill = Color.White;
        framePassword.BorderColor = Color.FromArgb(206, 221, 215);
        framePassword.Radius = 10;
        framePassword.Glyph = "\uE72E";
        framePassword.Location = new Point(5, 238);
        framePassword.Name = "framePassword";
        framePassword.Size = new Size(372, 49);
        framePassword.TabIndex = 5;
        framePassword.Controls.Add(password);
        framePassword.Controls.Add(btnEye);
        // password
        password.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        password.AccessibleName = "Mật khẩu";
        password.BackColor = Color.White;
        password.BorderStyle = BorderStyle.None;
        password.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        password.ForeColor = Color.FromArgb(23, 47, 44);
        password.MaxLength = 100;
        password.PlaceholderText = "Nhập mật khẩu";
        password.UseSystemPasswordChar = true;
        password.Location = new Point(43, 14);
        password.Name = "password";
        password.Size = new Size(281, 20);
        password.TabIndex = 0;
        // btnEye
        btnEye.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEye.BackColor = Color.Transparent;
        btnEye.BorderColor = Color.Empty;
        btnEye.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnEye.ForeColor = Color.FromArgb(96, 119, 116);
        btnEye.Glyph = "\uE7B3";
        btnEye.Text = "";
        btnEye.UseVisualStyleBackColor = false;
        btnEye.AccessibleName = "Hiện mật khẩu";
        btnEye.Location = new Point(330, 7);
        btnEye.Name = "btnEye";
        btnEye.Size = new Size(34, 34);
        btnEye.TabIndex = 1;
        // lblError
        lblError.AutoEllipsis = true;
        lblError.BackColor = Color.Transparent;
        lblError.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblError.ForeColor = Color.FromArgb(190, 65, 54);
        lblError.Text = "";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        lblError.UseMnemonic = false;
        lblError.Location = new Point(5, 289);
        lblError.Name = "lblError";
        lblError.Size = new Size(372, 30);
        lblError.TabIndex = 6;
        // btnLogin
        btnLogin.BackColor = Color.FromArgb(8, 119, 95);
        btnLogin.BorderColor = Color.Empty;
        btnLogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        btnLogin.ForeColor = Color.White;
        btnLogin.Glyph = "\uE8FB";
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Location = new Point(5, 323);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(372, 49);
        btnLogin.TabIndex = 7;
        // LoginForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(1010, 624);
        Name = "LoginForm";
        Text = "DiceHub   •   Đăng nhập";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AcceptButton = btnLogin;
        Controls.Add(cover);
        Controls.Add(loginPanel);
        btnLogin.Click += Login_Click;
        btnEye.Click += TogglePassword_Click;
        employeeId.TextChanged += ClearError;
        password.TextChanged += ClearError;
        framePassword.ResumeLayout(false);
        framePassword.PerformLayout();
        frameEmployeeId.ResumeLayout(false);
        frameEmployeeId.PerformLayout();
        loginPanel.ResumeLayout(false);
        cover.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private CoverPanel cover;
    private CafeArt brand;
    private CafeArt illustration;
    private Label lblCafe;
    private Label lblDescription;
    private Panel loginPanel;
    private Label lblTitle;
    private Label lblHint;
    private Label lblEmployee;
    private Surface frameEmployeeId;
    private TextBox employeeId;
    private Label lblPassword;
    private Surface framePassword;
    private TextBox password;
    private ActionButton btnEye;
    private Label lblError;
    private ActionButton btnLogin;
}
