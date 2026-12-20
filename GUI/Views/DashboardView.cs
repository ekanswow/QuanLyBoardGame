namespace GUI;

public partial class DashboardView : UserControl
{
    private List<RentalTicket> rentals = [];

    public DashboardView()
    {
        InitializeComponent();
        table.Configure(true,
            (colGame, Look.Game),
            (colMember, Look.Plain),
            (colDue, Look.Plain),
            (colStatus, Look.Tag));
    }

    internal void Connect(MainForm shell, Staff staff)
    {
        lblWelcome.Text = $"Xin chào, {staff.TenNhanVien.Split(' ', StringSplitOptions.RemoveEmptyEntries).Last()}!";
        btnRent.Click += async (_, _) => await shell.NewRentalAsync();
        btnReturn.Click += async (_, _) => await shell.NavigateAsync(Page.Rentals, "Chưa trả");
        btnRefresh.Click += async (_, _) => await shell.NavigateAsync(Page.Home);
        btnViewAll.Click += async (_, _) => await shell.NavigateAsync(Page.Rentals);
        btnViewBoxes.Click += async (_, _) => await shell.NavigateAsync(Page.Boxes);
        Link(statGames, Violet, async () => await shell.NavigateAsync(Page.Games));
        Link(statReady, Green, async () => await shell.NavigateAsync(Page.Boxes, "Sẵn sàng"));
        Link(statActive, Blue, async () => await shell.NavigateAsync(Page.Rentals, "Chưa trả"));
        Link(statLate, Red, async () => await shell.NavigateAsync(Page.Overdue));
        table.SizeChanged += (_, _) => DisplayRecent();
        ConfigureLayout();
    }

    private static void Link(Surface card, Color accent, Action open)
    {
        void Attach(Control c)
        {
            c.Click += (_, _) => open();
            c.MouseEnter += (_, _) => { card.BorderColor = accent; card.Invalidate(); };
            c.MouseLeave += (_, _) => { card.BorderColor = Line; card.Invalidate(); };
            foreach (Control child in c.Controls) Attach(child);
        }
        Attach(card);
        card.KeyDown += (_, e) => { if (e.KeyCode is Keys.Enter or Keys.Space) open(); };
    }

    internal async Task RefreshDataAsync(Cafe cafe)
    {
        var date = DateTime.Now.ToString("dddd, dd 'tháng' MM, yyyy");
        lblDate.Text = char.ToUpper(date[0]) + date[1..];
        var boxes = await cafe.Boxes.GetAllAsync();
        int ready = boxes.Count(x => x.TinhTrang == GameBoxStatus.NguyenVen);
        int active = boxes.Count(x => x.TinhTrang == GameBoxStatus.DangChoThue);
        rentals = await cafe.Rentals.GetAllAsync();
        int overdue = rentals.Count(t => RentalLabel(t) == "Quá hạn");
        int today = rentals.Count(t => RentalLabel(t) == "Đến hạn");
        lblDue.Text = $"{today} phiếu đến hạn hôm nay và {overdue} phiếu quá hạn.";
        lblGamesCount.Text = (await cafe.Games.GetAllAsync()).Count.ToString();
        lblReadyCount.Text = ready.ToString();
        lblActiveCount.Text = active.ToString();
        lblLateCount.Text = overdue.ToString();
        chart.UpdateCounts(ready, active, boxes.Count - ready - active);
        DisplayRecent();
    }

    private void DisplayRecent()
    {
        int count = Math.Max(1, (table.Height - table.ColumnHeadersHeight) / table.RowTemplate.Height);
        table.Display(rentals.Take(count).Select(t => new Entry([t.GameBox!.BoardGame!.TenTuaGame, t.Member!.HoTen,
            t.HanTra.ToString("dd/MM/yyyy"), RentalLabel(t)], async () =>
        {
            if (FindForm() is MainForm form) await form.RentalDetailsAsync(t);
        })));
    }

    private void ConfigureLayout()
    {
        var originalSize = Size;
        var heroHeight = hero.Height;
        var originalBanner = hero.Controls.Cast<Control>().Select(c => (Item: c, c.Top)).ToArray();
        var cards = new[] { statGames, statReady, statActive, statLate }
            .Select(c => (Item: c, c.Bounds)).ToArray();
        var iconLabels = new[] { arrowGames, arrowReady, arrowActive, arrowLate };
        var cardLabels = new[] { lblGames, lblReady, lblActive, lblLate, lblGamesCount, lblReadyCount, lblActiveCount, lblLateCount }
            .Select(c => (Item: c, c.Left, c.Top, c.Width, c.Font, ParentWidth: c.Parent!.Width)).ToArray();
        var icons = new[] { statGamesIcon, statReadyIcon, statActiveIcon, statLateIcon }
            .Select(c => (Item: c, c.Bounds)).ToArray();
        var left = recent.Bounds;
        var right = inventory.Bounds;
        void Fit()
        {
            if (Width <= 0 || Height <= 0) return;
            int shrink = Math.Clamp((originalSize.Height - Height) / 3, 0, P(50));
            int cardShrink = Math.Clamp((originalSize.Height - Height) / 8, 0, P(24));
            hero.Height = heroHeight - shrink;
            foreach (var i in originalBanner) i.Item.Top = i.Top - shrink / 2;
            int offset = shrink + cardShrink;
            double scale = (double)Width / originalSize.Width;
            foreach (var (card, b) in cards)
                card.SetBounds((int)Math.Round(b.X * scale), b.Y - shrink, (int)Math.Round(b.Width * scale), b.Height - cardShrink);
            bool compact = Width < P(910);
            foreach (var i in icons)
                i.Item.SetBounds(i.Bounds.Left - (compact ? P(7) : 0), i.Bounds.Top - cardShrink / 2 + (compact ? P(4) : 0),
                    i.Bounds.Width - (compact ? P(8) : 0), i.Bounds.Height - (compact ? P(8) : 0));
            foreach (var i in cardLabels)
            {
                int x = i.Left - (compact ? P(21) : 0);
                int width = compact ? i.Item.Parent!.Width - x - P(3) : i.Width + i.Item.Parent!.Width - i.ParentWidth;
                i.Item.Font = compact && i.Font.SizeInPoints <= 11 ? F(13, true) : i.Font;
                i.Item.SetBounds(x, i.Top - cardShrink / 2, width, i.Item.Height);
            }
            foreach (var icon in iconLabels) icon.Visible = !compact;
            int dx = Width - originalSize.Width;
            int dy = Height - originalSize.Height;
            int chartDelta = Math.Clamp((int)(dx * .31), -P(110), P(95));
            recent.SetBounds(left.X, left.Y - offset, left.Width + dx - chartDelta, left.Height + dy + offset);
            inventory.SetBounds(right.X + dx - chartDelta, right.Y - offset, right.Width + chartDelta, right.Height + dy + offset);
        }
        Resize += (_, _) => Fit();
        Fit();
    }
}
