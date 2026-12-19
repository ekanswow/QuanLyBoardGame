namespace GUI;

partial class CategoryForm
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
        lblDesc = new Label();
        fields = new Panel();
        lblError = new Label();
        btnCancel = new ActionButton();
        btnConfirm = new ActionButton();
        lblCode = new Label();
        frameCode = new Surface();
        code = new TextBox();
        lblCategoryName = new Label();
        frameCategoryName = new Surface();
        categoryName = new TextBox();
        lblNotes = new Label();
        frameDescription = new Surface();
        description = new TextBox();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        frameCode.SuspendLayout();
        frameCategoryName.SuspendLayout();
        frameDescription.SuspendLayout();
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
        lblGlyph.Text = "\uE8EC";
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
        lblTitle.Text = "Thêm thể loại";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        lblTitle.Location = new Point(88, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(410, 31);
        lblTitle.TabIndex = 1;
        // lblDesc
        lblDesc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDesc.AutoEllipsis = true;
        lblDesc.BackColor = Color.Transparent;
        lblDesc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblDesc.ForeColor = Color.FromArgb(96, 119, 116);
        lblDesc.Text = "Phân nhóm các tựa game trong kho.";
        lblDesc.TextAlign = ContentAlignment.MiddleLeft;
        lblDesc.UseMnemonic = false;
        lblDesc.Location = new Point(89, 48);
        lblDesc.Name = "lblDesc";
        lblDesc.Size = new Size(411, 26);
        lblDesc.TabIndex = 2;
        // fields
        fields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        fields.AutoScroll = true;
        fields.BackColor = Color.White;
        fields.Location = new Point(0, 94);
        fields.Name = "fields";
        fields.Size = new Size(514, 246);
        fields.TabIndex = 3;
        fields.Controls.Add(lblCode);
        fields.Controls.Add(frameCode);
        fields.Controls.Add(lblCategoryName);
        fields.Controls.Add(frameCategoryName);
        fields.Controls.Add(lblNotes);
        fields.Controls.Add(frameDescription);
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
        btnConfirm.Text = "Lưu thể loại";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Location = new Point(315, 394);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(171, 41);
        btnConfirm.TabIndex = 6;
        // lblCode
        lblCode.AutoEllipsis = true;
        lblCode.BackColor = Color.Transparent;
        lblCode.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCode.ForeColor = Color.FromArgb(23, 47, 44);
        lblCode.Text = "Mã thể loại";
        lblCode.TextAlign = ContentAlignment.MiddleLeft;
        lblCode.UseMnemonic = false;
        lblCode.Location = new Point(27, 0);
        lblCode.Name = "lblCode";
        lblCode.Size = new Size(460, 23);
        lblCode.TabIndex = 0;
        // frameCode
        frameCode.Fill = Color.White;
        frameCode.BorderColor = Color.FromArgb(206, 221, 215);
        frameCode.Radius = 10;
        frameCode.Location = new Point(28, 27);
        frameCode.Name = "frameCode";
        frameCode.Size = new Size(458, 42);
        frameCode.TabIndex = 1;
        frameCode.Controls.Add(code);
        // code
        code.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        code.AccessibleName = "Mã thể loại";
        code.BackColor = Color.White;
        code.BorderStyle = BorderStyle.None;
        code.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        code.ForeColor = Color.FromArgb(23, 47, 44);
        code.MaxLength = 20;
        code.Location = new Point(13, 11);
        code.Name = "code";
        code.Size = new Size(433, 20);
        code.TabIndex = 0;
        // lblCategoryName
        lblCategoryName.AutoEllipsis = true;
        lblCategoryName.BackColor = Color.Transparent;
        lblCategoryName.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCategoryName.ForeColor = Color.FromArgb(23, 47, 44);
        lblCategoryName.Text = "Tên thể loại";
        lblCategoryName.TextAlign = ContentAlignment.MiddleLeft;
        lblCategoryName.UseMnemonic = false;
        lblCategoryName.Location = new Point(27, 82);
        lblCategoryName.Name = "lblCategoryName";
        lblCategoryName.Size = new Size(460, 23);
        lblCategoryName.TabIndex = 2;
        // frameCategoryName
        frameCategoryName.Fill = Color.White;
        frameCategoryName.BorderColor = Color.FromArgb(206, 221, 215);
        frameCategoryName.Radius = 10;
        frameCategoryName.Location = new Point(28, 109);
        frameCategoryName.Name = "frameCategoryName";
        frameCategoryName.Size = new Size(458, 42);
        frameCategoryName.TabIndex = 3;
        frameCategoryName.Controls.Add(categoryName);
        // categoryName
        categoryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        categoryName.AccessibleName = "Tên thể loại";
        categoryName.BackColor = Color.White;
        categoryName.BorderStyle = BorderStyle.None;
        categoryName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        categoryName.ForeColor = Color.FromArgb(23, 47, 44);
        categoryName.MaxLength = 100;
        categoryName.Location = new Point(13, 11);
        categoryName.Name = "categoryName";
        categoryName.Size = new Size(433, 20);
        categoryName.TabIndex = 0;
        // lblNotes
        lblNotes.AutoEllipsis = true;
        lblNotes.BackColor = Color.Transparent;
        lblNotes.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblNotes.ForeColor = Color.FromArgb(23, 47, 44);
        lblNotes.Text = "Mô tả (tùy chọn)";
        lblNotes.TextAlign = ContentAlignment.MiddleLeft;
        lblNotes.UseMnemonic = false;
        lblNotes.Location = new Point(27, 164);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(460, 23);
        lblNotes.TabIndex = 4;
        // frameDescription
        frameDescription.Fill = Color.White;
        frameDescription.BorderColor = Color.FromArgb(206, 221, 215);
        frameDescription.Radius = 10;
        frameDescription.Location = new Point(28, 191);
        frameDescription.Name = "frameDescription";
        frameDescription.Size = new Size(458, 42);
        frameDescription.TabIndex = 5;
        frameDescription.Controls.Add(description);
        // description
        description.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        description.AccessibleName = "Mô tả (tùy chọn)";
        description.BackColor = Color.White;
        description.BorderStyle = BorderStyle.None;
        description.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        description.ForeColor = Color.FromArgb(23, 47, 44);
        description.MaxLength = 500;
        description.Location = new Point(13, 11);
        description.Name = "description";
        description.Size = new Size(433, 20);
        description.TabIndex = 0;
        // CategoryForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 460);
        Name = "CategoryForm";
        Text = "Thêm thể loại";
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
        Controls.Add(lblDesc);
        Controls.Add(fields);
        Controls.Add(lblError);
        Controls.Add(btnCancel);
        Controls.Add(btnConfirm);
        frameDescription.ResumeLayout(false);
        frameDescription.PerformLayout();
        frameCategoryName.ResumeLayout(false);
        frameCategoryName.PerformLayout();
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
    private Label lblDesc;
    private Panel fields;
    private Label lblError;
    private ActionButton btnCancel;
    private ActionButton btnConfirm;
    private Label lblCode;
    private Surface frameCode;
    private TextBox code;
    private Label lblCategoryName;
    private Surface frameCategoryName;
    private TextBox categoryName;
    private Label lblNotes;
    private Surface frameDescription;
    private TextBox description;
}
