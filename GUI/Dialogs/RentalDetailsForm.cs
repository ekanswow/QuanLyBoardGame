namespace GUI;

public partial class RentalDetailsForm : Form
{
    public RentalDetailsForm()
    {
        InitializeComponent();
    }

    internal void ShowTicket(Form owner, RentalTicket ticket)
    {
        Text = lblTitle.Text = $"Phiếu thuê {ticket.MaPhieuThue}";
        lblDescription.Text = $"{RentalLabel(ticket)}   ·   Nhân viên cho thuê  {ticket.Staff!.TenNhanVien}";
        lblBox.Text = $"{ticket.GameBox!.BoardGame!.TenTuaGame}    ·    {ticket.MaHopGame}";
        member.Text = $"{ticket.MaTheThanhVien}   ·   {ticket.Member!.HoTen}   ·   {ticket.Member.SoDienThoai}";
        rentedOn.Text = ticket.NgayThue.ToString("dd/MM/yyyy");
        due.Text = ticket.HanTra.ToString("dd/MM/yyyy");
        lblDate.Text = $"Đã nhận lại hộp ngày {ticket.NgayTraThucTe:dd/MM/yyyy HH:mm}.";
        ShowDialog(owner);
    }
}
