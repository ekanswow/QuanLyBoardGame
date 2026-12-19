namespace GUI;

public partial class CategoriesView : UserControl
{
    public CategoriesView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Plain),
            (colName, Look.Strong),
            (colDescription, Look.Plain),
            (colGameCount, Look.Plain),
            (colEdit, Look.Action),
            (colRemove, Look.Remove));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query);
}
