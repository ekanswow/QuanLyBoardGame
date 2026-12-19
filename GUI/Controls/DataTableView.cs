using System.Drawing.Drawing2D;

namespace GUI;


public class DataTableView : DataGridView
{
    private readonly Dictionary<DataGridViewColumn, (int Index, Look Style)> mapping = [];
    private int hovered = -1, maxCount;
    private bool preview, showEmpty;

    public DataTableView()
    {
        DoubleBuffered = true;
        AutoGenerateColumns = false;
        DefaultCellStyle.Font = F(14);
        DefaultCellStyle.ForeColor = Ink;
        CellMouseEnter += (_,e) =>
        {
            if (hovered >= 0 && hovered < RowCount) InvalidateRow(hovered);
            hovered = e.RowIndex;
            if (hovered >= 0)
            {
                InvalidateRow(hovered);
                Cursor = e.ColumnIndex >= 0 && StyleAt(e.ColumnIndex) is Look.Action or Look.Remove
                    || preview ? Cursors.Hand : Cursors.Default;
            }
            else Cursor = Cursors.Default;
        };
        MouseLeave += (_,_) => { hovered = -1; Invalidate(); };
        CellClick += (_,e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || Rows[e.RowIndex].Tag is not Entry row) return;
            if (StyleAt(e.ColumnIndex) == Look.Remove) row.Remove?.Invoke();
            else if (preview || StyleAt(e.ColumnIndex) == Look.Action) row.Open?.Invoke();
        };
        CellDoubleClick += (_,e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !preview &&
                StyleAt(e.ColumnIndex) is not (Look.Remove or Look.Action))
                (Rows[e.RowIndex].Tag as Entry)?.Open?.Invoke();
        };
        KeyDown += (_,e) =>
        {
            if (e.KeyCode != Keys.Enter || CurrentRow?.Tag is not Entry row) return;
            e.SuppressKeyPress = true;
            if (StyleAt(CurrentCell!.ColumnIndex) == Look.Remove) row.Remove?.Invoke();
            else row.Open?.Invoke();
        };
    }

    // Cột và kích thước thuộc Designer. Liên kết theo đối tượng cột để giữ dữ liệu khi kéo đổi thứ tự.
    internal void Configure(bool isPreview, params (DataGridViewColumn Column, Look Style)[] columns)
    {
        preview = isPreview;
        for (int i = 0; i < columns.Length; i++)
            mapping[columns[i].Column] = (i, columns[i].Style);
    }

    private Look StyleAt(int index) => mapping.GetValueOrDefault(Columns[index]).Style;

    internal void Display(IEnumerable<Entry> entries, int highest = 0)
    {
        hovered = -1;
        maxCount = highest;
        Rows.Clear();
        foreach (var item in entries)
        {
            var cells = new object[Columns.Count];
            foreach (DataGridViewColumn column in Columns)
            {
                if (!mapping.TryGetValue(column, out var field)) continue;
                cells[column.Index] = field.Style switch
                {
                    Look.Action => item.Command,
                    Look.Remove => "Xóa",
                    _ => item.Cells[field.Index]
                };
            }
            var row = Rows[Rows.Add(cells)];
            row.Tag = item;
            for (int j = 0; j < cells.Length; j++) row.Cells[j].ToolTipText = cells[j]?.ToString() ?? "";
        }
        ClearSelection();
        showEmpty = RowCount == 0;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (showEmpty) DrawText(e.Graphics,"Không có dữ liệu phù hợp.",F(15),Muted,
            new Rectangle(0,ColumnHeadersHeight,Width,Math.Max(0,Height-ColumnHeadersHeight)),TextFormatFlags.HorizontalCenter);
    }

    protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
    {
        if (e.ColumnIndex < 0 || e.Graphics == null) { base.OnCellPainting(e); return; }
        e.Handled = true;
        var g = e.Graphics;
        var bounds = e.CellBounds;
        if (bounds.Width < 2 || bounds.Height < 2) return;
        var saved = g.Save();
        g.SetClip(bounds,CombineMode.Intersect);
        g.SmoothingMode = SmoothingMode.None;
        bool head = e.RowIndex < 0;
        bool selected = !head && e.State.HasFlag(DataGridViewElementStates.Selected);
        using var brush = new SolidBrush(head ? Paper : selected ? Hex("ECF8F2") : e.RowIndex == hovered ? Hex("F5FBF8") : White);
        g.FillRectangle(brush,bounds);
        using var line = new Pen(Hex("ECF0EE"));
        g.DrawLine(line, bounds.X,bounds.Bottom-1,bounds.Right,bounds.Bottom-1);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var style = StyleAt(e.ColumnIndex);
        string title = Columns[e.ColumnIndex].HeaderText;
        var value = e.FormattedValue?.ToString() ?? "";
        bool narrow = Width < P(preview ? 570 : 870);
        int pad = P(narrow ? 5 : preview ? 8 : 11);
        var area = Rectangle.Inflate(bounds,-pad,0);
        if (area.Width <= 0) { g.Restore(saved); return; }
        if (head)
        {
            DrawText(g,title,F(narrow ? 12 : 13,true),Muted,area,style == Look.Action ? TextFormatFlags.HorizontalCenter : 0);
            g.Restore(saved);
            return;
        }
        var center = bounds.Top+bounds.Height/2;
        var color = Ink;
        var font = F(narrow ? 13 : 14);
        if (narrow && title is "Hạn trả" or "Ngày nhập" && value.Length == 10) value = value.Remove(6,2);
        switch (style)
        {
            case Look.Strong:
                font = F(14,true);
                break;
            case Look.Avatar:
            case Look.Game:
                int index = value.Sum(c => c) % 5;
                var (bg,fg) = new[] { (Mint,Green),(Cream,Amber),(Lilac,Violet),(Sky,Blue),(Rose,Red) }[index];
                if (area.Width > P(preview ? 134 : 151))
                {
                    var badge = new Rectangle(area.X,center-P(16),P(32),P(32));
                    FillRound(g,bg,badge,P(style == Look.Avatar ? 16 : 9));
                    if (style == Look.Avatar) DrawText(g,Initials(value),F(12,true),fg,badge,TextFormatFlags.HorizontalCenter);
                    else
                    {
                        string[] symbols = ["\uE80F","\uE734","\uE7B8","\uE8F1","\uE7C1"];
                        DrawText(g,symbols[index],Icons(16),fg,badge,TextFormatFlags.HorizontalCenter);
                    }
                    area.X += P(41); area.Width -= P(41);
                }
                font = F(14,true);
                break;
            case Look.Tag:
            case Look.Delay:
                var tone = style == Look.Delay ? (bg:Rose,fg:Red) : Tone(value);
                int width = Math.Min(bounds.Width-P(6),TextRenderer.MeasureText(value,F(13,true)).Width+P(14));
                area = new Rectangle(Math.Min(area.X,bounds.Right-width-P(3)),center-P(13),width,P(26));
                FillRound(g,tone.bg,area,P(13));
                DrawText(g,value,F(13,true),tone.fg,area,TextFormatFlags.HorizontalCenter);
                g.Restore(saved);
                return;
            case Look.Rank:
                area = new Rectangle(area.X,center-P(15),P(30),P(30));
                FillRound(g,value switch { "1" => Sun,"2" => Line,"3" => Hex("F9D2BA"),_ => Paper },area,P(9));
                DrawText(g,value,F(14,true),Ink,area,TextFormatFlags.HorizontalCenter);
                g.Restore(saved);
                return;
            case Look.Count:
                if (maxCount > 0 && int.TryParse(value,out var count) && area.Width > P(68))
                {
                    var track = new Rectangle(area.X+P(36),center-P(4),area.Width-P(36),P(8));
                    FillRound(g,Mint,track,P(4));
                    track.Width = Math.Max(P(4),track.Width * count/maxCount);
                    FillRound(g,Green,track,P(4));
                }
                color = Green;
                font = F(15,true);
                break;
            case Look.Action:
                area = new Rectangle(bounds.X+P(3),center-P(16),bounds.Width-P(6),P(32));
                FillRound(g,value == "Trả game" ? Mint : Hex("EFF6F3"),area,P(8));
                DrawText(g,value,F(13,true),Green,area,TextFormatFlags.HorizontalCenter);
                g.Restore(saved);
                return;
            case Look.Remove:
                DrawText(g,"\uE74D",Icons(16),Red,bounds,TextFormatFlags.HorizontalCenter);
                g.Restore(saved);
                return;
        }
        DrawText(g,value,font,color,area);
        g.Restore(saved);
    }
}

internal enum Look { Plain, Strong, Tag, Avatar, Game, Rank, Count, Delay, Action, Remove }
internal record Entry(string[] Cells, Action? Open = null, string Command = "", Action? Remove = null);
