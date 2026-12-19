namespace GUI;

partial class GameForm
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
        lblCategory = new Label();
        frameCategory = new Surface();
        category = new ComboBox();
        lblGameName = new Label();
        frameGameName = new Surface();
        gameName = new TextBox();
        lblPublisher = new Label();
        framePublisher = new Surface();
        publisher = new TextBox();
        lblAuthor = new Label();
        frameAuthor = new Surface();
        author = new TextBox();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        frameCode.SuspendLayout();
        frameCategory.SuspendLayout();
        frameGameName.SuspendLayout();
        framePublisher.SuspendLayout();
        frameAuthor.SuspendLayout();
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
        lblGlyph.Text = "\uE8F1";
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
        lblTitle.Text = "Thêm tựa game";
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
        lblDescription.Text = "Số hộp được cập nhật qua phiếu nhập.";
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
        fields.Controls.Add(lblCategory);
        fields.Controls.Add(frameCategory);
        fields.Controls.Add(lblGameName);
        fields.Controls.Add(frameGameName);
        fields.Controls.Add(lblPublisher);
        fields.Controls.Add(framePublisher);
        fields.Controls.Add(lblAuthor);
        fields.Controls.Add(frameAuthor);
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
        btnConfirm.Text = "Lưu tựa game";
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
        lblCode.Text = "Mã tựa game";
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
        code.AccessibleName = "Mã tựa game";
        code.BackColor = Color.White;
        code.BorderStyle = BorderStyle.None;
        code.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        code.ForeColor = Color.FromArgb(23, 47, 44);
        code.MaxLength = 20;
        code.Location = new Point(13, 11);
        code.Name = "code";
        code.Size = new Size(196, 20);
        code.TabIndex = 0;
        // lblCategory
        lblCategory.AutoEllipsis = true;
        lblCategory.BackColor = Color.Transparent;
        lblCategory.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCategory.ForeColor = Color.FromArgb(23, 47, 44);
        lblCategory.Text = "Thể loại";
        lblCategory.TextAlign = ContentAlignment.MiddleLeft;
        lblCategory.UseMnemonic = false;
        lblCategory.Location = new Point(264, 0);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(223, 23);
        lblCategory.TabIndex = 2;
        // frameCategory
        frameCategory.Fill = Color.White;
        frameCategory.BorderColor = Color.FromArgb(206, 221, 215);
        frameCategory.Radius = 10;
        frameCategory.Location = new Point(265, 27);
        frameCategory.Name = "frameCategory";
        frameCategory.Size = new Size(221, 42);
        frameCategory.TabIndex = 3;
        frameCategory.Controls.Add(category);
        // category
        category.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        category.AccessibleName = "Thể loại";
        category.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        category.AutoCompleteSource = AutoCompleteSource.ListItems;
        category.DropDownStyle = ComboBoxStyle.DropDownList;
        category.FlatStyle = FlatStyle.Flat;
        category.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        category.ForeColor = Color.FromArgb(23, 47, 44);
        category.FormattingEnabled = true;
        category.MaxDropDownItems = 12;
        category.Location = new Point(10, 9);
        category.Name = "category";
        category.Size = new Size(203, 24);
        category.TabIndex = 0;
        // lblGameName
        lblGameName.AutoEllipsis = true;
        lblGameName.BackColor = Color.Transparent;
        lblGameName.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblGameName.ForeColor = Color.FromArgb(23, 47, 44);
        lblGameName.Text = "Tên tựa game";
        lblGameName.TextAlign = ContentAlignment.MiddleLeft;
        lblGameName.UseMnemonic = false;
        lblGameName.Location = new Point(27, 82);
        lblGameName.Name = "lblGameName";
        lblGameName.Size = new Size(460, 23);
        lblGameName.TabIndex = 4;
        // frameGameName
        frameGameName.Fill = Color.White;
        frameGameName.BorderColor = Color.FromArgb(206, 221, 215);
        frameGameName.Radius = 10;
        frameGameName.Location = new Point(28, 109);
        frameGameName.Name = "frameGameName";
        frameGameName.Size = new Size(458, 42);
        frameGameName.TabIndex = 5;
        frameGameName.Controls.Add(gameName);
        // gameName
        gameName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gameName.AccessibleName = "Tên tựa game";
        gameName.BackColor = Color.White;
        gameName.BorderStyle = BorderStyle.None;
        gameName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        gameName.ForeColor = Color.FromArgb(23, 47, 44);
        gameName.MaxLength = 200;
        gameName.Location = new Point(13, 11);
        gameName.Name = "gameName";
        gameName.Size = new Size(433, 20);
        gameName.TabIndex = 0;
        // lblPublisher
        lblPublisher.AutoEllipsis = true;
        lblPublisher.BackColor = Color.Transparent;
        lblPublisher.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblPublisher.ForeColor = Color.FromArgb(23, 47, 44);
        lblPublisher.Text = "Nhà phát hành";
        lblPublisher.TextAlign = ContentAlignment.MiddleLeft;
        lblPublisher.UseMnemonic = false;
        lblPublisher.Location = new Point(27, 164);
        lblPublisher.Name = "lblPublisher";
        lblPublisher.Size = new Size(460, 23);
        lblPublisher.TabIndex = 6;
        // framePublisher
        framePublisher.Fill = Color.White;
        framePublisher.BorderColor = Color.FromArgb(206, 221, 215);
        framePublisher.Radius = 10;
        framePublisher.Location = new Point(28, 191);
        framePublisher.Name = "framePublisher";
        framePublisher.Size = new Size(458, 42);
        framePublisher.TabIndex = 7;
        framePublisher.Controls.Add(publisher);
        // publisher
        publisher.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        publisher.AccessibleName = "Nhà phát hành";
        publisher.BackColor = Color.White;
        publisher.BorderStyle = BorderStyle.None;
        publisher.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        publisher.ForeColor = Color.FromArgb(23, 47, 44);
        publisher.MaxLength = 150;
        publisher.Location = new Point(13, 11);
        publisher.Name = "publisher";
        publisher.Size = new Size(433, 20);
        publisher.TabIndex = 0;
        // lblAuthor
        lblAuthor.AutoEllipsis = true;
        lblAuthor.BackColor = Color.Transparent;
        lblAuthor.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblAuthor.ForeColor = Color.FromArgb(23, 47, 44);
        lblAuthor.Text = "Tác giả thiết kế";
        lblAuthor.TextAlign = ContentAlignment.MiddleLeft;
        lblAuthor.UseMnemonic = false;
        lblAuthor.Location = new Point(27, 246);
        lblAuthor.Name = "lblAuthor";
        lblAuthor.Size = new Size(460, 23);
        lblAuthor.TabIndex = 8;
        // frameAuthor
        frameAuthor.Fill = Color.White;
        frameAuthor.BorderColor = Color.FromArgb(206, 221, 215);
        frameAuthor.Radius = 10;
        frameAuthor.Location = new Point(28, 273);
        frameAuthor.Name = "frameAuthor";
        frameAuthor.Size = new Size(458, 42);
        frameAuthor.TabIndex = 9;
        frameAuthor.Controls.Add(author);
        // author
        author.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        author.AccessibleName = "Tác giả thiết kế";
        author.BackColor = Color.White;
        author.BorderStyle = BorderStyle.None;
        author.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        author.ForeColor = Color.FromArgb(23, 47, 44);
        author.MaxLength = 150;
        author.Location = new Point(13, 11);
        author.Name = "author";
        author.Size = new Size(433, 20);
        author.TabIndex = 0;
        // GameForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 542);
        Name = "GameForm";
        Text = "Thêm tựa game";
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
        frameAuthor.ResumeLayout(false);
        frameAuthor.PerformLayout();
        framePublisher.ResumeLayout(false);
        framePublisher.PerformLayout();
        frameGameName.ResumeLayout(false);
        frameGameName.PerformLayout();
        frameCategory.ResumeLayout(false);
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
    private Label lblCategory;
    private Surface frameCategory;
    private ComboBox category;
    private Label lblGameName;
    private Surface frameGameName;
    private TextBox gameName;
    private Label lblPublisher;
    private Surface framePublisher;
    private TextBox publisher;
    private Label lblAuthor;
    private Surface frameAuthor;
    private TextBox author;
}
