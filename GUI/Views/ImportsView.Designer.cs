namespace GUI;

partial class ImportsView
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
        frameQuery = new Surface();
        query = new TextBox();
        frameFilter = new Surface();
        filter = new ComboBox();
        table = new DataTableView();
        colCode = new DataGridViewTextBoxColumn();
        colDate = new DataGridViewTextBoxColumn();
        colGame = new DataGridViewTextBoxColumn();
        colStaff = new DataGridViewTextBoxColumn();
        colQty = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        colTotal = new DataGridViewTextBoxColumn();
        colEdit = new DataGridViewTextBoxColumn();
        colRemove = new DataGridViewTextBoxColumn();
        counter = new Label();
        prev = new ActionButton();
        position = new Label();
        next = new ActionButton();
        card.SuspendLayout();
        frameQuery.SuspendLayout();
        frameFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)table).BeginInit();
        SuspendLayout();
        // lblTitle
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoEllipsis = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 19.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 47, 44);
        lblTitle.Text = "Phiếu nhập";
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
        btnPrimary.Glyph = "\uE710";
        btnPrimary.Text = "Tạo phiếu nhập";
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
        card.Controls.Add(frameQuery);
        card.Controls.Add(frameFilter);
        card.Controls.Add(table);
        card.Controls.Add(counter);
        card.Controls.Add(prev);
        card.Controls.Add(position);
        card.Controls.Add(next);
        // frameQuery
        frameQuery.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        frameQuery.Fill = Color.White;
        frameQuery.BorderColor = Color.FromArgb(206, 221, 215);
        frameQuery.Radius = 10;
        frameQuery.Glyph = "\uE721";
        frameQuery.Location = new Point(20, 20);
        frameQuery.Name = "frameQuery";
        frameQuery.Size = new Size(790, 42);
        frameQuery.TabIndex = 0;
        frameQuery.Controls.Add(query);
        // query
        query.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        query.AccessibleName = "Tìm kiếm";
        query.BackColor = Color.White;
        query.BorderStyle = BorderStyle.None;
        query.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
        query.ForeColor = Color.FromArgb(23, 47, 44);
        query.MaxLength = 500;
        query.PlaceholderText = "Tìm mã phiếu, tựa game, nhân viên…";
        query.Location = new Point(43, 11);
        query.Name = "query";
        query.Size = new Size(735, 20);
        query.TabIndex = 0;
        // frameFilter
        frameFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        frameFilter.Fill = Color.White;
        frameFilter.BorderColor = Color.FromArgb(206, 221, 215);
        frameFilter.Radius = 10;
        frameFilter.Location = new Point(824, 20);
        frameFilter.Name = "frameFilter";
        frameFilter.Size = new Size(230, 42);
        frameFilter.TabIndex = 1;
        frameFilter.Controls.Add(filter);
        // filter
        filter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        filter.AccessibleName = "Bộ lọc";
        filter.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        filter.AutoCompleteSource = AutoCompleteSource.ListItems;
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.FlatStyle = FlatStyle.Flat;
        filter.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        filter.ForeColor = Color.FromArgb(23, 47, 44);
        filter.FormattingEnabled = true;
        filter.MaxDropDownItems = 12;
        filter.Location = new Point(10, 9);
        filter.Name = "filter";
        filter.Size = new Size(212, 24);
        filter.TabIndex = 0;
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
        table.TabIndex = 2;
        table.Columns.AddRange(new DataGridViewColumn[] { colCode, colDate, colGame, colStaff, colQty, colPrice, colTotal, colEdit, colRemove });
        // colCode
        colCode.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCode.FillWeight = 89F;
        colCode.HeaderText = "Phiếu";
        colCode.MinimumWidth = 58;
        colCode.Name = "colCode";
        colCode.ReadOnly = true;
        colCode.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colDate
        colDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDate.FillWeight = 118F;
        colDate.HeaderText = "Ngày nhập";
        colDate.MinimumWidth = 58;
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        colDate.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colGame
        colGame.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colGame.FillWeight = 165F;
        colGame.HeaderText = "Tựa game";
        colGame.MinimumWidth = 58;
        colGame.Name = "colGame";
        colGame.ReadOnly = true;
        colGame.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colStaff
        colStaff.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colStaff.FillWeight = 100F;
        colStaff.HeaderText = "NV nhập";
        colStaff.MinimumWidth = 58;
        colStaff.Name = "colStaff";
        colStaff.ReadOnly = true;
        colStaff.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colQty
        colQty.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colQty.FillWeight = 78F;
        colQty.HeaderText = "Số hộp";
        colQty.MinimumWidth = 58;
        colQty.Name = "colQty";
        colQty.ReadOnly = true;
        colQty.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colPrice
        colPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPrice.FillWeight = 122F;
        colPrice.HeaderText = "Đơn giá";
        colPrice.MinimumWidth = 58;
        colPrice.Name = "colPrice";
        colPrice.ReadOnly = true;
        colPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colTotal
        colTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colTotal.FillWeight = 138F;
        colTotal.HeaderText = "Thành tiền";
        colTotal.MinimumWidth = 58;
        colTotal.Name = "colTotal";
        colTotal.ReadOnly = true;
        colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colEdit
        colEdit.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colEdit.FillWeight = 72F;
        colEdit.HeaderText = "";
        colEdit.MinimumWidth = 72;
        colEdit.Name = "colEdit";
        colEdit.ReadOnly = true;
        colEdit.SortMode = DataGridViewColumnSortMode.NotSortable;
        colEdit.Width = 72;
        // colRemove
        colRemove.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colRemove.FillWeight = 44F;
        colRemove.HeaderText = "";
        colRemove.MinimumWidth = 44;
        colRemove.Name = "colRemove";
        colRemove.ReadOnly = true;
        colRemove.SortMode = DataGridViewColumnSortMode.NotSortable;
        colRemove.Width = 44;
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
        counter.TabIndex = 3;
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
        prev.TabIndex = 4;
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
        position.TabIndex = 5;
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
        next.TabIndex = 6;
        // ImportsView
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 245);
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        Size = new Size(1074, 818);
        Name = "ImportsView";
        Controls.Add(lblTitle);
        Controls.Add(btnPrimary);
        Controls.Add(card);
        ((System.ComponentModel.ISupportInitialize)table).EndInit();
        frameFilter.ResumeLayout(false);
        frameQuery.ResumeLayout(false);
        frameQuery.PerformLayout();
        card.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private ActionButton btnPrimary;
    private Surface card;
    private Surface frameQuery;
    private TextBox query;
    private Surface frameFilter;
    private ComboBox filter;
    private DataTableView table;
    private DataGridViewTextBoxColumn colCode;
    private DataGridViewTextBoxColumn colDate;
    private DataGridViewTextBoxColumn colGame;
    private DataGridViewTextBoxColumn colStaff;
    private DataGridViewTextBoxColumn colQty;
    private DataGridViewTextBoxColumn colPrice;
    private DataGridViewTextBoxColumn colTotal;
    private DataGridViewTextBoxColumn colEdit;
    private DataGridViewTextBoxColumn colRemove;
    private Label counter;
    private ActionButton prev;
    private Label position;
    private ActionButton next;
}
