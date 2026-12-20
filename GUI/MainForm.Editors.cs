namespace GUI;

public partial class MainForm
{
    private async Task<List<Choice>> CategoryChoicesAsync()
    {
        var list = await cafe.Categories.GetAllAsync();
        return list.Select(c => new Choice(c.MaTheLoai, c.TenTheLoai)).ToList();
    }

    private async Task<List<Choice>> GameChoicesAsync()
    {
        var list = await cafe.Games.GetAllAsync();
        return list.Select(g => new Choice(g.MaTuaGame, $"{g.MaTuaGame}   ·   {g.TenTuaGame}")).ToList();
    }

    private async Task SavedAsync(string message, Page? destination = null)
    {
        await NavigateAsync(destination ?? current);
        Notify(message);
    }

    private async Task DeleteAsync(string title, Func<Task> remove)
    {
        using var dialog = new DeleteForm();
        if (dialog.Confirm(this, title, remove)) await SavedAsync("Đã xóa thành công.");
    }

    private async Task EditMemberAsync(Member? member = null)
    {
        var existingIds = (await cafe.Members.GetAllAsync()).Select(m => m.MaTheThanhVien).ToList();
        using var dialog = new MemberForm();
        if (dialog.Edit(this, cafe.Members, existingIds, member)) await SavedAsync("Đã lưu thông tin hội viên.");
    }

    private async Task EditCategoryAsync(GameCategory? category = null)
    {
        using var dialog = new CategoryForm();
        if (dialog.Edit(this, cafe.Categories, category)) await SavedAsync("Đã lưu thể loại.");
    }

    private async Task EditGameAsync(BoardGame? game = null)
    {
        var categories = await CategoryChoicesAsync();
        if (categories.Count == 0)
        {
            await NavigateAsync(Page.Categories);
            Notify("Hãy tạo thể loại trước.");
            return;
        }
        var existingIds = (await cafe.Games.GetAllAsync()).Select(g => g.MaTuaGame).ToList();
        using var dialog = new GameForm();
        if (dialog.Edit(this, cafe.Games, categories, existingIds, game))
            await SavedAsync(game == null ? "Đã thêm tựa game. Tạo phiếu nhập để thêm hộp." : "Đã lưu tựa game.");
    }

    private async Task EditBoxAsync(GameBox box)
    {
        if (box.TinhTrang == GameBoxStatus.DangChoThue)
        {
            var active = await cafe.Rentals.GetActiveRentalsAsync();
            var ticket = active.FirstOrDefault(t => t.MaHopGame == box.MaHopGame);
            if (ticket != null) await RentalDetailsAsync(ticket);
            return;
        }
        using var dialog = new BoxForm();
        if (dialog.Edit(this, cafe.Boxes, box)) await SavedAsync("Đã cập nhật hộp game.");
    }

    private async Task EditImportAsync(ImportTicket? ticket = null)
    {
        var games = await GameChoicesAsync();
        if (games.Count == 0)
        {
            await NavigateAsync(Page.Games);
            Notify("Hãy thêm tựa game trước.");
            return;
        }
        var existingIds = (await cafe.Imports.GetAllAsync()).Select(i => i.MaPhieuNhap).ToList();
        using var dialog = new ImportForm();
        if (dialog.Edit(this, cafe.Imports, staff, games, existingIds, ticket))
            await SavedAsync("Đã lưu phiếu và cập nhật tồn kho.");
    }

    internal async Task NewRentalAsync()
    {
        var boxes = await cafe.Boxes.GetAvailableBoxesAsync();
        if (boxes.Count == 0)
        {
            await NavigateAsync(Page.Boxes);
            Notify("Không còn hộp nguyên vẹn để cho thuê.");
            return;
        }
        var members = await cafe.Members.GetAllAsync();
        if (members.Count == 0)
        {
            await NavigateAsync(Page.Members);
            Notify("Hãy đăng ký hội viên trước.");
            return;
        }
        var allRentals = await cafe.Rentals.GetAllAsync();
        var activeRentals = await cafe.Rentals.GetActiveRentalsAsync();
        using var dialog = new RentalForm();
        if (dialog.CreateTicket(this, cafe.Rentals, staff, members, boxes, allRentals, activeRentals))
            await SavedAsync("Đã tạo phiếu thuê và cập nhật kho.", Page.Rentals);
    }

    internal async Task RentalDetailsAsync(RentalTicket ticket)
    {
        if (ticket.TinhTrang == RentalStatus.DaTra)
        {
            using var details = new RentalDetailsForm();
            details.ShowTicket(this, ticket);
            return;
        }
        using var dialog = new ReturnForm();
        if (dialog.Receive(this, cafe.Rentals, ticket)) await SavedAsync("Đã nhận trả game và cập nhật kho.");
    }
}
