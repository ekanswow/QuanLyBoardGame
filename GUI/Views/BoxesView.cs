namespace GUI;

public partial class BoxesView : UserControl
{
    public BoxesView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Strong),
            (colGame, Look.Game),
            (colCategory, Look.Plain),
            (colStatus, Look.Tag),
            (colAction, Look.Action));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query, Filter: filter);
}
