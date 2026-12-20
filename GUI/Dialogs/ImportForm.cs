namespace GUI;

public partial class ImportForm : Form
{
    public ImportForm()
    {
        InitializeComponent();
    }

    internal bool Edit(Form owner, IImportTicketService imports, Staff staff, IEnumerable<Choice> games, IEnumerable<string> existingIds, ImportTicket? ticket)
    {
        if (ticket != null) Text = lblTitle.Text = "Sửa phiếu nhập";
        var employee = ticket?.Staff ?? staff;
        lblDescription.Text = $"Nhân viên nhập  ·  {employee.TenNhanVien} ({employee.MaNhanVien})";
        DialogActions.SetCode(code, ticket?.MaPhieuNhap, NextId("PN", existingIds));
        importDate.MaxDate = DateTime.Today;
        importDate.Value = ticket?.NgayNhap.Date ?? DateTime.Today;
        game.Populate(games, ticket?.MaTuaGame);
        quantity.Value = ticket?.SoLuongNhap ?? 1;
        price.Value = ticket?.DonGia ?? 0;
        quantity.ValueChanged += (_, _) => UpdateTotal();
        price.ValueChanged += (_, _) => UpdateTotal();
        UpdateTotal();
        return DialogActions.Show(this, owner, lblError, async () =>
        {
            var item = new ImportTicket
            {
                MaPhieuNhap = code.Text.Trim(),
                MaTuaGame = game.Key(),
                NgayNhap = importDate.Value.Date,
                MaNhanVienNhap = employee.MaNhanVien,
                SoLuongNhap = (int)quantity.Value,
                DonGia = price.Value
            };
            if (ticket == null) await imports.CreateImportAsync(item);
            else await imports.UpdateImportAsync(item);
        }, code);
    }

    private void UpdateTotal() => lblTotal.Text = $"Thành tiền     {Money(quantity.Value * price.Value)}";
}
