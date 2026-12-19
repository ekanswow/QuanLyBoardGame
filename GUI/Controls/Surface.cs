using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GUI;

public class Surface : Panel
{
    [DefaultValue(typeof(Color), "White")]
    public Color Fill { get; set; } = Color.White;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor { get; set; } = Line;
    [DefaultValue(16)]
    public int Radius { get; set; } = 16;
    [DefaultValue("")]
    public string Glyph { get; set; } = "";

    public Surface()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
        Margin = Padding.Empty;
    }

    protected override void OnEnter(EventArgs e) { base.OnEnter(e); Invalidate(); }
    protected override void OnLeave(EventArgs e) { base.OnLeave(e); Invalidate(); }
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (Controls.Count == 1 && Controls[0] is TextBoxBase or ComboBox or NumericUpDown)
        {
            Controls[0].Focus();
            if (Controls[0] is ComboBox combo) combo.DroppedDown = true;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 3 || Height < 3) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(1, 1, Width - 2, Height - 2);
        Color? edge = BorderColor.IsEmpty ? null : BorderColor;
        if (ContainsFocus && BorderColor == Hex("CEDDD7")) edge = Green;
        FillRound(g, Fill, r, P(Radius), edge);
        if (Glyph.Length > 0)
            DrawText(g,Glyph,Icons(17),Muted,new Rectangle(P(10),0,P(28),r.Height),TextFormatFlags.HorizontalCenter);
        var saved = g.Save();
        using var path = Round(r, P(Radius));
        g.SetClip(path, CombineMode.Intersect);
        PaintContent(g, r);
        g.Restore(saved);
    }

    protected virtual void PaintContent(Graphics g, Rectangle r) { }
}

public class HeroPanel : Surface
{
    protected override void PaintContent(Graphics g, Rectangle r)
    {
        using var gradient = new LinearGradientBrush(r, Hex("095B4D"), Hex("158167"), 17f);
        g.FillRectangle(gradient,r);
        Art.Rings(g,r.Width*.81f,r.Height*.42f,r.Height*.77f);
        float sceneWidth = Math.Min(r.Width*.49f,P(486));
        Art.Scene(g,new RectangleF(r.Width-sceneWidth-P(12),-P(2),sceneWidth,r.Height+P(5)));
    }
}
