namespace GUI;

partial class CategoriesView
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
        table = new DataTableView();
        colCode = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colDescription = new DataGridViewTextBoxColumn();
        colGameCount = new DataGridViewTextBoxColumn();
        colEdit = new DataGridViewTextBoxColumn();
        colRemove = new DataGridViewTextBoxColumn();
        counter = new Label();
        prev = new ActionButton();
        position = new Label();
        next = new ActionButton();
        card.SuspendLayout();
        frameQuery.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)table).BeginInit();
        SuspendLayout();
        // lblTitle
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoEllipsis = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 19.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 47, 44);
        lblTitle.Text = "Thể loại";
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
        btnPrimary.Text = "Thêm thể loại";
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
        frameQuery.Size = new Size(1034, 42);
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
        query.PlaceholderText = "Tìm mã, tên thể loại, mô tả…";
        query.Location = new Point(43, 11);
        query.Name = "query";
        query.Size = new Size(979, 20);
        query.TabIndex = 0;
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
        table.TabIndex = 1;
        table.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colDescription, colGameCount, colEdit, colRemove });
        // colCode
        colCode.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCode.FillWeight = 88F;
        colCode.HeaderText = "Mã";
        colCode.MinimumWidth = 58;
        colCode.Name = "colCode";
        colCode.ReadOnly = true;
        colCode.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colName
        colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colName.FillWeight = 180F;
        colName.HeaderText = "Tên thể loại";
        colName.MinimumWidth = 58;
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colDescription
        colDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDescription.FillWeight = 380F;
        colDescription.HeaderText = "Mô tả";
        colDescription.MinimumWidth = 58;
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        colDescription.SortMode = DataGridViewColumnSortMode.NotSortable;
        // colGameCount
        colGameCount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colGameCount.FillWeight = 86F;
        colGameCount.HeaderText = "Số tựa";
        colGameCount.MinimumWidth = 58;
        colGameCount.Name = "colGameCount";
        colGameCount.ReadOnly = true;
        colGameCount.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        counter.TabIndex = 2;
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
        prev.TabIndex = 3;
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
        position.TabIndex = 4;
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
        next.TabIndex = 5;
        // CategoriesView
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 245);
        Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        Size = new Size(1074, 818);
        Name = "CategoriesView";
        Controls.Add(lblTitle);
        Controls.Add(btnPrimary);
        Controls.Add(card);
        ((System.ComponentModel.ISupportInitialize)table).EndInit();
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
    private DataTableView table;
    private DataGridViewTextBoxColumn colCode;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colDescription;
    private DataGridViewTextBoxColumn colGameCount;
    private DataGridViewTextBoxColumn colEdit;
    private DataGridViewTextBoxColumn colRemove;
    private Label counter;
    private ActionButton prev;
    private Label position;
    private ActionButton next;
}
