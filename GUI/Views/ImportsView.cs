namespace GUI;

public partial class ImportsView : UserControl
{
    public ImportsView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Plain),
            (colDate, Look.Plain),
            (colGame, Look.Strong),
            (colStaff, Look.Plain),
            (colQty, Look.Plain),
            (colPrice, Look.Plain),
            (colTotal, Look.Strong),
            (colEdit, Look.Action),
            (colRemove, Look.Remove));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query, Filter: filter, Secondary: colStaff);
}
