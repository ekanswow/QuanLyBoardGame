namespace GUI;

public partial class MainForm
{
    private IEnumerable<Choice> CategoryChoices() => cafe.Categories.GetAll().Select(c => new Choice(c.MaTheLoai,c.TenTheLoai));
    private IEnumerable<Choice> GameChoices() => cafe.Games.GetAll().Select(g => new Choice(g.MaTuaGame,$"{g.MaTuaGame}   ·   {g.TenTuaGame}"));

    private void Saved(string message, Page? destination = null)
    {
        Navigate(destination ?? current);
        Notify(message);
    }

    private void Delete(string title, Action remove)
    {
        using var dialog = new DeleteForm();
        if (dialog.Confirm(this, title, remove)) Saved("Đã xóa thành công.");
    }

    private void EditMember(Member? member = null)
    {
        using var dialog = new MemberForm();
        if (dialog.Edit(this, cafe.Members, member)) Saved("Đã lưu thông tin hội viên.");
    }

    private void EditCategory(GameCategory? category = null)
    {
        using var dialog = new CategoryForm();
        if (dialog.Edit(this, cafe.Categories, category)) Saved("Đã lưu thể loại.");
    }

    private void EditGame(BoardGame? game = null)
    {
        if (!CategoryChoices().Any()) { Navigate(Page.Categories); Notify("Hãy tạo thể loại trước."); return; }
        using var dialog = new GameForm();
        if (dialog.Edit(this, cafe.Games, CategoryChoices(), game))
            Saved(game == null ? "Đã thêm tựa game. Tạo phiếu nhập để thêm hộp." : "Đã lưu tựa game.");
    }

    private void EditBox(GameBox box)
    {
        if (box.TinhTrang == GameBoxStatus.DangChoThue)
        {
            RentalDetails(cafe.Rentals.GetActiveRentals().First(t => t.MaHopGame == box.MaHopGame));
            return;
        }
        using var dialog = new BoxForm();
        if (dialog.Edit(this, cafe.Boxes, box)) Saved("Đã cập nhật hộp game.");
    }

    private void EditImport(ImportTicket? ticket = null)
    {
        if (!GameChoices().Any()) { Navigate(Page.Games); Notify("Hãy thêm tựa game trước."); return; }
        using var dialog = new ImportForm();
        if (dialog.Edit(this, cafe, staff, GameChoices(), ticket)) Saved("Đã lưu phiếu và cập nhật tồn kho.");
    }

    internal void NewRental()
    {
        var boxes = cafe.Boxes.GetAvailableBoxes();
        if (boxes.Count == 0) { Navigate(Page.Boxes); Notify("Không còn hộp nguyên vẹn để cho thuê."); return; }
        var members = cafe.Members.GetAll();
        if (members.Count == 0) { Navigate(Page.Members); Notify("Hãy đăng ký hội viên trước."); return; }
        using var dialog = new RentalForm();
        if (dialog.CreateTicket(this, cafe.Rentals, staff, members, boxes))
            Saved("Đã tạo phiếu thuê và cập nhật kho.",Page.Rentals);
    }

    internal void RentalDetails(RentalTicket ticket)
    {
        if (ticket.TinhTrang == RentalStatus.DaTra)
        {
            using var details = new RentalDetailsForm();
            details.ShowTicket(this, ticket);
            return;
        }
        using var dialog = new ReturnForm();
        if (dialog.Receive(this, cafe.Rentals, ticket)) Saved("Đã nhận trả game và cập nhật kho.");
    }
}
