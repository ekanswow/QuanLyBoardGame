namespace GUI;

partial class BoxForm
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
        lblStatus = new Label();
        frameStatus = new Surface();
        status = new ComboBox();
        lblHintPanel = new Surface();
        lblHint = new Label();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        frameStatus.SuspendLayout();
        lblHintPanel.SuspendLayout();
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
        lblGlyph.Text = "\uE7B8";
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
        lblTitle.Text = "Tình trạng hộp";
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
        lblDescription.Text = "Mã hộp và tựa game";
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
        fields.Size = new Size(514, 143);
        fields.TabIndex = 3;
        fields.Controls.Add(lblStatus);
        fields.Controls.Add(frameStatus);
        fields.Controls.Add(lblHintPanel);
        // lblError
        lblError.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblError.AutoEllipsis = true;
        lblError.BackColor = Color.Transparent;
        lblError.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblError.ForeColor = Color.FromArgb(190, 65, 54);
        lblError.Text = "";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        lblError.UseMnemonic = false;
        lblError.Location = new Point(28, 237);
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
        btnCancel.Location = new Point(203, 291);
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
        btnConfirm.Text = "Lưu tình trạng";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Location = new Point(315, 291);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(171, 41);
        btnConfirm.TabIndex = 6;
        // lblStatus
        lblStatus.AutoEllipsis = true;
        lblStatus.BackColor = Color.Transparent;
        lblStatus.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblStatus.ForeColor = Color.FromArgb(23, 47, 44);
        lblStatus.Text = "Tình trạng tại quán";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.UseMnemonic = false;
        lblStatus.Location = new Point(27, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(460, 23);
        lblStatus.TabIndex = 0;
        // frameStatus
        frameStatus.Fill = Color.White;
        frameStatus.BorderColor = Color.FromArgb(206, 221, 215);
        frameStatus.Radius = 10;
        frameStatus.Location = new Point(28, 27);
        frameStatus.Name = "frameStatus";
        frameStatus.Size = new Size(458, 42);
        frameStatus.TabIndex = 1;
        frameStatus.Controls.Add(status);
        // status
        status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        status.AccessibleName = "Tình trạng tại quán";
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
        // lblHintPanel
        lblHintPanel.Fill = Color.FromArgb(244, 247, 245);
        lblHintPanel.BorderColor = Color.Empty;
        lblHintPanel.Radius = 11;
        lblHintPanel.Location = new Point(28, 82);
        lblHintPanel.Name = "lblHintPanel";
        lblHintPanel.Size = new Size(458, 51);
        lblHintPanel.TabIndex = 2;
        lblHintPanel.Controls.Add(lblHint);
        // lblHint
        lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblHint.AutoEllipsis = true;
        lblHint.BackColor = Color.Transparent;
        lblHint.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblHint.ForeColor = Color.FromArgb(23, 47, 44);
        lblHint.Text = "Chỉ hộp nguyên vẹn mới được đưa vào danh sách cho thuê.";
        lblHint.TextAlign = ContentAlignment.MiddleLeft;
        lblHint.UseMnemonic = false;
        lblHint.Location = new Point(13, 2);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(432, 47);
        lblHint.TabIndex = 0;
        // BoxForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 357);
        Name = "BoxForm";
        Text = "Tình trạng hộp";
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
        lblHintPanel.ResumeLayout(false);
        frameStatus.ResumeLayout(false);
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
    private Label lblStatus;
    private Surface frameStatus;
    private ComboBox status;
    private Surface lblHintPanel;
    private Label lblHint;
}
