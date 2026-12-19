namespace GUI;

public class CoverPanel : Panel
{
    public CoverPanel() => DoubleBuffered = ResizeRedraw = true;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Art.Rings(e.Graphics,Width*.53f,Height*.5f,Width*.345f);
    }
}
