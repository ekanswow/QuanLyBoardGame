using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GUI;

public class CafeArt : Control
{
    [DefaultValue(ArtworkKind.Brand)]
    public ArtworkKind Kind { get; set; }

    public CafeArt()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        TabStop = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Kind == ArtworkKind.Brand) Art.Brand(g,ClientRectangle);
        else if (Kind == ArtworkKind.Scene) Art.Scene(g,ClientRectangle);
        else Art.Rings(g,Width*.53f,Height*.5f,Width*.345f);
    }
}

public enum ArtworkKind { Brand, Scene, Rings }

public class StockChart : Control
{
    private int ready = 28, active = 8, damaged = 2;
    public StockChart()
    {
        DoubleBuffered = ResizeRedraw = true;
        BackColor = White;
        TabStop = false;
    }

    internal void UpdateCounts(int available, int rented, int broken)
    {
        (ready, active, damaged) = (available, rented, broken);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var r = ClientRectangle;
        if (r.Width < 2 || r.Height < 2) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int total = ready + active + damaged;
        var parts = new[] { ("Sẵn sàng",ready,Hex("159675")), ("Đang thuê",active,Hex("6595DC")),
            ("Thiếu / hỏng",damaged,Hex("EF886E")) };
        int legend = Math.Min(P(34),Math.Max(P(22),(r.Height-P(55))/5));
        int top = 0, bottom = r.Height - 3*legend - P(19);
        int d = Math.Min(P(171),bottom-top-P(26));
        int cx = r.Width/2, cy = (top+bottom)/2;
        if (d > P(29))
        {
            var circle = new Rectangle(cx-d/2,cy-d/2,d,d);
            float angle = -90;
            using var pen = new Pen(Line,Math.Min(P(21),d/6f));
            g.DrawEllipse(pen,circle);
            foreach (var (_,count,color) in parts)
            {
                if (count == 0) continue;
                pen.Color = color;
                float sweep = 360f*count/total;
                g.DrawArc(pen,circle,angle, Math.Max(.1f,sweep - (count == total ? 0 : 2)));
                angle += sweep;
            }
            bool small = d < P(93);
            DrawText(g,total.ToString(),F(small ? 18 : 31,true),Ink,
                new Rectangle(0,cy-P(small ? 14 : 31),r.Width,P(small ? 28 : 39)),TextFormatFlags.HorizontalCenter);
            if (!small) DrawText(g,"hộp game",F(13),Muted,new Rectangle(0,cy+P(7),r.Width,P(22)),TextFormatFlags.HorizontalCenter);
        }
        foreach (var (label,count,color) in parts)
        {
            FillRound(g,color,new Rectangle(P(25),bottom+legend/2-P(5),P(10),P(10)),P(5));
            DrawText(g,label,F(14),Muted,new Rectangle(P(46),bottom,r.Width-P(100),legend));
            DrawText(g,count.ToString(),F(15,true),Ink,new Rectangle(r.Width-P(73),bottom,P(48),legend),TextFormatFlags.Right);
            bottom += legend;
        }

    }
}
