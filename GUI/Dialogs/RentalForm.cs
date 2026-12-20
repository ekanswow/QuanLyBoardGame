namespace GUI;

public partial class RentalForm : Form
{
    public RentalForm()
    {
        InitializeComponent();
    }

    internal bool CreateTicket(Form owner, IRentalService rentals, Staff staff, List<Member> members, List<GameBox> boxes, List<RentalTicket> allRentals, List<RentalTicket> activeRentals)
    {
        lblDescription.Text = $"Nhân viên  ·  {staff.TenNhanVien} ({staff.MaNhanVien})";
        code.Text = NextId("PT", allRentals.Select(t => t.MaPhieuThue));
        rentedOn.Text = DateTime.Today.ToString("dd/MM/yyyy");
        var counts = activeRentals.ToLookup(t => t.MaTheThanhVien);
        member.Populate(members.Select(m => new Choice(m.MaTheThanhVien,
            $"{m.MaTheThanhVien}   ·   {m.HoTen}   ·   {counts[m.MaTheThanhVien].Count()}/3 hộp")));
        box.Populate(boxes.Select(b => new Choice(b.MaHopGame, $"{b.MaHopGame}   ·   {b.BoardGame!.TenTuaGame}")));
        days.Populate(Enumerable.Range(RentalRules.MinRentalDays, RentalRules.MaxRentalDays - RentalRules.MinRentalDays + 1)
            .Select(i => new Choice(i.ToString(), $"{i} ngày")), RentalRules.DefaultRentalDays.ToString());
        days.SelectedIndexChanged += (_, _) => UpdateDue();
        UpdateDue();
        return DialogActions.Show(this, owner, lblError, async () =>
        {
            await rentals.CreateRentalAsync(code.Text.Trim(), box.Key(), member.Key(), staff.MaNhanVien, int.Parse(days.Key()));
        }, code);
    }

    private void UpdateDue() => due.Text = DateTime.Today.AddDays(int.Parse(days.Key())).ToString("dd/MM/yyyy");
}
