namespace GUI;

public partial class MainForm : Form
{
    private readonly Cafe cafe = null!;
    private readonly Staff staff = null!;
    private readonly ToolTip tips = new();
    private readonly System.Windows.Forms.Timer dismiss = new() { Interval = 3200 };
    private Page current;
    private UserControl? activeView;
    private bool isNavigating;
    internal bool SignedOut { get; private set; }

    public MainForm()
    {
        InitializeComponent();
        DoubleBuffered = true;
        Disposed += (_, _) =>
        {
            dismiss.Dispose();
            tips.Dispose();
            if (!dashboard.IsDisposed) dashboard.Dispose();
        };
    }

    internal MainForm(Cafe cafe, Staff staff) : this()
    {
        this.cafe = cafe;
        this.staff = staff;
        lblInitials.Text = Initials(staff.TenNhanVien);
        lblStaff.Text = staff.TenNhanVien;
        lblStaffId.Text = staff.MaNhanVien;
        tips.SetToolTip(btnLogout, "Đăng xuất");
        toast.Click += (_, _) => toast.Hide();
        dismiss.Tick += (_, _) => { toast.Hide(); dismiss.Stop(); };
        foreach (var (button, page) in MenuItems())
            button.Click += async (_, _) => await NavigateAsync(page);
        ConfigureCompactMenu();
        var area = Screen.PrimaryScreen!.WorkingArea;
        MinimumSize = new Size(Math.Min(area.Width, MinimumSize.Width), Math.Min(area.Height, MinimumSize.Height));
        ClientSize = new Size(Math.Min(area.Width - P(22), ClientSize.Width), Math.Min(area.Height - P(48), ClientSize.Height));
        dashboard.Connect(this, staff);
        activeView = dashboard;
        Shown += async (_, _) => await NavigateAsync(Page.Home);
    }

    private (ActionButton Button, Page Page)[] MenuItems() =>
    [
        (btnHome, Page.Home), (btnRentals, Page.Rentals), (btnMembers, Page.Members),
        (btnGames, Page.Games), (btnBoxes, Page.Boxes), (btnCategories, Page.Categories),
        (btnImports, Page.Imports), (btnTop, Page.Top), (btnOverdue, Page.Overdue)
    ];

    private void ConfigureCompactMenu()
    {
        var items = nav.Controls.Cast<Control>().Where(c => c != account && c != brand && c != lblSession)
            .Select(c => (Control: c, c.Top, c.Height)).ToArray();
        int start = brand.Bottom;
        int end = items.Max(i => i.Top + i.Height);
        void Fit()
        {
            int space = account.Top - P(10);
            float factor = Math.Clamp((space - start) / (float)Math.Max(1, end - start), .5f, 1f);
            foreach (var item in items)
            {
                item.Control.Top = start + (int)Math.Round((item.Top - start) * factor);
                item.Control.Height = (int)Math.Round(item.Height * factor);
            }
            lblSession.Visible = lblSession.Top > end + P(6);
        }
        nav.Resize += (_, _) => Fit();
        Fit();
    }

    private void Logout_Click(object? sender, EventArgs e)
    {
        SignedOut = true;
        Close();
    }

    internal async Task NavigateAsync(Page page, string filter = "", string search = "")
    {
        if (isNavigating) return;
        isNavigating = true;
        try
        {
            current = page;
            toast.Hide();
            foreach (var (button, destination) in MenuItems())
            {
                button.BackColor = page == destination ? Lime : Color.Transparent;
                button.ForeColor = page == destination ? Deep : Hex("DFEFE9");
            }
            int count = (await cafe.Reports.GetOverdueRentalsAsync()).Count;
            btnOverdue.Badge = count > 0 ? count.ToString() : null;
            btnOverdue.Invalidate();

            content.SuspendLayout();
            if (activeView != null)
            {
                content.Controls.Remove(activeView);
                if (activeView != dashboard) activeView.Dispose();
            }
            if (page == Page.Home)
            {
                activeView = dashboard;
                content.Controls.Add(dashboard);
                await dashboard.RefreshDataAsync(cafe);
            }
            else
            {
                await ListPageAsync(page, filter, search);
            }
            content.ResumeLayout(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            isNavigating = false;
        }
    }

    private void Notify(string message)
    {
        int width = Math.Min(355, Units(content.Width) - 436);
        toast.SetBounds(content.Right - P(width + 192), P(17), P(width), P(42));
        toast.Text = message;
        toast.BringToFront();
        toast.Show();
        dismiss.Stop();
        dismiss.Start();
    }

    private void toast_Click(object sender, EventArgs e)
    {
    }
}

internal enum Page { Home, Rentals, Members, Games, Boxes, Categories, Imports, Top, Overdue }
