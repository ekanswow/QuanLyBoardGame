namespace GUI;

public partial class ImportForm : Form
{
    public ImportForm()
    {
        InitializeComponent();
    }

    internal bool Edit(Form owner, Cafe cafe, Staff staff, IEnumerable<Choice> games, ImportTicket? ticket)
    {
        if (ticket != null) Text = lblTitle.Text = "Sửa phiếu nhập";
        var employee = ticket?.Staff ?? staff;
        lblDescription.Text = $"Nhân viên nhập  ·  {employee.TenNhanVien} ({employee.MaNhanVien})";
        DialogActions.SetCode(code, ticket?.MaPhieuNhap, NextId("PN", cafe.Imports.GetAll().Select(i => i.MaPhieuNhap)));
        importDate.MaxDate = DateTime.Today;
        importDate.Value = ticket?.NgayNhap.Date ?? DateTime.Today;
        game.Populate(games, ticket?.MaTuaGame);
        quantity.Value = ticket?.SoLuongNhap ?? 1;
        price.Value = ticket?.DonGia ?? 0;
        quantity.ValueChanged += (_,_) => UpdateTotal();
        price.ValueChanged += (_,_) => UpdateTotal();
        UpdateTotal();
        return DialogActions.Show(this, owner, lblError, () =>
        {
            var item = new ImportTicket
            {
                MaPhieuNhap = code.Text.Trim(), MaTuaGame = game.Key(), NgayNhap = importDate.Value.Date,
                MaNhanVienNhap = employee.MaNhanVien, SoLuongNhap = (int)quantity.Value, DonGia = price.Value
            };
            if (ticket == null) cafe.Demo.AddLot(cafe.Imports, item);
            else cafe.Demo.ChangeLot(ticket, item);
        }, code);
    }

    private void UpdateTotal() => lblTotal.Text = $"Thành tiền     {Money(quantity.Value*price.Value)}";
}
