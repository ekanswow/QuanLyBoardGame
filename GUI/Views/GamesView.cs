namespace GUI;

public partial class GamesView : UserControl
{
    public GamesView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Plain),
            (colGame, Look.Game),
            (colCategory, Look.Plain),
            (colPublisher, Look.Plain),
            (colAuthor, Look.Plain),
            (colQty, Look.Plain),
            (colEdit, Look.Action),
            (colRemove, Look.Remove));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query, Filter: filter, Secondary: colAuthor);
}
