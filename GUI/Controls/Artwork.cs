using System.Drawing.Drawing2D;

namespace GUI;

// Hình minh họa vẽ trực tiếp theo kích thước cửa sổ, không phụ thuộc tệp ảnh.
internal static class Art
{
    internal static void Logo(Graphics g, Rectangle bounds)
    {
        var state = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TranslateTransform(bounds.X + bounds.Width / 2f, bounds.Y + bounds.Height / 2f);
        g.ScaleTransform(bounds.Width/50f,bounds.Height/50f);
        g.RotateTransform(-13);
        FillRound(g, Sun, new RectangleF(-20,-20,40,40), 10);
        using var dots = new SolidBrush(Deep);
        foreach (var (x,y) in new[] { (-9,-9), (9,-9), (0,0), (-9,9), (9,9) })
            g.FillEllipse(dots, x-3.3f,y-3.3f,6.6f,6.6f);
        g.Restore(state);
    }

    internal static void Brand(Graphics g, Rectangle r)
    {
        Logo(g, new Rectangle(r.Left,r.Top,P(46),P(46)));
        DrawText(g,"DiceHub", F(25, heavy:true),White,new Rectangle(r.Left+P(56),r.Top,P(116),P(29)));
        DrawText(g,"BOARD GAME CAFÉ",F(10,true),Lime,new Rectangle(r.Left+P(57),r.Top+P(30),P(125),P(15)));
    }

    internal static void Scene(Graphics g, RectangleF area)
    {
        var state = g.Save();
        float factor = Math.Min(area.Width / 460, area.Height / 230);
        g.TranslateTransform(area.X+(area.Width-factor*460)/2,area.Y+(area.Height-factor*230)/2);
        g.ScaleTransform(factor, factor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new Pen(Color.FromArgb(124,Lime),1.8f) { DashPattern = [4f,5f], DashCap = DashCap.Round };
        g.DrawBezier(path, -18,174, -9,58, 110,175, 140,63);
        g.DrawBezier(path, 275,145, 411,250, 398,45, 484,82);
        using var shadow = new SolidBrush(Color.FromArgb(72,Hex("001D18")));
        g.FillEllipse(shadow, 78,171,310,36);
        void Star(float x, float y, float size, Color color)
        {
            using var b = new SolidBrush(color);
            using var p = new GraphicsPath();
            p.AddBezier(x,y-size,x+size*.1f,y-size*.25f,x+size*.25f,y-size*.1f,x+size,y);
            p.AddBezier(x+size,y,x+size*.25f,y+size*.1f,x+size*.1f,y+size*.25f,x,y+size);
            p.AddBezier(x,y+size,x-size*.1f,y+size*.25f,x-size*.25f,y+size*.1f,x-size,y);
            p.AddBezier(x-size,y,x-size*.25f,y-size*.1f,x-size*.1f,y-size*.25f,x,y-size);
            g.FillPath(b,p);
        }
        void Card(float x, float y, float angle, Color c, Color c2)
        {
            var s = g.Save();
            g.TranslateTransform(x,y);
            g.RotateTransform(angle);
            FillRound(g, shadow.Color,new RectangleF(-44,-65,96,139),12);
            FillRound(g,c,new RectangleF(-48,-70,96,139),12);
            using var edge = Round(new RectangleF(-41,-63,82,125),7);
            using var pen = new Pen(c2,2);
            g.DrawPath(pen,edge);
            Star(-29,-51,6,c2); Star(29,51,6,c2);
            Star(0,0,31,c2);
            g.DrawEllipse(pen,-31,-31,62,62);
            g.Restore(s);
        }
        Card(242,97,-13,Hex("FFCC68"),Hex("F39744"));
        Card(308,103,18,Hex("FF8865"),Hex("FFE4AD"));
        void Pawn(float x, float y, float scale)
        {
            var s = g.Save();
            g.TranslateTransform(x,y); g.ScaleTransform(scale,scale);
            using var baseColor = new SolidBrush(Hex("27947E"));
            using var mid = new SolidBrush(Hex("54D4A8"));
            using var top = new SolidBrush(Hex("BCF7CF"));
            g.FillEllipse(shadow,-49,14,99,22);
            FillRound(g,baseColor.Color,new RectangleF(-44,-1,88,25),11);
            g.FillEllipse(baseColor,-44,4,88,26);
            g.FillEllipse(mid,-44,-11,88,30);
            using var body = new GraphicsPath();
            body.AddBezier(-14,-58,-14,-21,-39,-16,-35,-1);
            body.AddBezier(-35,-1,-33,12,33,12,35,-1);
            body.AddBezier(35,-1,39,-16,14,-21,14,-58);
            body.CloseFigure();
            g.FillPath(baseColor,body);
            using var light = new GraphicsPath();
            light.AddBezier(-13,-52,-14,-28,-42,-6,-31,0);
            light.AddBezier(-31,0,-24,9,-9,9,5,6);
            light.AddBezier(5,6,16,3,0,-35,4,-52);
            g.FillPath(mid,light);
            g.FillEllipse(baseColor,-22,-55,44,15);
            g.FillEllipse(top,-22,-59,44,14);
            g.FillEllipse(baseColor,-29,-108,58,58);
            g.FillEllipse(mid,-29,-108,53,51);
            g.FillEllipse(top,-20,-100,17,12);
            g.Restore(s);
        }
        Pawn(349,172,.85f);
        void Die(float x, float y, float zoom, float rotation)
        {
            var s = g.Save();
            g.TranslateTransform(x,y);
            g.RotateTransform(rotation);
            g.ScaleTransform(zoom,zoom);
            void Face(Color color, PointF[] pts)
            {
                using var fill = new SolidBrush(color);
                using var outline = new Pen(color, 12) { LineJoin = LineJoin.Round };
                g.DrawPolygon(outline,pts);
                g.FillPolygon(fill,pts);
            }
            Face(Hex("D7DDC9"),[new(-66,-29),new(0,1),new(0,73),new(-66,41)]);
            Face(Hex("97C5B2"),[new(0,1),new(66,-29),new(66,41),new(0,73)]);
            Face(Hex("FFFAE5"),[new(-66,-29),new(0,-61),new(66,-29),new(0,3)]);
            using var pip = new SolidBrush(Deep);
            void Dot(int dx, int dy, float angle, float w, float h)
            {
                var a = g.Save(); g.TranslateTransform(dx,dy); g.RotateTransform(angle);
                g.FillEllipse(pip,-w/2,-h/2,w,h); g.Restore(a);
            }
            Dot(0,-29,0,23,13);
            foreach (var (dx,dy) in new[] { (-52,0),(-52,38),(-31,28),(-11,20),(-11,58) })
                Dot(dx,dy,-22,13,18);
            Dot(22,49,22,14,18); Dot(54,-1,22,14,18);
            g.Restore(s);
        }
        Die(181,121,1.02f,-10);
        Die(259,163,.59f,12);
        Star(90,56,15,Sun);
        Star(114,28,7,Lime);
        Star(403,124,13,Sun);
        Star(378,52,9,Lime);
        Star(59,160,8,Lime);
        using var yellow = new SolidBrush(Sun);
        g.FillEllipse(yellow, 32, 89, 8, 8);
        g.FillEllipse(yellow, 398, 181, 7, 7);
        g.Restore(state);
    }

    internal static void Rings(Graphics g, float x, float y, float unit)
    {
        using var line = new Pen(Color.FromArgb(24, Lime), 1.25f);
        using var tint = new SolidBrush(Color.FromArgb(13,Lime));
        g.FillEllipse(tint, x-unit, y-unit, unit*2, unit*2);
        for (int i = 0; i < 3; i++)
        {
            var r = unit * (1 + i * .16f);
            g.DrawEllipse(line,x-r,y-r,2*r,2*r);
        }
    }
}
