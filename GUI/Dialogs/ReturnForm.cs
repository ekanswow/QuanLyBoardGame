namespace GUI;

public partial class ReturnForm : Form
{
    public ReturnForm()
    {
        InitializeComponent();
    }

    internal bool Receive(Form owner, IRentalService rentals, RentalTicket ticket)
    {
        Text = lblTitle.Text = $"Phiếu thuê {ticket.MaPhieuThue}";
        lblDescription.Text = $"{RentalLabel(ticket)}   ·   Nhân viên cho thuê  {ticket.Staff!.TenNhanVien}";
        lblBox.Text = $"{ticket.GameBox!.BoardGame!.TenTuaGame}    ·    {ticket.MaHopGame}";
        member.Text = $"{ticket.MaTheThanhVien}   ·   {ticket.Member!.HoTen}   ·   {ticket.Member.SoDienThoai}";
        rentedOn.Text = ticket.NgayThue.ToString("dd/MM/yyyy");
        due.Text = ticket.HanTra.ToString("dd/MM/yyyy");
        status.Populate(DialogActions.Conditions());
        lblDate.Text = $"Ngày trả thực tế    {DateTime.Today:dd/MM/yyyy}";
        return DialogActions.Show(this, owner, lblError, async () =>
            await rentals.ReturnGameBoxAsync(ticket.MaPhieuThue, status.Key() == GameBoxStatus.Hong));
    }
}
