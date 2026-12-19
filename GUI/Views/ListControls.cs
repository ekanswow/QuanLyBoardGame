namespace GUI;

// Các trang có bố cục Designer riêng, dùng chung bộ lọc và phân trang.
internal record ListControls(UserControl View, DataTableView Table, Button Primary,
    Button Previous, Button Next, Label Counter, Label Position, TextBox? Query = null,
    ComboBox? Filter = null, ComboBox? Month = null, ComboBox? Year = null,
    NumericUpDown? Limit = null, DataGridViewColumn? Secondary = null);
