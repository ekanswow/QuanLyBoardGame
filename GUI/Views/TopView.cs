namespace GUI;

public partial class TopView : UserControl
{
    public TopView()
    {
        InitializeComponent();
        table.Configure(false,
            (colRank, Look.Rank),
            (colGame, Look.Game),
            (colCategory, Look.Plain),
            (colPublisher, Look.Plain),
            (colCount, Look.Count));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Month: month, Year: year, Limit: limit);
}
