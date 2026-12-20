using System.Text;

namespace GUI;

public partial class MainForm
{
    private async Task ListPageAsync(Page page, string filter, string search)
    {
        var view = page switch
        {
            Page.Rentals => new RentalsView().Bind(),
            Page.Members => new MembersView().Bind(),
            Page.Games => new GamesView().Bind(),
            Page.Boxes => new BoxesView().Bind(),
            Page.Categories => new CategoriesView().Bind(),
            Page.Imports => new ImportsView().Bind(),
            Page.Top => new TopView().Bind(),
            Page.Overdue => new OverdueView().Bind(),
            _ => throw new ArgumentOutOfRangeException(nameof(page))
        };
        activeView = view.View;
        view.View.Dock = DockStyle.Fill;
        content.Controls.Add(view.View);
        view.View.BringToFront();
        var table = view.Table;
        var counter = view.Counter;
        var position = view.Position;
        var prev = view.Previous;
        var next = view.Next;
        int index = 0, perPage = 10, highest = 0;
        var rows = new List<Entry>();
        prev.Click += (_, _) => { index--; Render(); };
        next.Click += (_, _) => { index++; Render(); };
        string[] csvHeader = [];
        var csvRows = new List<string[]>();

        void Render()
        {
            int pages = Math.Max(1, (rows.Count + perPage - 1) / perPage);
            index = Math.Clamp(index, 0, pages - 1);
            int start = index * perPage;
            table.Display(rows.Skip(start).Take(perPage), highest);
            prev.Enabled = index > 0;
            next.Enabled = index < pages - 1;
            position.Text = $"{index + 1}  /  {pages}";
            counter.Text = rows.Count == 0 ? "0 kết quả" : $"Hiển thị {start + 1}–{Math.Min(start + perPage, rows.Count)} trong {rows.Count} kết quả";
        }

        void ResizeRows()
        {
            bool narrow = table.Width < P(870);
            if (view.Secondary != null) view.Secondary.Visible = !narrow;
            int count = Math.Max(1, (table.Height - table.ColumnHeadersHeight - 1) / table.RowTemplate.Height);
            if (count != perPage) { perPage = count; Render(); }
        }
        table.SizeChanged += (_, _) => ResizeRows();
        ResizeRows();

        var query = view.Query;
        var type = view.Filter;
        var month = view.Month;
        var year = view.Year;
        var limit = view.Limit;

        void Export()
        {
            if (csvRows.Count == 0) { Notify("Chưa có dữ liệu để xuất."); return; }
            using var save = new SaveFileDialog
            {
                Filter = "CSV UTF-8 (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = page == Page.Top ? $"Thong-ke-{year!.Key()}-{month!.Key()}.csv" : $"Qua-han-{DateTime.Today:yyyyMMdd}.csv"
            };
            if (save.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                WriteCsv(save.FileName, csvHeader, csvRows);
                Notify($"Đã xuất {csvRows.Count} dòng dữ liệu.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Không ghi được tệp. Hãy đóng tệp đang mở hoặc chọn thư mục khác.", "Xuất CSV");
            }
        }

        view.Primary.Click += async (_, _) =>
        {
            switch (page)
            {
                case Page.Rentals: await NewRentalAsync(); break;
                case Page.Members: await EditMemberAsync(); break;
                case Page.Categories: await EditCategoryAsync(); break;
                case Page.Games: await EditGameAsync(); break;
                case Page.Boxes:
                case Page.Imports: await EditImportAsync(); break;
                case Page.Top:
                case Page.Overdue: Export(); break;
            }
        };

        bool isLoading = false;
        bool reloadPending = false;

        async Task LoadRowsAsync()
        {
            if (isLoading)
            {
                reloadPending = true;
                return;
            }
            isLoading = true;
            try
            {
                do
                {
                    reloadPending = false;
                    index = 0;
                    rows.Clear();
                    csvRows.Clear();
                    var q = query?.Text ?? "";
                    var key = type?.Key() ?? "";
                    bool Any(string value) => key == "" || value == key;

                    switch (page)
                    {
                        case Page.Rentals:
                            foreach (var t in await cafe.Rentals.GetAllAsync())
                            {
                                bool active = t.TinhTrang == RentalStatus.DangThue;
                                if (!Any(RentalLabel(t)) && !(key == "Chưa trả" && active)) continue;
                                if (!Matches(q, t.MaPhieuThue, t.MaHopGame, t.MaTheThanhVien, t.Member!.HoTen, t.GameBox!.BoardGame!.TenTuaGame)) continue;
                                var ticket = t;
                                rows.Add(new([ticket.MaPhieuThue, ticket.Member.HoTen, ticket.GameBox.BoardGame.TenTuaGame, ticket.MaHopGame,
                                    ticket.HanTra.ToString("dd/MM/yyyy"), RentalLabel(ticket)],
                                    async () => await RentalDetailsAsync(ticket), active ? "Trả game" : "Chi tiết"));
                            }
                            break;

                        case Page.Members:
                            var activeRentals = await cafe.Rentals.GetActiveRentalsAsync();
                            var activeById = activeRentals.ToLookup(t => t.MaTheThanhVien);
                            foreach (var m in await cafe.Members.SearchAsync(q, key))
                            {
                                var member = m;
                                rows.Add(new([member.MaTheThanhVien, member.HoTen, member.SoDienThoai ?? "", member.HangThe, $"{activeById[member.MaTheThanhVien].Count()} / 3"],
                                    async () => await EditMemberAsync(member), "Sửa",
                                    async () => await DeleteAsync(member.HoTen, () => cafe.Members.DeleteAsync(member.MaTheThanhVien))));
                            }
                            break;

                        case Page.Categories:
                            var allCategories = await cafe.Categories.GetAllAsync();
                            var allGamesForCat = await cafe.Games.GetAllAsync();
                            var gamesByCat = allGamesForCat.ToLookup(g => g.MaTheLoai);
                            foreach (var c in allCategories.Where(c => Matches(q, c.MaTheLoai, c.TenTheLoai, c.MoTa)))
                            {
                                var cat = c;
                                rows.Add(new([cat.MaTheLoai, cat.TenTheLoai, cat.MoTa ?? "", gamesByCat[cat.MaTheLoai].Count().ToString()],
                                    async () => await EditCategoryAsync(cat), "Sửa",
                                    async () => await DeleteAsync(cat.TenTheLoai, () => cafe.Categories.DeleteAsync(cat.MaTheLoai))));
                            }
                            break;

                        case Page.Games:
                            foreach (var g in (await cafe.Games.GetAllAsync()).Where(g => Any(g.MaTheLoai) && Matches(q, g.MaTuaGame, g.TenTuaGame, g.NhaPhatHanh, g.TacGiaThietKe)))
                            {
                                var game = g;
                                rows.Add(new([game.MaTuaGame, game.TenTuaGame, game.GameCategory!.TenTheLoai, game.NhaPhatHanh, game.TacGiaThietKe, game.SoLuong.ToString()],
                                    async () => await EditGameAsync(game), "Sửa",
                                    async () => await DeleteAsync(game.TenTuaGame, () => cafe.Games.DeleteAsync(game.MaTuaGame))));
                            }
                            break;

                        case Page.Boxes:
                            foreach (var b in (await cafe.Boxes.GetAllAsync()).Where(b => Any(BoxLabel(b)) && Matches(q, b.MaHopGame, b.MaTuaGame, b.BoardGame!.TenTuaGame)))
                            {
                                var box = b;
                                bool rented = box.TinhTrang == GameBoxStatus.DangChoThue;
                                rows.Add(new([box.MaHopGame, box.BoardGame!.TenTuaGame, box.BoardGame.GameCategory!.TenTheLoai, BoxLabel(box)],
                                    async () => await EditBoxAsync(box), rented ? "Xem phiếu" : "Cập nhật"));
                            }
                            break;

                        case Page.Imports:
                            foreach (var t in (await cafe.Imports.GetAllAsync()).Where(t => Any(t.MaTuaGame) && Matches(q, t.MaPhieuNhap, t.MaTuaGame, t.BoardGame!.TenTuaGame, t.MaNhanVienNhap, t.Staff!.TenNhanVien)))
                            {
                                var imp = t;
                                rows.Add(new([imp.MaPhieuNhap, imp.NgayNhap.ToString("dd/MM/yyyy"), imp.BoardGame!.TenTuaGame, imp.MaNhanVienNhap,
                                    imp.SoLuongNhap.ToString(), Money(imp.DonGia), Money(imp.DonGia * imp.SoLuongNhap)],
                                    async () => await EditImportAsync(imp), "Sửa",
                                    async () => await DeleteAsync($"phiếu {imp.MaPhieuNhap} và {imp.SoLuongNhap} hộp của lô này", () => cafe.Imports.DeleteImportAsync(imp.MaPhieuNhap))));
                            }
                            break;

                        case Page.Top:
                            csvHeader = ["Tháng", "Năm", "Hạng", "Mã tựa", "Tên tựa game", "Thể loại", "Nhà phát hành", "Lượt thuê"];
                            var top = await cafe.Reports.GetTopRentedBoardGamesAsync((int)limit!.Value, int.Parse(month!.Key()), int.Parse(year!.Key()));
                            highest = top.FirstOrDefault()?.SoLuotThue ?? 0;
                            foreach (var g in top)
                            {
                                var rank = (rows.Count + 1).ToString();
                                rows.Add(new([rank, g.TenTuaGame, g.TenTheLoai, g.NhaPhatHanh, g.SoLuotThue.ToString()]));
                                csvRows.Add([month!.Key(), year!.Key(), rank, g.MaTuaGame, g.TenTuaGame, g.TenTheLoai, g.NhaPhatHanh, g.SoLuotThue.ToString()]);
                            }
                            break;

                        case Page.Overdue:
                            csvHeader = ["Mã phiếu", "Mã thẻ", "Họ tên", "Hạng thẻ", "Điện thoại", "Mã hộp", "Tựa game", "Ngày thuê", "Hạn trả", "Số ngày quá hạn"];
                            var overdueList = await cafe.Reports.GetOverdueRentalsAsync(hangThe: key);
                            foreach (var t in overdueList.Where(t => Matches(q, t.MaTheThanhVien, t.HoTenHoiVien, t.SoDienThoai, t.MaHopGame, t.TenTuaGame, t.MaPhieuThue)))
                            {
                                var overdueItem = t;
                                var phone = overdueItem.SoDienThoai ?? "";
                                rows.Add(new([overdueItem.MaTheThanhVien, overdueItem.HoTenHoiVien, overdueItem.HangThe, phone, overdueItem.TenTuaGame, overdueItem.HanTra.ToString("dd/MM/yyyy"), $"{overdueItem.SoNgayQuaHan} ngày"],
                                    async () =>
                                    {
                                        var fullTicket = await cafe.Rentals.GetByIdAsync(overdueItem.MaPhieuThue);
                                        if (fullTicket != null) await RentalDetailsAsync(fullTicket);
                                    }, "Trả game"));
                                csvRows.Add([overdueItem.MaPhieuThue, overdueItem.MaTheThanhVien, overdueItem.HoTenHoiVien, overdueItem.HangThe, phone, overdueItem.MaHopGame, overdueItem.TenTuaGame,
                                    overdueItem.NgayThue.ToString("dd/MM/yyyy"), overdueItem.HanTra.ToString("dd/MM/yyyy"), overdueItem.SoNgayQuaHan.ToString()]);
                            }
                            break;
                    }
                    Render();
                } while (reloadPending);
            }
            finally
            {
                isLoading = false;
            }
        }

        if (page == Page.Top)
        {
            var now = DateTime.Today;
            month!.Populate(Enumerable.Range(1, 12).Select(i => new Choice(i.ToString(), $"Tháng {i:00}")), now.Month.ToString());
            year!.Populate(Enumerable.Range(2000, now.Year - 1999).Reverse().Select(i => Choice.Of(i.ToString())));
            month!.SelectedIndexChanged += async (_, _) => await LoadRowsAsync();
            year!.SelectedIndexChanged += async (_, _) => await LoadRowsAsync();
            limit!.ValueChanged += async (_, _) => await LoadRowsAsync();
        }
        else
        {
            query!.Text = search;
            Choice[] options = page switch
            {
                Page.Rentals => [new("", "Tất cả trạng thái"), .. new[] { "Chưa trả", "Đang thuê", "Đến hạn", "Quá hạn", "Đã trả" }.Select(Choice.Of)],
                Page.Members or Page.Overdue => [new("", "Tất cả hạng thẻ"), .. MemberTier.All.Select(Choice.Of)],
                Page.Boxes => [new("", "Tất cả tình trạng"), Choice.Of("Sẵn sàng"), Choice.Of("Đang thuê"), Choice.Of("Thiếu / hỏng")],
                Page.Games => [new("", "Tất cả thể loại"), .. await CategoryChoicesAsync()],
                Page.Imports => [new("", "Tất cả tựa game"), .. await GameChoicesAsync()],
                _ => []
            };
            if (type != null)
            {
                type.Populate(options, filter);
                type.SelectedIndexChanged += async (_, _) => await LoadRowsAsync();
            }
            query.TextChanged += async (_, _) => await LoadRowsAsync();
        }

        await LoadRowsAsync();
    }

    internal static void WriteCsv(string path, string[] header, IEnumerable<string[]> rows)
    {
        static string Escape(string field)
        {
            var clean = field.Replace("\r", " ").Replace("\n", " ").Trim();
            if (clean.Length > 0 && "=+-@".Contains(clean[0])) clean = "'" + clean;
            return "\"" + clean.Replace("\"", "\"\"") + "\"";
        }
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        foreach (var row in rows.Prepend(header)) writer.WriteLine(string.Join(",", row.Select(Escape)));
    }
}
