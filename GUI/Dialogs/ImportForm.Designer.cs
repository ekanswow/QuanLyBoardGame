namespace GUI;

partial class ImportForm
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
        lblImportDate = new Label();
        frameDate = new Surface();
        importDate = new DateTimePicker();
        lblGame = new Label();
        frameGame = new Surface();
        game = new ComboBox();
        lblQuantity = new Label();
        frameQuantity = new Surface();
        quantity = new NumericUpDown();
        lblPrice = new Label();
        framePrice = new Surface();
        price = new NumericUpDown();
        lblTotalPanel = new Surface();
        lblTotal = new Label();
        emblem.SuspendLayout();
        fields.SuspendLayout();
        frameCode.SuspendLayout();
        frameDate.SuspendLayout();
        frameGame.SuspendLayout();
        frameQuantity.SuspendLayout();
        framePrice.SuspendLayout();
        lblTotalPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)quantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)price).BeginInit();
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
        lblGlyph.Text = "\uE896";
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
        lblTitle.Text = "Tạo phiếu nhập";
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
        lblDescription.Text = "Nhân viên nhập";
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
        fields.Size = new Size(514, 307);
        fields.TabIndex = 3;
        fields.Controls.Add(lblCode);
        fields.Controls.Add(frameCode);
        fields.Controls.Add(lblImportDate);
        fields.Controls.Add(frameDate);
        fields.Controls.Add(lblGame);
        fields.Controls.Add(frameGame);
        fields.Controls.Add(lblQuantity);
        fields.Controls.Add(frameQuantity);
        fields.Controls.Add(lblPrice);
        fields.Controls.Add(framePrice);
        fields.Controls.Add(lblTotalPanel);
        // lblError
        lblError.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblError.AutoEllipsis = true;
        lblError.BackColor = Color.Transparent;
        lblError.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblError.ForeColor = Color.FromArgb(190, 65, 54);
        lblError.Text = "";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        lblError.UseMnemonic = false;
        lblError.Location = new Point(28, 401);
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
        btnCancel.Location = new Point(203, 455);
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
        btnConfirm.Text = "Lưu phiếu nhập";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Location = new Point(315, 455);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(171, 41);
        btnConfirm.TabIndex = 6;
        // lblCode
        lblCode.AutoEllipsis = true;
        lblCode.BackColor = Color.Transparent;
        lblCode.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCode.ForeColor = Color.FromArgb(23, 47, 44);
        lblCode.Text = "Mã phiếu nhập";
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
        code.AccessibleName = "Mã phiếu nhập";
        code.BackColor = Color.White;
        code.BorderStyle = BorderStyle.None;
        code.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        code.ForeColor = Color.FromArgb(23, 47, 44);
        code.MaxLength = 20;
        code.Location = new Point(13, 11);
        code.Name = "code";
        code.Size = new Size(196, 20);
        code.TabIndex = 0;
        // lblImportDate
        lblImportDate.AutoEllipsis = true;
        lblImportDate.BackColor = Color.Transparent;
        lblImportDate.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblImportDate.ForeColor = Color.FromArgb(23, 47, 44);
        lblImportDate.Text = "Ngày nhập";
        lblImportDate.TextAlign = ContentAlignment.MiddleLeft;
        lblImportDate.UseMnemonic = false;
        lblImportDate.Location = new Point(264, 0);
        lblImportDate.Name = "lblImportDate";
        lblImportDate.Size = new Size(223, 23);
        lblImportDate.TabIndex = 2;
        // frameDate
        frameDate.Fill = Color.White;
        frameDate.BorderColor = Color.FromArgb(206, 221, 215);
        frameDate.Radius = 10;
        frameDate.Location = new Point(265, 27);
        frameDate.Name = "frameDate";
        frameDate.Size = new Size(221, 42);
        frameDate.TabIndex = 3;
        frameDate.Controls.Add(importDate);
        // importDate
        importDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        importDate.AccessibleName = "Ngày nhập";
        importDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        importDate.CustomFormat = "dd/MM/yyyy";
        importDate.Format = DateTimePickerFormat.Custom;
        importDate.Location = new Point(9, 8);
        importDate.Name = "importDate";
        importDate.Size = new Size(201, 27);
        importDate.TabIndex = 0;
        // lblGame
        lblGame.AutoEllipsis = true;
        lblGame.BackColor = Color.Transparent;
        lblGame.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblGame.ForeColor = Color.FromArgb(23, 47, 44);
        lblGame.Text = "Tựa game";
        lblGame.TextAlign = ContentAlignment.MiddleLeft;
        lblGame.UseMnemonic = false;
        lblGame.Location = new Point(27, 82);
        lblGame.Name = "lblGame";
        lblGame.Size = new Size(460, 23);
        lblGame.TabIndex = 4;
        // frameGame
        frameGame.Fill = Color.White;
        frameGame.BorderColor = Color.FromArgb(206, 221, 215);
        frameGame.Radius = 10;
        frameGame.Location = new Point(28, 109);
        frameGame.Name = "frameGame";
        frameGame.Size = new Size(458, 42);
        frameGame.TabIndex = 5;
        frameGame.Controls.Add(game);
        // game
        game.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        game.AccessibleName = "Tựa game";
        game.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        game.AutoCompleteSource = AutoCompleteSource.ListItems;
        game.DropDownStyle = ComboBoxStyle.DropDownList;
        game.FlatStyle = FlatStyle.Flat;
        game.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        game.ForeColor = Color.FromArgb(23, 47, 44);
        game.FormattingEnabled = true;
        game.MaxDropDownItems = 12;
        game.Location = new Point(10, 9);
        game.Name = "game";
        game.Size = new Size(440, 24);
        game.TabIndex = 0;
        // lblQuantity
        lblQuantity.AutoEllipsis = true;
        lblQuantity.BackColor = Color.Transparent;
        lblQuantity.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblQuantity.ForeColor = Color.FromArgb(23, 47, 44);
        lblQuantity.Text = "Số hộp nhập";
        lblQuantity.TextAlign = ContentAlignment.MiddleLeft;
        lblQuantity.UseMnemonic = false;
        lblQuantity.Location = new Point(27, 164);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(223, 23);
        lblQuantity.TabIndex = 6;
        // frameQuantity
        frameQuantity.Fill = Color.White;
        frameQuantity.BorderColor = Color.FromArgb(206, 221, 215);
        frameQuantity.Radius = 10;
        frameQuantity.Location = new Point(28, 191);
        frameQuantity.Name = "frameQuantity";
        frameQuantity.Size = new Size(221, 42);
        frameQuantity.TabIndex = 7;
        frameQuantity.Controls.Add(quantity);
        // quantity
        quantity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        quantity.AccessibleName = "Số hộp nhập";
        quantity.BorderStyle = BorderStyle.None;
        quantity.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        quantity.ForeColor = Color.FromArgb(23, 47, 44);
        quantity.DecimalPlaces = 0;
        quantity.Maximum = 9999M;
        quantity.Minimum = 1M;
        quantity.ThousandsSeparator = true;
        quantity.Value = 1M;
        quantity.Location = new Point(12, 11);
        quantity.Name = "quantity";
        quantity.Size = new Size(199, 23);
        quantity.TabIndex = 0;
        // lblPrice
        lblPrice.AutoEllipsis = true;
        lblPrice.BackColor = Color.Transparent;
        lblPrice.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblPrice.ForeColor = Color.FromArgb(23, 47, 44);
        lblPrice.Text = "Đơn giá (₫)";
        lblPrice.TextAlign = ContentAlignment.MiddleLeft;
        lblPrice.UseMnemonic = false;
        lblPrice.Location = new Point(264, 164);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(223, 23);
        lblPrice.TabIndex = 8;
        // framePrice
        framePrice.Fill = Color.White;
        framePrice.BorderColor = Color.FromArgb(206, 221, 215);
        framePrice.Radius = 10;
        framePrice.Location = new Point(265, 191);
        framePrice.Name = "framePrice";
        framePrice.Size = new Size(221, 42);
        framePrice.TabIndex = 9;
        framePrice.Controls.Add(price);
        // price
        price.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        price.AccessibleName = "Đơn giá (₫)";
        price.BorderStyle = BorderStyle.None;
        price.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        price.ForeColor = Color.FromArgb(23, 47, 44);
        price.DecimalPlaces = 2;
        price.Maximum = 999999999999M;
        price.Minimum = 0M;
        price.ThousandsSeparator = true;
        price.Value = 0M;
        price.Location = new Point(12, 11);
        price.Name = "price";
        price.Size = new Size(199, 23);
        price.TabIndex = 0;
        // lblTotalPanel
        lblTotalPanel.Fill = Color.FromArgb(244, 247, 245);
        lblTotalPanel.BorderColor = Color.Empty;
        lblTotalPanel.Radius = 11;
        lblTotalPanel.Location = new Point(28, 246);
        lblTotalPanel.Name = "lblTotalPanel";
        lblTotalPanel.Size = new Size(458, 51);
        lblTotalPanel.TabIndex = 10;
        lblTotalPanel.Controls.Add(lblTotal);
        // lblTotal
        lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblTotal.AutoEllipsis = true;
        lblTotal.BackColor = Color.Transparent;
        lblTotal.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTotal.ForeColor = Color.FromArgb(23, 47, 44);
        lblTotal.Text = "Thành tiền     0 ₫";
        lblTotal.TextAlign = ContentAlignment.MiddleLeft;
        lblTotal.UseMnemonic = false;
        lblTotal.Location = new Point(13, 2);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(432, 47);
        lblTotal.TabIndex = 0;
        // ImportForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize = new Size(514, 521);
        Name = "ImportForm";
        Text = "Tạo phiếu nhập";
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
        ((System.ComponentModel.ISupportInitialize)quantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)price).EndInit();
        lblTotalPanel.ResumeLayout(false);
        framePrice.ResumeLayout(false);
        frameQuantity.ResumeLayout(false);
        frameGame.ResumeLayout(false);
        frameDate.ResumeLayout(false);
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
    private Label lblImportDate;
    private Surface frameDate;
    private DateTimePicker importDate;
    private Label lblGame;
    private Surface frameGame;
    private ComboBox game;
    private Label lblQuantity;
    private Surface frameQuantity;
    private NumericUpDown quantity;
    private Label lblPrice;
    private Surface framePrice;
    private NumericUpDown price;
    private Surface lblTotalPanel;
    private Label lblTotal;
}
