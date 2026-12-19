namespace GUI;

partial class ReturnForm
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
        lblBoxPanel = new Surface();
        lblBox = new Label();
        lblMember = new Label();
        frameMember = new Surface();
        member = new TextBox();
        lblRentedOn = new Label();
        frameRentedOn = new Surface();
        rentedOn = new TextBox();
        lblDue = new Label();
        frameDue = new Surface();
        due = new TextBox();
        lblStatus = new Label();
        frameStatus = new Surface();
        status = new ComboBox();
        lblDatePanel = new Surface();
        lblDate = new Label();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        lblBoxPanel.SuspendLayout();
        frameMember.SuspendLayout();
        frameRentedOn.SuspendLayout();
        frameDue.SuspendLayout();
        frameStatus.SuspendLayout();
        lblDatePanel.SuspendLayout();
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
        lblGlyph.Text = "\uE8AB";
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
        lblTitle.Text = "Phiếu thuê";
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
        lblDescription.Text = "Đang thuê";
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
        fields.Size = new Size(514, 368);
        fields.TabIndex = 3;
        fields.Controls.Add(lblBoxPanel);
        fields.Controls.Add(lblMember);
        fields.Controls.Add(frameMember);
        fields.Controls.Add(lblRentedOn);
        fields.Controls.Add(frameRentedOn);
        fields.Controls.Add(lblDue);
        fields.Controls.Add(frameDue);
        fields.Controls.Add(lblStatus);
        fields.Controls.Add(frameStatus);
        fields.Controls.Add(lblDatePanel);
        // lblError
        lblError.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblError.AutoEllipsis = true;
        lblError.BackColor = Color.Transparent;
        lblError.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblError.ForeColor = Color.FromArgb(190, 65, 54);
        lblError.Text = "";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        lblError.UseMnemonic = false;
        lblError.Location = new Point(28, 462);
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
        btnCancel.Location = new Point(203, 516);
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
        btnConfirm.Text = "Xác nhận trả";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Location = new Point(315, 516);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(171, 41);
        btnConfirm.TabIndex = 6;
        // lblBoxPanel
        lblBoxPanel.Fill = Color.FromArgb(244, 247, 245);
        lblBoxPanel.BorderColor = Color.Empty;
        lblBoxPanel.Radius = 11;
        lblBoxPanel.Location = new Point(28, 0);
        lblBoxPanel.Name = "lblBoxPanel";
        lblBoxPanel.Size = new Size(458, 51);
        lblBoxPanel.TabIndex = 0;
        lblBoxPanel.Controls.Add(lblBox);
        // lblBox
        lblBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblBox.AutoEllipsis = true;
        lblBox.BackColor = Color.Transparent;
        lblBox.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblBox.ForeColor = Color.FromArgb(23, 47, 44);
        lblBox.Text = "Tựa game và mã hộp";
        lblBox.TextAlign = ContentAlignment.MiddleLeft;
        lblBox.UseMnemonic = false;
        lblBox.Location = new Point(13, 2);
        lblBox.Name = "lblBox";
        lblBox.Size = new Size(432, 47);
        lblBox.TabIndex = 0;
        // lblMember
        lblMember.AutoEllipsis = true;
        lblMember.BackColor = Color.Transparent;
        lblMember.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblMember.ForeColor = Color.FromArgb(23, 47, 44);
        lblMember.Text = "Hội viên";
        lblMember.TextAlign = ContentAlignment.MiddleLeft;
        lblMember.UseMnemonic = false;
        lblMember.Location = new Point(27, 61);
        lblMember.Name = "lblMember";
        lblMember.Size = new Size(460, 23);
        lblMember.TabIndex = 1;
        // frameMember
        frameMember.Fill = Color.FromArgb(244, 247, 245);
        frameMember.BorderColor = Color.FromArgb(206, 221, 215);
        frameMember.Radius = 10;
        frameMember.Location = new Point(28, 88);
        frameMember.Name = "frameMember";
        frameMember.Size = new Size(458, 42);
        frameMember.TabIndex = 2;
        frameMember.Controls.Add(member);
        // member
        member.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        member.AccessibleName = "Hội viên";
        member.BackColor = Color.FromArgb(244, 247, 245);
        member.BorderStyle = BorderStyle.None;
        member.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        member.ForeColor = Color.FromArgb(96, 119, 116);
        member.MaxLength = 200;
        member.ReadOnly = true;
        member.TabStop = false;
        member.Location = new Point(13, 11);
        member.Name = "member";
        member.Size = new Size(433, 20);
        member.TabIndex = 0;
        // lblRentedOn
        lblRentedOn.AutoEllipsis = true;
        lblRentedOn.BackColor = Color.Transparent;
        lblRentedOn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblRentedOn.ForeColor = Color.FromArgb(23, 47, 44);
        lblRentedOn.Text = "Ngày thuê";
        lblRentedOn.TextAlign = ContentAlignment.MiddleLeft;
        lblRentedOn.UseMnemonic = false;
        lblRentedOn.Location = new Point(27, 143);
        lblRentedOn.Name = "lblRentedOn";
        lblRentedOn.Size = new Size(223, 23);
        lblRentedOn.TabIndex = 3;
        // frameRentedOn
        frameRentedOn.Fill = Color.FromArgb(244, 247, 245);
        frameRentedOn.BorderColor = Color.FromArgb(206, 221, 215);
        frameRentedOn.Radius = 10;
        frameRentedOn.Location = new Point(28, 170);
        frameRentedOn.Name = "frameRentedOn";
        frameRentedOn.Size = new Size(221, 42);
        frameRentedOn.TabIndex = 4;
        frameRentedOn.Controls.Add(rentedOn);
        // rentedOn
        rentedOn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        rentedOn.AccessibleName = "Ngày thuê";
        rentedOn.BackColor = Color.FromArgb(244, 247, 245);
        rentedOn.BorderStyle = BorderStyle.None;
        rentedOn.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        rentedOn.ForeColor = Color.FromArgb(96, 119, 116);
        rentedOn.MaxLength = 10;
        rentedOn.ReadOnly = true;
        rentedOn.TabStop = false;
        rentedOn.Location = new Point(13, 11);
        rentedOn.Name = "rentedOn";
        rentedOn.Size = new Size(196, 20);
        rentedOn.TabIndex = 0;
        // lblDue
        lblDue.AutoEllipsis = true;
        lblDue.BackColor = Color.Transparent;
        lblDue.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblDue.ForeColor = Color.FromArgb(23, 47, 44);
        lblDue.Text = "Hạn trả";
        lblDue.TextAlign = ContentAlignment.MiddleLeft;
        lblDue.UseMnemonic = false;
        lblDue.Location = new Point(264, 143);
        lblDue.Name = "lblDue";
        lblDue.Size = new Size(223, 23);
        lblDue.TabIndex = 5;
        // frameDue
        frameDue.Fill = Color.FromArgb(244, 247, 245);
        frameDue.BorderColor = Color.FromArgb(206, 221, 215);
        frameDue.Radius = 10;
        frameDue.Location = new Point(265, 170);
        frameDue.Name = "frameDue";
        frameDue.Size = new Size(221, 42);
        frameDue.TabIndex = 6;
        frameDue.Controls.Add(due);
        // due
        due.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        due.AccessibleName = "Hạn trả";
        due.BackColor = Color.FromArgb(244, 247, 245);
        due.BorderStyle = BorderStyle.None;
        due.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        due.ForeColor = Color.FromArgb(96, 119, 116);
        due.MaxLength = 10;
        due.ReadOnly = true;
        due.TabStop = false;
        due.Location = new Point(13, 11);
        due.Name = "due";
        due.Size = new Size(196, 20);
        due.TabIndex = 0;
        // lblStatus
        lblStatus.AutoEllipsis = true;
        lblStatus.BackColor = Color.Transparent;
        lblStatus.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblStatus.ForeColor = Color.FromArgb(23, 47, 44);
        lblStatus.Text = "Tình trạng sau khi kiểm tra quân bài và phụ kiện";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.UseMnemonic = false;
        lblStatus.Location = new Point(27, 225);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(460, 23);
        lblStatus.TabIndex = 7;
        // frameStatus
        frameStatus.Fill = Color.White;
        frameStatus.BorderColor = Color.FromArgb(206, 221, 215);
        frameStatus.Radius = 10;
        frameStatus.Location = new Point(28, 252);
        frameStatus.Name = "frameStatus";
        frameStatus.Size = new Size(458, 42);
        frameStatus.TabIndex = 8;
        frameStatus.Controls.Add(status);
        // status
        status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        status.AccessibleName = "Tình trạng sau khi kiểm tra quân bài và phụ kiện";
        status.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        status.AutoCompleteSource = AutoCompleteSource.ListItems;
        status.DropDownStyle = ComboBoxStyle.DropDownList;
        status.FlatStyle = FlatStyle.Flat;
        status.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        status.ForeColor = Color.FromArgb(23, 47, 44);
        status.FormattingEnabled = true;
        status.MaxDropDownItems = 12;
        status.Location = new Point(10, 9);
        status.Name = "status";
        status.Size = new Size(440, 24);
        status.TabIndex = 0;
        // lblDatePanel
        lblDatePanel.Fill = Color.FromArgb(244, 247, 245);
        lblDatePanel.BorderColor = Color.Empty;
        lblDatePanel.Radius = 11;
        lblDatePanel.Location = new Point(28, 307);
        lblDatePanel.Name = "lblDatePanel";
        lblDatePanel.Size = new Size(458, 51);
        lblDatePanel.TabIndex = 9;
        lblDatePanel.Controls.Add(lblDate);
        // lblDate
        lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblDate.AutoEllipsis = true;
        lblDate.BackColor = Color.Transparent;
        lblDate.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblDate.ForeColor = Color.FromArgb(23, 47, 44);
        lblDate.Text = "Ngày trả thực tế";
        lblDate.TextAlign = ContentAlignment.MiddleLeft;
        lblDate.UseMnemonic = false;
        lblDate.Location = new Point(13, 2);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(432, 47);
        lblDate.TabIndex = 0;
        // ReturnForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 582);
        Name = "ReturnForm";
        Text = "Phiếu thuê";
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
        lblDatePanel.ResumeLayout(false);
        frameStatus.ResumeLayout(false);
        frameDue.ResumeLayout(false);
        frameDue.PerformLayout();
        frameRentedOn.ResumeLayout(false);
        frameRentedOn.PerformLayout();
        frameMember.ResumeLayout(false);
        frameMember.PerformLayout();
        lblBoxPanel.ResumeLayout(false);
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
    private Surface lblBoxPanel;
    private Label lblBox;
    private Label lblMember;
    private Surface frameMember;
    private TextBox member;
    private Label lblRentedOn;
    private Surface frameRentedOn;
    private TextBox rentedOn;
    private Label lblDue;
    private Surface frameDue;
    private TextBox due;
    private Label lblStatus;
    private Surface frameStatus;
    private ComboBox status;
    private Surface lblDatePanel;
    private Label lblDate;
}
