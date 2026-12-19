using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GUI;

public class ActionButton : Button
{
    private bool hover, down;
    [DefaultValue("")]
    public string Glyph { get; set; } = "";
    [DefaultValue(false)]
    public bool LeftAligned { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Badge { get; set; }
    [DefaultValue(10)]
    public int Corners { get; set; } = 10;
    [DefaultValue(16)]
    public int GlyphSize { get; set; } = 16;
    [DefaultValue(typeof(Color), "")]
    public Color BorderColor { get; set; } = Color.Empty;

    public ActionButton()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseDownBackColor = FlatAppearance.MouseOverBackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        BackColor = Green;
        ForeColor = White;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    private void PaintSurface(PaintEventArgs e)
    {
        // ButtonBase không luôn xóa bộ đệm khi nút phẳng hoàn toàn trong suốt.
        // Vẽ đúng nền của tấm chứa trước khi vẽ góc bo và trạng thái di chuột.
        if (Parent is Surface panel && panel is HeroPanel)
        {
            var saved = e.Graphics.Save();
            e.Graphics.TranslateTransform(-Left, -Top);
            using var background = new PaintEventArgs(e.Graphics, Bounds);
            InvokePaint(panel, background);
            e.Graphics.Restore(saved);
        }
        else e.Graphics.Clear(Parent is Surface flat ? flat.Fill : Parent?.BackColor ?? Paper);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        PaintSurface(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color bg = Enabled ? BackColor : Paper;
        Color fg = Enabled ? ForeColor : Muted;
        if (Enabled && (hover || down))
        {
            bg = BackColor.A == 0 ? Color.FromArgb(down ? 38 : 24, ForeColor)
                : BackColor.GetBrightness() < 0.5f ? ControlPaint.Light(BackColor, down ? .22f : .12f)
                : BackColor == White ? Paper : ControlPaint.Dark(BackColor, down ? .15f : .05f);
        }
        FillRound(g, bg, new Rectangle(1,1,Width-2,Height-2), P(Corners),
            Focused && ShowFocusCues ? fg : BorderColor.IsEmpty ? null : BorderColor);
        int w = Text.Length == 0 ? 0 : TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
        int glyphWidth = Glyph.Length == 0 ? 0 : P(GlyphSize + 3);
        int offset = glyphWidth + (glyphWidth > 0 && w > 0 ? P(9) : 0);
        int x = LeftAligned ? P(14) : Math.Max(P(2), (Width - w - offset) / 2);
        if (glyphWidth > 0)
            DrawText(g, Glyph, Icons(GlyphSize), fg, new Rectangle(x, 0, glyphWidth, Height), TextFormatFlags.HorizontalCenter);
        if (w > 0) DrawText(g, Text, Font, fg, new Rectangle(x+offset, 0, Width-x-offset-P(2), Height));
        if (Badge != null)
        {
            var b = new Rectangle(Width-P(39), (Height-P(21))/2, P(27), P(21));
            FillRound(g, Hex("FFAE91"), b, P(10));
            DrawText(g, Badge, F(12,true), Deep, b, TextFormatFlags.HorizontalCenter);
        }
    }
}
