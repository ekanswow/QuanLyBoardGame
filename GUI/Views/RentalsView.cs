namespace GUI;

public partial class RentalsView : UserControl
{
    public RentalsView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Strong),
            (colMember, Look.Plain),
            (colGame, Look.Strong),
            (colBox, Look.Plain),
            (colDue, Look.Plain),
            (colStatus, Look.Tag),
            (colAction, Look.Action));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query, Filter: filter);
}
