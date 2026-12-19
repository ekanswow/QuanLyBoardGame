namespace GUI;

partial class RentalForm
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
        lblCode = new Label();
        frameCode = new Surface();
        code = new TextBox();
        lblRentedOn = new Label();
        frameRentedOn = new Surface();
        rentedOn = new TextBox();
        lblMember = new Label();
        frameMember = new Surface();
        member = new ComboBox();
        lblBox = new Label();
        frameBox = new Surface();
        box = new ComboBox();
        lblDays = new Label();
        frameDays = new Surface();
        days = new ComboBox();
        lblDue = new Label();
        frameDue = new Surface();
        due = new TextBox();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        frameCode.SuspendLayout();
        frameRentedOn.SuspendLayout();
        frameMember.SuspendLayout();
        frameBox.SuspendLayout();
        frameDays.SuspendLayout();
        frameDue.SuspendLayout();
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
        lblTitle.Text = "Lập phiếu thuê";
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
        lblDescription.Text = "Nhân viên cho thuê";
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
        fields.Size = new Size(514, 328);
        fields.TabIndex = 3;
        fields.Controls.Add(lblCode);
        fields.Controls.Add(frameCode);
        fields.Controls.Add(lblRentedOn);
        fields.Controls.Add(frameRentedOn);
        fields.Controls.Add(lblMember);
        fields.Controls.Add(frameMember);
        fields.Controls.Add(lblBox);
        fields.Controls.Add(frameBox);
        fields.Controls.Add(lblDays);
        fields.Controls.Add(frameDays);
        fields.Controls.Add(lblDue);
        fields.Controls.Add(frameDue);
        // lblError
        lblError.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblError.AutoEllipsis = true;
        lblError.BackColor = Color.Transparent;
        lblError.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblError.ForeColor = Color.FromArgb(190, 65, 54);
        lblError.Text = "";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        lblError.UseMnemonic = false;
        lblError.Location = new Point(28, 422);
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
        btnCancel.Location = new Point(203, 476);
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
        btnConfirm.Text = "Xác nhận thuê";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Location = new Point(315, 476);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(171, 41);
        btnConfirm.TabIndex = 6;
        // lblCode
        lblCode.AutoEllipsis = true;
        lblCode.BackColor = Color.Transparent;
        lblCode.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCode.ForeColor = Color.FromArgb(23, 47, 44);
        lblCode.Text = "Mã phiếu thuê";
        lblCode.TextAlign = ContentAlignment.MiddleLeft;
        lblCode.UseMnemonic = false;
        lblCode.Location = new Point(27, 0);
        lblCode.Name = "lblCode";
        lblCode.Size = new Size(223, 23);
        lblCode.TabIndex = 0;
        // frameCode
        frameCode.Fill = Color.White;
        frameCode.BorderColor = Color.FromArgb(206, 221, 215);
        frameCode.Radius = 10;
        frameCode.Location = new Point(28, 27);
        frameCode.Name = "frameCode";
        frameCode.Size = new Size(221, 42);
        frameCode.TabIndex = 1;
        frameCode.Controls.Add(code);
        // code
        code.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        code.AccessibleName = "Mã phiếu thuê";
        code.BackColor = Color.White;
        code.BorderStyle = BorderStyle.None;
        code.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        code.ForeColor = Color.FromArgb(23, 47, 44);
        code.MaxLength = 20;
        code.Location = new Point(13, 11);
        code.Name = "code";
        code.Size = new Size(196, 20);
        code.TabIndex = 0;
        // lblRentedOn
        lblRentedOn.AutoEllipsis = true;
        lblRentedOn.BackColor = Color.Transparent;
        lblRentedOn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblRentedOn.ForeColor = Color.FromArgb(23, 47, 44);
        lblRentedOn.Text = "Ngày thuê";
        lblRentedOn.TextAlign = ContentAlignment.MiddleLeft;
        lblRentedOn.UseMnemonic = false;
        lblRentedOn.Location = new Point(264, 0);
        lblRentedOn.Name = "lblRentedOn";
        lblRentedOn.Size = new Size(223, 23);
        lblRentedOn.TabIndex = 2;
        // frameRentedOn
        frameRentedOn.Fill = Color.FromArgb(244, 247, 245);
        frameRentedOn.BorderColor = Color.FromArgb(206, 221, 215);
        frameRentedOn.Radius = 10;
        frameRentedOn.Location = new Point(265, 27);
        frameRentedOn.Name = "frameRentedOn";
        frameRentedOn.Size = new Size(221, 42);
        frameRentedOn.TabIndex = 3;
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
        // lblMember
        lblMember.AutoEllipsis = true;
        lblMember.BackColor = Color.Transparent;
        lblMember.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblMember.ForeColor = Color.FromArgb(23, 47, 44);
        lblMember.Text = "Hội viên";
        lblMember.TextAlign = ContentAlignment.MiddleLeft;
        lblMember.UseMnemonic = false;
        lblMember.Location = new Point(27, 82);
        lblMember.Name = "lblMember";
        lblMember.Size = new Size(460, 23);
        lblMember.TabIndex = 4;
        // frameMember
        frameMember.Fill = Color.White;
        frameMember.BorderColor = Color.FromArgb(206, 221, 215);
        frameMember.Radius = 10;
        frameMember.Location = new Point(28, 109);
        frameMember.Name = "frameMember";
        frameMember.Size = new Size(458, 42);
        frameMember.TabIndex = 5;
        frameMember.Controls.Add(member);
        // member
        member.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        member.AccessibleName = "Hội viên";
        member.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        member.AutoCompleteSource = AutoCompleteSource.ListItems;
        member.DropDownStyle = ComboBoxStyle.DropDownList;
        member.FlatStyle = FlatStyle.Flat;
        member.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        member.ForeColor = Color.FromArgb(23, 47, 44);
        member.FormattingEnabled = true;
        member.MaxDropDownItems = 12;
        member.Location = new Point(10, 9);
        member.Name = "member";
        member.Size = new Size(440, 24);
        member.TabIndex = 0;
        // lblBox
        lblBox.AutoEllipsis = true;
        lblBox.BackColor = Color.Transparent;
        lblBox.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblBox.ForeColor = Color.FromArgb(23, 47, 44);
        lblBox.Text = "Hộp game sẵn sàng";
        lblBox.TextAlign = ContentAlignment.MiddleLeft;
        lblBox.UseMnemonic = false;
        lblBox.Location = new Point(27, 164);
        lblBox.Name = "lblBox";
        lblBox.Size = new Size(460, 23);
        lblBox.TabIndex = 6;
        // frameBox
        frameBox.Fill = Color.White;
        frameBox.BorderColor = Color.FromArgb(206, 221, 215);
        frameBox.Radius = 10;
        frameBox.Location = new Point(28, 191);
        frameBox.Name = "frameBox";
        frameBox.Size = new Size(458, 42);
        frameBox.TabIndex = 7;
        frameBox.Controls.Add(box);
        // box
        box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        box.AccessibleName = "Hộp game sẵn sàng";
        box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        box.AutoCompleteSource = AutoCompleteSource.ListItems;
        box.DropDownStyle = ComboBoxStyle.DropDownList;
        box.FlatStyle = FlatStyle.Flat;
        box.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        box.ForeColor = Color.FromArgb(23, 47, 44);
        box.FormattingEnabled = true;
        box.MaxDropDownItems = 12;
        box.Location = new Point(10, 9);
        box.Name = "box";
        box.Size = new Size(440, 24);
        box.TabIndex = 0;
        // lblDays
        lblDays.AutoEllipsis = true;
        lblDays.BackColor = Color.Transparent;
        lblDays.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblDays.ForeColor = Color.FromArgb(23, 47, 44);
        lblDays.Text = "Thời hạn";
        lblDays.TextAlign = ContentAlignment.MiddleLeft;
        lblDays.UseMnemonic = false;
        lblDays.Location = new Point(27, 246);
        lblDays.Name = "lblDays";
        lblDays.Size = new Size(223, 23);
        lblDays.TabIndex = 8;
        // frameDays
        frameDays.Fill = Color.White;
        frameDays.BorderColor = Color.FromArgb(206, 221, 215);
        frameDays.Radius = 10;
        frameDays.Location = new Point(28, 273);
        frameDays.Name = "frameDays";
        frameDays.Size = new Size(221, 42);
        frameDays.TabIndex = 9;
        frameDays.Controls.Add(days);
        // days
        days.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        days.AccessibleName = "Thời hạn";
        days.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        days.AutoCompleteSource = AutoCompleteSource.ListItems;
        days.DropDownStyle = ComboBoxStyle.DropDownList;
        days.FlatStyle = FlatStyle.Flat;
        days.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        days.ForeColor = Color.FromArgb(23, 47, 44);
        days.FormattingEnabled = true;
        days.MaxDropDownItems = 12;
        days.Location = new Point(10, 9);
        days.Name = "days";
        days.Size = new Size(203, 24);
        days.TabIndex = 0;
        // lblDue
        lblDue.AutoEllipsis = true;
        lblDue.BackColor = Color.Transparent;
        lblDue.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblDue.ForeColor = Color.FromArgb(23, 47, 44);
        lblDue.Text = "Hạn trả";
        lblDue.TextAlign = ContentAlignment.MiddleLeft;
        lblDue.UseMnemonic = false;
        lblDue.Location = new Point(264, 246);
        lblDue.Name = "lblDue";
        lblDue.Size = new Size(223, 23);
        lblDue.TabIndex = 10;
        // frameDue
        frameDue.Fill = Color.FromArgb(244, 247, 245);
        frameDue.BorderColor = Color.FromArgb(206, 221, 215);
        frameDue.Radius = 10;
        frameDue.Location = new Point(265, 273);
        frameDue.Name = "frameDue";
        frameDue.Size = new Size(221, 42);
        frameDue.TabIndex = 11;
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
        // RentalForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 542);
        Name = "RentalForm";
        Text = "Lập phiếu thuê";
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
        frameDue.ResumeLayout(false);
        frameDue.PerformLayout();
        frameDays.ResumeLayout(false);
        frameBox.ResumeLayout(false);
        frameMember.ResumeLayout(false);
        frameRentedOn.ResumeLayout(false);
        frameRentedOn.PerformLayout();
        frameCode.ResumeLayout(false);
        frameCode.PerformLayout();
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
    private Label lblCode;
    private Surface frameCode;
    private TextBox code;
    private Label lblRentedOn;
    private Surface frameRentedOn;
    private TextBox rentedOn;
    private Label lblMember;
    private Surface frameMember;
    private ComboBox member;
    private Label lblBox;
    private Surface frameBox;
    private ComboBox box;
    private Label lblDays;
    private Surface frameDays;
    private ComboBox days;
    private Label lblDue;
    private Surface frameDue;
    private TextBox due;
}
