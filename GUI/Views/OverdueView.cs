namespace GUI;

public partial class OverdueView : UserControl
{
    public OverdueView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Plain),
            (colMember, Look.Strong),
            (colTier, Look.Tag),
            (colPhone, Look.Plain),
            (colGame, Look.Plain),
            (colDue, Look.Plain),
            (colDelay, Look.Delay),
            (colAction, Look.Action));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query, Filter: filter, Secondary: colPhone);
}
