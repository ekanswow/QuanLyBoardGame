namespace GUI;

partial class TopView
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
        lblTitle = new Label();
        btnPrimary = new ActionButton();
        card = new Surface();
        frameMonth = new Surface();
        month = new ComboBox();
        frameYear = new Surface();
        year = new ComboBox();
        lblLimit = new Label();
        frameLimit = new Surface();
        limit = new NumericUpDown();
        table = new DataTableView();
        colRank = new DataGridViewTextBoxColumn();
        colGame = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colPublisher = new DataGridViewTextBoxColumn();
        colCount = new DataGridViewTextBoxColumn();
        counter = new Label();
        prev = new ActionButton();
        position = new Label();
        next = new ActionButton();
        card.SuspendLayout();
        frameMonth.SuspendLayout();
        frameYear.SuspendLayout();
        frameLimit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)limit).BeginInit();
        ((System.ComponentModel.ISupportInitialize)table).BeginInit();
        SuspendLayout();
        // lblTitle
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoEllipsis = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 19.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 47, 44);
        lblTitle.Text = "Thống kê lượt thuê";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        lblTitle.Location = new Point(0, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(739, 46);
        lblTitle.TabIndex = 0;
        // btnPrimary
        btnPrimary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPrimary.BackColor = Color.FromArgb(8, 119, 95);
        btnPrimary.BorderColor = Color.Empty;
        btnPrimary.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnPrimary.ForeColor = Color.White;
        btnPrimary.Glyph = "\uE896";
        btnPrimary.Text = "Xuất CSV";
        btnPrimary.UseVisualStyleBackColor = false;
        btnPrimary.Location = new Point(896, 17);
        btnPrimary.Name = "btnPrimary";
        btnPrimary.Size = new Size(178, 42);
        btnPrimary.TabIndex = 1;
        // card
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        card.Fill = Color.White;
        card.BorderColor = Color.FromArgb(223, 232, 228);
        card.Radius = 16;
        card.Location = new Point(0, 76);
        card.Name = "card";
        card.Size = new Size(1074, 742);
        card.TabIndex = 2;
        card.Controls.Add(frameMonth);
        card.Controls.Add(frameYear);
        card.Controls.Add(lblLimit);
        card.Controls.Add(frameLimit);
        card.Controls.Add(table);
        card.Controls.Add(counter);
        card.Controls.Add(prev);
        card.Controls.Add(position);
        card.Controls.Add(next);
        // frameMonth
        frameMonth.Fill = Color.White;
        frameMonth.BorderColor = Color.FromArgb(206, 221, 215);
        frameMonth.Radius = 10;
        frameMonth.Location = new Point(20, 20);
        frameMonth.Name = "frameMonth";
        frameMonth.Size = new Size(143, 42);
        frameMonth.TabIndex = 0;
        frameMonth.Controls.Add(month);
        // month
        month.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        month.AccessibleName = "Tháng";
        month.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        month.AutoCompleteSource = AutoCompleteSource.ListItems;
        month.DropDownStyle = ComboBoxStyle.DropDownList;
        month.FlatStyle = FlatStyle.Flat;
        month.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        month.ForeColor = Color.FromArgb(23, 47, 44);
        month.FormattingEnabled = true;
        month.MaxDropDownItems = 12;
        month.Location = new Point(10, 9);
        month.Name = "month";
        month.Size = new Size(125, 24);
        month.TabIndex = 0;
        // frameYear
        frameYear.Fill = Color.White;
        frameYear.BorderColor = Color.FromArgb(206, 221, 215);
        frameYear.Radius = 10;
        frameYear.Location = new Point(174, 20);
        frameYear.Name = "frameYear";
        frameYear.Size = new Size(115, 42);
        frameYear.TabIndex = 1;
        frameYear.Controls.Add(year);
        // year
        year.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        year.AccessibleName = "Năm";
        year.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        year.AutoCompleteSource = AutoCompleteSource.ListItems;
        year.DropDownStyle = ComboBoxStyle.DropDownList;
        year.FlatStyle = FlatStyle.Flat;
        year.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        year.ForeColor = Color.FromArgb(23, 47, 44);
        year.FormattingEnabled = true;
        year.MaxDropDownItems = 12;
        year.Location = new Point(10, 9);
        year.Name = "year";
        year.Size = new Size(97, 24);
        year.TabIndex = 0;
        // lblLimit
        lblLimit.AutoEllipsis = true;
        lblLimit.BackColor = Color.Transparent;
        lblLimit.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblLimit.ForeColor = Color.FromArgb(96, 119, 116);
        lblLimit.Text = "Số tựa hiển thị";
        lblLimit.TextAlign = ContentAlignment.MiddleLeft;
        lblLimit.UseMnemonic = false;
        lblLimit.Location = new Point(314, 20);
        lblLimit.Name = "lblLimit";
        lblLimit.Size = new Size(111, 42);
        lblLimit.TabIndex = 2;
        // frameLimit
        frameLimit.Fill = Color.White;
        frameLimit.BorderColor = Color.FromArgb(206, 221, 215);
        frameLimit.Radius = 10;
        frameLimit.Location = new Point(429, 20);
        frameLimit.Name = "frameLimit";
        frameLimit.Size = new Size(90, 42);
        frameLimit.TabIndex = 3;
        frameLimit.Controls.Add(limit);
        // limit
        limit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        limit.AccessibleName = "Số tựa hiển thị";
        limit.BorderStyle = BorderStyle.None;
        limit.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        limit.ForeColor = Color.FromArgb(23, 47, 44);
        limit.DecimalPlaces = 0;
        limit.Maximum = 9999M;
        limit.Minimum = 1M;
        limit.ThousandsSeparator = true;
        limit.Value = 10M;
        limit.Location = new Point(12, 11);
        limit.Name = "limit";
        limit.Size = new Size(68, 23);
        limit.TabIndex = 0;
        // table
        table.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        table.AllowUserToAddRows = false;
        table.AllowUserToDeleteRows = false;
        table.AllowUserToResizeColumns = false;
        table.AllowUserToResizeRows = false;
        table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        table.BackgroundColor = Color.White;
        table.BorderStyle = BorderStyle.None;
        table.CellBorderStyle = DataGridViewCellBorderStyle.None;
        table.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        table.ColumnHeadersHeight = 42;
        table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        table.EnableHeadersVisualStyles = false;
        table.MultiSelect = false;
        table.ReadOnly = true;
        table.RowHeadersVisible = false;
        table.RowTemplate.Height = 56;
        table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        table.Location = new Point(14, 83);
        table.Name = "table";
        table.Size = new Size(1046, 595);
        table.TabIndex = 4;
        table.Columns.AddRange(new DataGridViewColumn[] { colRank, colGame, colCategory, colPublisher, colCount });
        // colRank
        colRank.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRank.FillWeight = 80F;
        colRank.HeaderText = "Hạng";
        colRank.MinimumWidth = 58;
        colRank.Name = "colRank";
        colRank.ReadOnly = true;
        colRank.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colGame
        colGame.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colGame.FillWeight = 225F;
        colGame.HeaderText = "Tựa game";
        colGame.MinimumWidth = 58;
        colGame.Name = "colGame";
        colGame.ReadOnly = true;
        colGame.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colCategory
        colCategory.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCategory.FillWeight = 147F;
        colCategory.HeaderText = "Thể loại";
        colCategory.MinimumWidth = 58;
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colPublisher
        colPublisher.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPublisher.FillWeight = 176F;
        colPublisher.HeaderText = "Nhà phát hành";
        colPublisher.MinimumWidth = 58;
        colPublisher.Name = "colPublisher";
        colPublisher.ReadOnly = true;
        colPublisher.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colCount
        colCount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCount.FillWeight = 218F;
        colCount.HeaderText = "Lượt thuê";
        colCount.MinimumWidth = 58;
        colCount.Name = "colCount";
        colCount.ReadOnly = true;
        colCount.SortMode = DataGridViewColumnSortMode.NotSortable;
        // counter
        counter.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        counter.AutoEllipsis = true;
        counter.BackColor = Color.Transparent;
        counter.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        counter.ForeColor = Color.FromArgb(96, 119, 116);
        counter.Text = "0 kết quả";
        counter.TextAlign = ContentAlignment.MiddleLeft;
        counter.UseMnemonic = false;
        counter.Location = new Point(20, 688);
        counter.Name = "counter";
        counter.Size = new Size(784, 41);
        counter.TabIndex = 5;
        // prev
        prev.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        prev.BackColor = Color.White;
        prev.BorderColor = Color.FromArgb(223, 232, 228);
        prev.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        prev.ForeColor = Color.FromArgb(23, 47, 44);
        prev.Glyph = "\uE76B";
        prev.Text = "";
        prev.UseVisualStyleBackColor = false;
        prev.AccessibleName = "Trang trước";
        prev.Location = new Point(878, 689);
        prev.Name = "prev";
        prev.Size = new Size(36, 36);
        prev.TabIndex = 6;
        // position
        position.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        position.AutoEllipsis = true;
        position.BackColor = Color.Transparent;
        position.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        position.ForeColor = Color.FromArgb(23, 47, 44);
        position.Text = "1  /  1";
        position.TextAlign = ContentAlignment.MiddleCenter;
        position.UseMnemonic = false;
        position.Location = new Point(915, 689);
        position.Name = "position";
        position.Size = new Size(96, 37);
        position.TabIndex = 7;
        // next
        next.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        next.BackColor = Color.White;
        next.BorderColor = Color.FromArgb(223, 232, 228);
        next.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        next.ForeColor = Color.FromArgb(23, 47, 44);
        next.Glyph = "\uE76C";
        next.Text = "";
        next.UseVisualStyleBackColor = false;
        next.AccessibleName = "Trang sau";
        next.Location = new Point(1018, 689);
        next.Name = "next";
        next.Size = new Size(36, 36);
        next.TabIndex = 8;
        // TopView
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 245);
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        Size = new Size(1074, 818);
        Name = "TopView";
        Controls.Add(lblTitle);
        Controls.Add(btnPrimary);
        Controls.Add(card);
        ((System.ComponentModel.ISupportInitialize)limit).EndInit();
        ((System.ComponentModel.ISupportInitialize)table).EndInit();
        frameLimit.ResumeLayout(false);
        frameYear.ResumeLayout(false);
        frameMonth.ResumeLayout(false);
        card.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private ActionButton btnPrimary;
    private Surface card;
    private Surface frameMonth;
    private ComboBox month;
    private Surface frameYear;
    private ComboBox year;
    private Label lblLimit;
    private Surface frameLimit;
    private NumericUpDown limit;
    private DataTableView table;
    private DataGridViewTextBoxColumn colRank;
    private DataGridViewTextBoxColumn colGame;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colPublisher;
    private DataGridViewTextBoxColumn colCount;
    private Label counter;
    private ActionButton prev;
    private Label position;
    private ActionButton next;
}
