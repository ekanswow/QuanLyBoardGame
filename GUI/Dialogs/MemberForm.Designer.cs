namespace GUI;

partial class MemberForm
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
        emblem = new Surface();
        lblGlyph = new Label();
        lblTitle = new Label();
        lblDescription = new Label();
        fields = new Panel();
        lblError = new Label();
        btnCancel = new ActionButton();
        btnConfirm = new ActionButton();
        lblMemberId = new Label();
        frameMemberId = new Surface();
        memberId = new TextBox();
        lblTier = new Label();
        frameTier = new Surface();
        tier = new ComboBox();
        lblFullName = new Label();
        frameFullName = new Surface();
        fullName = new TextBox();
        lblPhone = new Label();
        framePhone = new Surface();
        phone = new TextBox();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        frameMemberId.SuspendLayout();
        frameTier.SuspendLayout();
        frameFullName.SuspendLayout();
        framePhone.SuspendLayout();
        SuspendLayout();
        // emblem
        emblem.Fill = Color.FromArgb(221, 246, 233);
        emblem.BorderColor = Color.Empty;
        emblem.Radius = 13;
        emblem.Location = new Point(28, 23);
        emblem.Name = "emblem";
        emblem.Size = new Size(48, 48);
        emblem.TabIndex = 0;
        emblem.Controls.Add(lblGlyph);
        // lblGlyph
        lblGlyph.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblGlyph.AutoEllipsis = true;
        lblGlyph.BackColor = Color.Transparent;
        lblGlyph.Font = new Font("Segoe MDL2 Assets", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblGlyph.ForeColor = Color.FromArgb(8, 119, 95);
        lblGlyph.Text = "\uE77B";
        lblGlyph.TextAlign = ContentAlignment.MiddleCenter;
        lblGlyph.UseMnemonic = false;
        lblGlyph.Location = new Point(0, 0);
        lblGlyph.Name = "lblGlyph";
        lblGlyph.Size = new Size(48, 48);
        lblGlyph.TabIndex = 0;
        // lblTitle
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoEllipsis = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 47, 44);
        lblTitle.Text = "Thêm hội viên";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        lblTitle.Location = new Point(88, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(410, 31);
        lblTitle.TabIndex = 1;
        // lblDescription
        lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDescription.AutoEllipsis = true;
        lblDescription.BackColor = Color.Transparent;
        lblDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblDescription.ForeColor = Color.FromArgb(96, 119, 116);
        lblDescription.Text = "Thông tin trên thẻ dùng để lập phiếu thuê.";
        lblDescription.TextAlign = ContentAlignment.MiddleLeft;
        lblDescription.UseMnemonic = false;
        lblDescription.Location = new Point(89, 48);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(411, 26);
        lblDescription.TabIndex = 2;
        // fields
        fields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        fields.AutoScroll = true;
        fields.BackColor = Color.White;
        fields.Location = new Point(0, 94);
        fields.Name = "fields";
        fields.Size = new Size(514, 246);
        fields.TabIndex = 3;
        fields.Controls.Add(lblMemberId);
        fields.Controls.Add(frameMemberId);
        fields.Controls.Add(lblTier);
        fields.Controls.Add(frameTier);
        fields.Controls.Add(lblFullName);
        fields.Controls.Add(frameFullName);
        fields.Controls.Add(lblPhone);
        fields.Controls.Add(framePhone);
        // lblError
        lblError.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblError.AutoEllipsis = true;
        lblError.BackColor = Color.Transparent;
        lblError.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblError.ForeColor = Color.FromArgb(190, 65, 54);
        lblError.Text = "";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        lblError.UseMnemonic = false;
        lblError.Location = new Point(28, 340);
        lblError.Name = "lblError";
        lblError.Size = new Size(458, 46);
        lblError.TabIndex = 4;
        // btnCancel
        btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        btnCancel.BackColor = Color.White;
        btnCancel.BorderColor = Color.FromArgb(223, 232, 228);
        btnCancel.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnCancel.ForeColor = Color.FromArgb(23, 47, 44);
        btnCancel.Glyph = "";
        btnCancel.Text = "Hủy";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Location = new Point(203, 394);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 41);
        btnCancel.TabIndex = 5;
        btnCancel.DialogResult = DialogResult.Cancel;
        // btnConfirm
        btnConfirm.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        btnConfirm.BackColor = Color.FromArgb(8, 119, 95);
        btnConfirm.BorderColor = Color.Empty;
        btnConfirm.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Glyph = "";
        btnConfirm.Text = "Lưu hội viên";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Location = new Point(315, 394);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(171, 41);
        btnConfirm.TabIndex = 6;
        // lblMemberId
        lblMemberId.AutoEllipsis = true;
        lblMemberId.BackColor = Color.Transparent;
        lblMemberId.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblMemberId.ForeColor = Color.FromArgb(23, 47, 44);
        lblMemberId.Text = "Mã thẻ";
        lblMemberId.TextAlign = ContentAlignment.MiddleLeft;
        lblMemberId.UseMnemonic = false;
        lblMemberId.Location = new Point(27, 0);
        lblMemberId.Name = "lblMemberId";
        lblMemberId.Size = new Size(223, 23);
        lblMemberId.TabIndex = 0;
        // frameMemberId
        frameMemberId.Fill = Color.White;
        frameMemberId.BorderColor = Color.FromArgb(206, 221, 215);
        frameMemberId.Radius = 10;
        frameMemberId.Location = new Point(28, 27);
        frameMemberId.Name = "frameMemberId";
        frameMemberId.Size = new Size(221, 42);
        frameMemberId.TabIndex = 1;
        frameMemberId.Controls.Add(memberId);
        // memberId
        memberId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        memberId.AccessibleName = "Mã thẻ";
        memberId.BackColor = Color.White;
        memberId.BorderStyle = BorderStyle.None;
        memberId.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        memberId.ForeColor = Color.FromArgb(23, 47, 44);
        memberId.MaxLength = 20;
        memberId.Location = new Point(13, 11);
        memberId.Name = "memberId";
        memberId.Size = new Size(196, 20);
        memberId.TabIndex = 0;
        // lblTier
        lblTier.AutoEllipsis = true;
        lblTier.BackColor = Color.Transparent;
        lblTier.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTier.ForeColor = Color.FromArgb(23, 47, 44);
        lblTier.Text = "Hạng thẻ";
        lblTier.TextAlign = ContentAlignment.MiddleLeft;
        lblTier.UseMnemonic = false;
        lblTier.Location = new Point(264, 0);
        lblTier.Name = "lblTier";
        lblTier.Size = new Size(223, 23);
        lblTier.TabIndex = 2;
        // frameTier
        frameTier.Fill = Color.White;
        frameTier.BorderColor = Color.FromArgb(206, 221, 215);
        frameTier.Radius = 10;
        frameTier.Location = new Point(265, 27);
        frameTier.Name = "frameTier";
        frameTier.Size = new Size(221, 42);
        frameTier.TabIndex = 3;
        frameTier.Controls.Add(tier);
        // tier
        tier.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tier.AccessibleName = "Hạng thẻ";
        tier.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        tier.AutoCompleteSource = AutoCompleteSource.ListItems;
        tier.DropDownStyle = ComboBoxStyle.DropDownList;
        tier.FlatStyle = FlatStyle.Flat;
        tier.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        tier.ForeColor = Color.FromArgb(23, 47, 44);
        tier.FormattingEnabled = true;
        tier.MaxDropDownItems = 12;
        tier.Location = new Point(10, 9);
        tier.Name = "tier";
        tier.Size = new Size(203, 24);
        tier.TabIndex = 0;
        // lblFullName
        lblFullName.AutoEllipsis = true;
        lblFullName.BackColor = Color.Transparent;
        lblFullName.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblFullName.ForeColor = Color.FromArgb(23, 47, 44);
        lblFullName.Text = "Họ và tên";
        lblFullName.TextAlign = ContentAlignment.MiddleLeft;
        lblFullName.UseMnemonic = false;
        lblFullName.Location = new Point(27, 82);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(460, 23);
        lblFullName.TabIndex = 4;
        // frameFullName
        frameFullName.Fill = Color.White;
        frameFullName.BorderColor = Color.FromArgb(206, 221, 215);
        frameFullName.Radius = 10;
        frameFullName.Location = new Point(28, 109);
        frameFullName.Name = "frameFullName";
        frameFullName.Size = new Size(458, 42);
        frameFullName.TabIndex = 5;
        frameFullName.Controls.Add(fullName);
        // fullName
        fullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fullName.AccessibleName = "Họ và tên";
        fullName.BackColor = Color.White;
        fullName.BorderStyle = BorderStyle.None;
        fullName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        fullName.ForeColor = Color.FromArgb(23, 47, 44);
        fullName.MaxLength = 100;
        fullName.Location = new Point(13, 11);
        fullName.Name = "fullName";
        fullName.Size = new Size(433, 20);
        fullName.TabIndex = 0;
        // lblPhone
        lblPhone.AutoEllipsis = true;
        lblPhone.BackColor = Color.Transparent;
        lblPhone.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblPhone.ForeColor = Color.FromArgb(23, 47, 44);
        lblPhone.Text = "Số điện thoại";
        lblPhone.TextAlign = ContentAlignment.MiddleLeft;
        lblPhone.UseMnemonic = false;
        lblPhone.Location = new Point(27, 164);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(460, 23);
        lblPhone.TabIndex = 6;
        // framePhone
        framePhone.Fill = Color.White;
        framePhone.BorderColor = Color.FromArgb(206, 221, 215);
        framePhone.Radius = 10;
        framePhone.Location = new Point(28, 191);
        framePhone.Name = "framePhone";
        framePhone.Size = new Size(458, 42);
        framePhone.TabIndex = 7;
        framePhone.Controls.Add(phone);
        // phone
        phone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        phone.AccessibleName = "Số điện thoại";
        phone.BackColor = Color.White;
        phone.BorderStyle = BorderStyle.None;
        phone.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        phone.ForeColor = Color.FromArgb(23, 47, 44);
        phone.MaxLength = 15;
        phone.Location = new Point(13, 11);
        phone.Name = "phone";
        phone.Size = new Size(433, 20);
        phone.TabIndex = 0;
        // MemberForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 460);
        Name = "MemberForm";
        Text = "Thêm hội viên";
        StartPosition = FormStartPosition.CenterParent;
        AcceptButton = btnConfirm;
        CancelButton = btnCancel;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        Controls.Add(emblem);
        Controls.Add(lblTitle);
        Controls.Add(lblDescription);
        Controls.Add(fields);
        Controls.Add(lblError);
        Controls.Add(btnCancel);
        Controls.Add(btnConfirm);
        framePhone.ResumeLayout(false);
        framePhone.PerformLayout();
        frameFullName.ResumeLayout(false);
        frameFullName.PerformLayout();
        frameTier.ResumeLayout(false);
        frameMemberId.ResumeLayout(false);
        frameMemberId.PerformLayout();
        fields.ResumeLayout(false);
        emblem.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Surface emblem;
    private Label lblGlyph;
    private Label lblTitle;
    private Label lblDescription;
    private Panel fields;
    private Label lblError;
    private ActionButton btnCancel;
    private ActionButton btnConfirm;
    private Label lblMemberId;
    private Surface frameMemberId;
    private TextBox memberId;
    private Label lblTier;
    private Surface frameTier;
    private ComboBox tier;
    private Label lblFullName;
    private Surface frameFullName;
    private TextBox fullName;
    private Label lblPhone;
    private Surface framePhone;
    private TextBox phone;
}
