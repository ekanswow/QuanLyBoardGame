namespace GUI;

partial class MainForm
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
        nav = new Panel();
        brand = new CafeArt();
        lblHomeGroup = new Label();
        btnHome = new ActionButton();
        btnRentals = new ActionButton();
        btnMembers = new ActionButton();
        lblGamesGroup = new Label();
        btnGames = new ActionButton();
        btnBoxes = new ActionButton();
        btnCategories = new ActionButton();
        btnImports = new ActionButton();
        lblTopGroup = new Label();
        btnTop = new ActionButton();
        btnOverdue = new ActionButton();
        lblSession = new Label();
        account = new Panel();
        avatar = new Surface();
        lblInitials = new Label();
        lblStaff = new Label();
        lblStaffId = new Label();
        btnLogout = new ActionButton();
        toast = new Label();
        content = new Panel();
        dashboard = new DashboardView();
        nav.SuspendLayout();
        account.SuspendLayout();
        avatar.SuspendLayout();
        content.SuspendLayout();
        SuspendLayout();
        //
        // nav
        //
        nav.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        nav.BackColor = Color.FromArgb(16, 60, 54);
        nav.Controls.Add(brand);
        nav.Controls.Add(lblHomeGroup);
        nav.Controls.Add(btnHome);
        nav.Controls.Add(btnRentals);
        nav.Controls.Add(btnMembers);
        nav.Controls.Add(lblGamesGroup);
        nav.Controls.Add(btnGames);
        nav.Controls.Add(btnBoxes);
        nav.Controls.Add(btnCategories);
        nav.Controls.Add(btnImports);
        nav.Controls.Add(lblTopGroup);
        nav.Controls.Add(btnTop);
        nav.Controls.Add(btnOverdue);
        nav.Controls.Add(lblSession);
        nav.Controls.Add(account);
        nav.Location = new Point(0, 0);
        nav.Name = "nav";
        nav.Size = new Size(220, 840);
        nav.TabIndex = 0;
        //
        // brand
        //
        brand.BackColor = Color.Transparent;
        brand.Location = new Point(22, 21);
        brand.Name = "brand";
        brand.Size = new Size(178, 50);
        brand.TabIndex = 0;
        brand.TabStop = false;
        //
        // lblHomeGroup
        //
        lblHomeGroup.AutoEllipsis = true;
        lblHomeGroup.BackColor = Color.Transparent;
        lblHomeGroup.Font = new Font("Segoe UI Semibold", 8.25F);
        lblHomeGroup.ForeColor = Color.FromArgb(145, 185, 172);
        lblHomeGroup.Location = new Point(27, 99);
        lblHomeGroup.Name = "lblHomeGroup";
        lblHomeGroup.Size = new Size(172, 22);
        lblHomeGroup.TabIndex = 1;
        lblHomeGroup.Text = "TẠI QUẦY";
        lblHomeGroup.TextAlign = ContentAlignment.MiddleLeft;
        lblHomeGroup.UseMnemonic = false;
        //
        // btnHome
        //
        btnHome.BackColor = Color.FromArgb(187, 244, 207);
        btnHome.FlatStyle = FlatStyle.Flat;
        btnHome.Font = new Font("Segoe UI Semibold", 10.5F);
        btnHome.ForeColor = Color.FromArgb(16, 56, 49);
        btnHome.Glyph = "";
        btnHome.GlyphSize = 17;
        btnHome.LeftAligned = true;
        btnHome.Location = new Point(13, 129);
        btnHome.Name = "btnHome";
        btnHome.Size = new Size(194, 44);
        btnHome.TabIndex = 2;
        btnHome.Text = "Tổng quan";
        btnHome.UseVisualStyleBackColor = false;
        //
        // btnRentals
        //
        btnRentals.BackColor = Color.Transparent;
        btnRentals.FlatStyle = FlatStyle.Flat;
        btnRentals.Font = new Font("Segoe UI Semibold", 10.5F);
        btnRentals.ForeColor = Color.FromArgb(223, 239, 233);
        btnRentals.Glyph = "";
        btnRentals.GlyphSize = 17;
        btnRentals.LeftAligned = true;
        btnRentals.Location = new Point(13, 176);
        btnRentals.Name = "btnRentals";
        btnRentals.Size = new Size(194, 44);
        btnRentals.TabIndex = 3;
        btnRentals.Text = "Thuê & trả game";
        btnRentals.UseVisualStyleBackColor = false;
        //
        // btnMembers
        //
        btnMembers.BackColor = Color.Transparent;
        btnMembers.FlatStyle = FlatStyle.Flat;
        btnMembers.Font = new Font("Segoe UI Semibold", 10.5F);
        btnMembers.ForeColor = Color.FromArgb(223, 239, 233);
        btnMembers.Glyph = "";
        btnMembers.GlyphSize = 17;
        btnMembers.LeftAligned = true;
        btnMembers.Location = new Point(13, 223);
        btnMembers.Name = "btnMembers";
        btnMembers.Size = new Size(194, 44);
        btnMembers.TabIndex = 4;
        btnMembers.Text = "Hội viên";
        btnMembers.UseVisualStyleBackColor = false;
        //
        // lblGamesGroup
        //
        lblGamesGroup.AutoEllipsis = true;
        lblGamesGroup.BackColor = Color.Transparent;
        lblGamesGroup.Font = new Font("Segoe UI Semibold", 8.25F);
        lblGamesGroup.ForeColor = Color.FromArgb(145, 185, 172);
        lblGamesGroup.Location = new Point(27, 287);
        lblGamesGroup.Name = "lblGamesGroup";
        lblGamesGroup.Size = new Size(172, 22);
        lblGamesGroup.TabIndex = 5;
        lblGamesGroup.Text = "QUẢN LÝ KHO";
        lblGamesGroup.TextAlign = ContentAlignment.MiddleLeft;
        lblGamesGroup.UseMnemonic = false;
        //
        // btnGames
        //
        btnGames.BackColor = Color.Transparent;
        btnGames.FlatStyle = FlatStyle.Flat;
        btnGames.Font = new Font("Segoe UI Semibold", 10.5F);
        btnGames.ForeColor = Color.FromArgb(223, 239, 233);
        btnGames.Glyph = "";
        btnGames.GlyphSize = 17;
        btnGames.LeftAligned = true;
        btnGames.Location = new Point(13, 317);
        btnGames.Name = "btnGames";
        btnGames.Size = new Size(194, 44);
        btnGames.TabIndex = 6;
        btnGames.Text = "Tựa game";
        btnGames.UseVisualStyleBackColor = false;
        //
        // btnBoxes
        //
        btnBoxes.BackColor = Color.Transparent;
        btnBoxes.FlatStyle = FlatStyle.Flat;
        btnBoxes.Font = new Font("Segoe UI Semibold", 10.5F);
        btnBoxes.ForeColor = Color.FromArgb(223, 239, 233);
        btnBoxes.Glyph = "";
        btnBoxes.GlyphSize = 17;
        btnBoxes.LeftAligned = true;
        btnBoxes.Location = new Point(13, 364);
        btnBoxes.Name = "btnBoxes";
        btnBoxes.Size = new Size(194, 44);
        btnBoxes.TabIndex = 7;
        btnBoxes.Text = "Hộp game";
        btnBoxes.UseVisualStyleBackColor = false;
        //
        // btnCategories
        //
        btnCategories.BackColor = Color.Transparent;
        btnCategories.FlatStyle = FlatStyle.Flat;
        btnCategories.Font = new Font("Segoe UI Semibold", 10.5F);
        btnCategories.ForeColor = Color.FromArgb(223, 239, 233);
        btnCategories.Glyph = "";
        btnCategories.GlyphSize = 17;
        btnCategories.LeftAligned = true;
        btnCategories.Location = new Point(13, 411);
        btnCategories.Name = "btnCategories";
        btnCategories.Size = new Size(194, 44);
        btnCategories.TabIndex = 8;
        btnCategories.Text = "Thể loại";
        btnCategories.UseVisualStyleBackColor = false;
        //
        // btnImports
        //
        btnImports.BackColor = Color.Transparent;
        btnImports.FlatStyle = FlatStyle.Flat;
        btnImports.Font = new Font("Segoe UI Semibold", 10.5F);
        btnImports.ForeColor = Color.FromArgb(223, 239, 233);
        btnImports.Glyph = "";
        btnImports.GlyphSize = 17;
        btnImports.LeftAligned = true;
        btnImports.Location = new Point(13, 458);
        btnImports.Name = "btnImports";
        btnImports.Size = new Size(194, 44);
        btnImports.TabIndex = 9;
        btnImports.Text = "Phiếu nhập";
        btnImports.UseVisualStyleBackColor = false;
        //
        // lblTopGroup
        //
        lblTopGroup.AutoEllipsis = true;
        lblTopGroup.BackColor = Color.Transparent;
        lblTopGroup.Font = new Font("Segoe UI Semibold", 8.25F);
        lblTopGroup.ForeColor = Color.FromArgb(145, 185, 172);
        lblTopGroup.Location = new Point(27, 522);
        lblTopGroup.Name = "lblTopGroup";
        lblTopGroup.Size = new Size(172, 22);
        lblTopGroup.TabIndex = 10;
        lblTopGroup.Text = "BÁO CÁO";
        lblTopGroup.TextAlign = ContentAlignment.MiddleLeft;
        lblTopGroup.UseMnemonic = false;
        //
        // btnTop
        //
        btnTop.BackColor = Color.Transparent;
        btnTop.FlatStyle = FlatStyle.Flat;
        btnTop.Font = new Font("Segoe UI Semibold", 10.5F);
        btnTop.ForeColor = Color.FromArgb(223, 239, 233);
        btnTop.Glyph = "";
        btnTop.GlyphSize = 17;
        btnTop.LeftAligned = true;
        btnTop.Location = new Point(13, 552);
        btnTop.Name = "btnTop";
        btnTop.Size = new Size(194, 44);
        btnTop.TabIndex = 11;
        btnTop.Text = "Thống kê thuê";
        btnTop.UseVisualStyleBackColor = false;
        //
        // btnOverdue
        //
        btnOverdue.BackColor = Color.Transparent;
        btnOverdue.FlatStyle = FlatStyle.Flat;
        btnOverdue.Font = new Font("Segoe UI Semibold", 10.5F);
        btnOverdue.ForeColor = Color.FromArgb(223, 239, 233);
        btnOverdue.Glyph = "";
        btnOverdue.GlyphSize = 17;
        btnOverdue.LeftAligned = true;
        btnOverdue.Location = new Point(13, 599);
        btnOverdue.Name = "btnOverdue";
        btnOverdue.Size = new Size(194, 44);
        btnOverdue.TabIndex = 12;
        btnOverdue.Text = "Quá hạn";
        btnOverdue.UseVisualStyleBackColor = false;
        //
        // lblSession
        //
        lblSession.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSession.AutoEllipsis = true;
        lblSession.BackColor = Color.Transparent;
        lblSession.Font = new Font("Segoe UI", 9F);
        lblSession.ForeColor = Color.FromArgb(173, 208, 193);
        lblSession.Location = new Point(24, 721);
        lblSession.Name = "lblSession";
        lblSession.Size = new Size(188, 25);
        lblSession.TabIndex = 13;
        lblSession.Text = "Dữ liệu mẫu trong phiên";
        lblSession.TextAlign = ContentAlignment.MiddleLeft;
        lblSession.UseMnemonic = false;
        //
        // account
        //
        account.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        account.BackColor = Color.FromArgb(10, 50, 45);
        account.Controls.Add(avatar);
        account.Controls.Add(lblStaff);
        account.Controls.Add(lblStaffId);
        account.Controls.Add(btnLogout);
        account.Location = new Point(0, 762);
        account.Name = "account";
        account.Size = new Size(220, 78);
        account.TabIndex = 14;
        //
        // avatar
        //
        avatar.BackColor = Color.Transparent;
        avatar.BorderColor = Color.Empty;
        avatar.Controls.Add(lblInitials);
        avatar.Fill = Color.FromArgb(255, 206, 105);
        avatar.Location = new Point(15, 20);
        avatar.Margin = new Padding(0);
        avatar.Name = "avatar";
        avatar.Radius = 19;
        avatar.Size = new Size(38, 38);
        avatar.TabIndex = 0;
        //
        // lblInitials
        //
        lblInitials.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblInitials.AutoEllipsis = true;
        lblInitials.BackColor = Color.Transparent;
        lblInitials.Font = new Font("Segoe UI Semibold", 10.5F);
        lblInitials.ForeColor = Color.FromArgb(16, 56, 49);
        lblInitials.Location = new Point(1, 1);
        lblInitials.Name = "lblInitials";
        lblInitials.Size = new Size(36, 36);
        lblInitials.TabIndex = 0;
        lblInitials.Text = "NH";
        lblInitials.TextAlign = ContentAlignment.MiddleCenter;
        lblInitials.UseMnemonic = false;
        //
        // lblStaff
        //
        lblStaff.AutoEllipsis = true;
        lblStaff.BackColor = Color.Transparent;
        lblStaff.Font = new Font("Segoe UI Semibold", 9F);
        lblStaff.ForeColor = Color.White;
        lblStaff.Location = new Point(59, 16);
        lblStaff.Name = "lblStaff";
        lblStaff.Size = new Size(125, 24);
        lblStaff.TabIndex = 1;
        lblStaff.Text = "Nguyễn Thái Hoàng";
        lblStaff.TextAlign = ContentAlignment.MiddleLeft;
        lblStaff.UseMnemonic = false;
        //
        // lblStaffId
        //
        lblStaffId.AutoEllipsis = true;
        lblStaffId.BackColor = Color.Transparent;
        lblStaffId.Font = new Font("Segoe UI", 9F);
        lblStaffId.ForeColor = Color.FromArgb(173, 208, 193);
        lblStaffId.Location = new Point(60, 39);
        lblStaffId.Name = "lblStaffId";
        lblStaffId.Size = new Size(117, 21);
        lblStaffId.TabIndex = 2;
        lblStaffId.Text = "NV01";
        lblStaffId.TextAlign = ContentAlignment.MiddleLeft;
        lblStaffId.UseMnemonic = false;
        //
        // btnLogout
        //
        btnLogout.AccessibleName = "Đăng xuất";
        btnLogout.BackColor = Color.Transparent;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI Semibold", 10.5F);
        btnLogout.ForeColor = Color.White;
        btnLogout.Glyph = "";
        btnLogout.Location = new Point(184, 21);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(34, 36);
        btnLogout.TabIndex = 3;
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += Logout_Click;
        //
        // toast
        //
        toast.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        toast.AutoEllipsis = true;
        toast.BackColor = Color.FromArgb(221, 246, 233);
        toast.Font = new Font("Segoe UI Semibold", 9.75F);
        toast.ForeColor = Color.FromArgb(8, 119, 95);
        toast.Location = new Point(772, 17);
        toast.Name = "toast";
        toast.Size = new Size(355, 42);
        toast.TabIndex = 1;
        toast.TextAlign = ContentAlignment.MiddleCenter;
        toast.UseMnemonic = false;
        toast.Visible = false;
        toast.Click += toast_Click;
        //
        // content
        //
        content.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        content.BackColor = Color.FromArgb(244, 247, 245);
        content.Controls.Add(dashboard);
        content.Location = new Point(248, 0);
        content.Name = "content";
        content.Size = new Size(1074, 818);
        content.TabIndex = 2;
        //
        // dashboard
        //
        dashboard.BackColor = Color.FromArgb(244, 247, 245);
        dashboard.Dock = DockStyle.Fill;
        dashboard.Font = new Font("Segoe UI", 10.5F);
        dashboard.Location = new Point(0, 0);
        dashboard.Name = "dashboard";
        dashboard.Size = new Size(1074, 818);
        dashboard.TabIndex = 0;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 245);
        ClientSize = new Size(1350, 840);
        Controls.Add(nav);
        Controls.Add(toast);
        Controls.Add(content);
        Font = new Font("Segoe UI", 10.5F);
        MinimumSize = new Size(980, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DiceHub   •   Quản lý Board Game Café";
        nav.ResumeLayout(false);
        account.ResumeLayout(false);
        avatar.ResumeLayout(false);
        content.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel nav;
    private CafeArt brand;
    private Label lblHomeGroup;
    private ActionButton btnHome;
    private ActionButton btnRentals;
    private ActionButton btnMembers;
    private Label lblGamesGroup;
    private ActionButton btnGames;
    private ActionButton btnBoxes;
    private ActionButton btnCategories;
    private ActionButton btnImports;
    private Label lblTopGroup;
    private ActionButton btnTop;
    private ActionButton btnOverdue;
    private Label lblSession;
    private Panel account;
    private Surface avatar;
    private Label lblInitials;
    private Label lblStaff;
    private Label lblStaffId;
    private ActionButton btnLogout;
    private Label toast;
    private Panel content;
    private DashboardView dashboard;
}
