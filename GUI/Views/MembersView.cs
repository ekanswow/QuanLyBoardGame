namespace GUI;

public partial class MembersView : UserControl
{
    public MembersView()
    {
        InitializeComponent();
        table.Configure(false,
            (colCode, Look.Plain),
            (colName, Look.Avatar),
            (colPhone, Look.Plain),
            (colTier, Look.Tag),
            (colActive, Look.Plain),
            (colEdit, Look.Action),
            (colRemove, Look.Remove));
    }

    internal ListControls Bind() => new(this, table, btnPrimary, prev, next, counter, position,
        Query: query, Filter: filter);
}
