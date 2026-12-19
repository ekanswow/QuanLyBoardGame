using System.Drawing.Drawing2D;
using System.Globalization;

namespace GUI;

internal static class Ui
{
    internal static readonly Color Pine = Hex("103C36"), Deep = Hex("103831"), Green = Hex("08775F"),
        Mint = Hex("DDF6E9"), Lime = Hex("BBF4CF"), Sun = Hex("FFCE69"), Ink = Hex("172F2C"),
        Muted = Hex("607774"), Line = Hex("DFE8E4"), Paper = Hex("F4F7F5"), White = Color.White,
        Red = Hex("BE4136"), Rose = Hex("FFE9E5"), Amber = Hex("925601"), Cream = Hex("FFF2D3"),
        Blue = Hex("295EAA"), Sky = Hex("E5F0FF"), Lilac = Hex("F0EAFF"), Violet = Hex("7055A9");
    internal static Color Hex(string value) => Color.FromArgb(Convert.ToInt32(value, 16) | unchecked((int)0xff000000));

    private static readonly Dictionary<(int, string, bool),Font> fonts = [];
    internal static readonly float Scale = GetScale();
    private static float GetScale()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        var bounds = Screen.PrimaryScreen!.WorkingArea;
        return Math.Min(g.DpiX / 96f, Math.Min(bounds.Width / 990f, bounds.Height / 650f));
    }
    internal static int P(float units) => (int)Math.Round(units * Scale);
    internal static int Units(int pixels) => (int)Math.Round(pixels / Scale);
    internal static Font F(int size = 14, bool bold = false, string? family = null, bool heavy = false)
    {
        family ??= bold ? "Segoe UI Semibold" : "Segoe UI";
        if (!fonts.TryGetValue((size, family, heavy), out var font))
        {
            font = new Font(family, P(size), heavy ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
            fonts.Add((size, family, heavy), font);
        }
        return font;
    }
    internal static Font Icons(int size) => F(size, family: "Segoe MDL2 Assets");
    internal static void DrawText(Graphics g, string text, Font font, Color color, Rectangle rect,
        TextFormatFlags alignment = TextFormatFlags.Left) =>
        TextRenderer.DrawText(g, text, font, rect, color, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | alignment);

    internal static GraphicsPath Round(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 1) { path.AddRectangle(r); return path; }
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
    internal static void FillRound(Graphics g, Color color, RectangleF rect, float radius, Color? border = null)
    {
        using var path = Round(rect, radius);
        using var brush = new SolidBrush(color);
        g.FillPath(brush, path);
        if (border.HasValue)
        {
            using var pen = new Pen(border.Value, Math.Max(1, P(1)));
            g.DrawPath(pen, path);
        }
    }
    internal static string Initials(string text)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length == 0 ? "" : (words.Length == 1 ? words[0][..1] : $"{words[0][0]}{words[^1][0]}").ToUpperInvariant();
    }
    internal static bool Matches(string? term, params string?[] fields)
    {
        if (string.IsNullOrWhiteSpace(term)) return true;
        static string Fold(string s) => new(s.Replace('đ','d').Replace('Đ','D')
            .Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        var query = Fold(term.Trim());
        return fields.Any(f => f != null && Fold(f).Contains(query,StringComparison.OrdinalIgnoreCase));
    }
    internal static string Money(decimal amount) => amount.ToString("#,0.##", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
    internal static string NextId(string prefix, IEnumerable<string> existing, int digits = 3)
    {
        var used = existing.ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (int i = 1; ; i++)
        {
            string id = prefix + i.ToString("D" + digits);
            if (!used.Contains(id)) return id;
        }
    }
    internal static string RentalLabel(RentalTicket t) => t.TinhTrang == RentalStatus.DaTra ? "Đã trả"
        : t.HanTra.Date < DateTime.Today ? "Quá hạn" : t.HanTra.Date == DateTime.Today ? "Đến hạn" : "Đang thuê";
    internal static string BoxLabel(GameBox box) => box.TinhTrang switch
    {
        GameBoxStatus.NguyenVen => "Sẵn sàng", GameBoxStatus.DangChoThue => "Đang thuê", _ => "Thiếu / hỏng"
    };
    internal static (Color bg, Color fg) Tone(string label) => label switch
    {
        "Đã trả" or "Sẵn sàng" => (Mint, Green),
        "Quá hạn" or "Thiếu / hỏng" => (Rose, Red),
        "Đến hạn" => (Cream, Amber),
        "Sinh viên" => (Lilac,Violet),
        "Thường" => (Paper,Muted),
        _ => (Sky,Blue)
    };
}
