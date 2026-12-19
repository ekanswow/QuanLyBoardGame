using System.Text;

namespace GUI;

public partial class MainForm
{
    private void ListPage(Page page, string filter, string search)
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
        prev.Click += (_,_) => { index--; Render(); };
        next.Click += (_,_) => { index++; Render(); };
        string[] csvHeader = [];
        var csvRows = new List<string[]>();
        void Render()
        {
            int pages = Math.Max(1,(rows.Count+perPage-1)/perPage);
            index = Math.Clamp(index,0,pages-1);
            int start = index*perPage;
            table.Display(rows.Skip(start).Take(perPage),highest);
            prev.Enabled = index > 0;
            next.Enabled = index < pages-1;
            position.Text = $"{index+1}  /  {pages}";
            counter.Text = rows.Count == 0 ? "0 kết quả" : $"Hiển thị {start+1}–{Math.Min(start+perPage,rows.Count)} trong {rows.Count} kết quả";
        }
        void ResizeRows()
        {
            bool narrow = table.Width < P(870);
            if (view.Secondary != null) view.Secondary.Visible = !narrow;
            int count = Math.Max(1,(table.Height-table.ColumnHeadersHeight-1)/table.RowTemplate.Height);
            if (count != perPage) { perPage = count; Render(); }
        }
        table.SizeChanged += (_,_) => ResizeRows();
        ResizeRows();
        var query = view.Query;
        var type = view.Filter;
        var month = view.Month;
        var year = view.Year;
        var limit = view.Limit;
        void Export()
        {
            if (csvRows.Count == 0) { Notify("Chưa có dữ liệu để xuất."); return; }
            using var save = new SaveFileDialog { Filter = "CSV UTF-8 (*.csv)|*.csv", DefaultExt = "csv",
                FileName = page == Page.Top ? $"Thong-ke-{year!.Key()}-{month!.Key()}.csv" : $"Qua-han-{DateTime.Today:yyyyMMdd}.csv" };
            if (save.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                WriteCsv(save.FileName,csvHeader,csvRows);
                Notify($"Đã xuất {csvRows.Count} dòng dữ liệu.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this,"Không ghi được tệp. Hãy đóng tệp đang mở hoặc chọn thư mục khác.","Xuất CSV");
            }
        }
        view.Primary.Click += (_,_) =>
        {
            switch (page)
            {
                case Page.Rentals: NewRental(); break;
                case Page.Members: EditMember(); break;
                case Page.Categories: EditCategory(); break;
                case Page.Games: EditGame(); break;
                case Page.Boxes:
                case Page.Imports: EditImport(); break;
                case Page.Top:
                case Page.Overdue: Export(); break;
            }
        };

        if (page == Page.Top)
        {
            var now = DateTime.Today;
            month!.Populate(Enumerable.Range(1,12).Select(i => new Choice(i.ToString(),$"Tháng {i:00}")),now.Month.ToString());
            year!.Populate(Enumerable.Range(2000,now.Year-1999).Reverse().Select(i => Choice.Of(i.ToString())));
            month!.SelectedIndexChanged += (_,_) => LoadRows();
            year!.SelectedIndexChanged += (_,_) => LoadRows();
            limit!.ValueChanged += (_,_) => LoadRows();
        }
        else
        {
            query!.Text = search;
            Choice[] options = page switch
            {
                Page.Rentals => [new("","Tất cả trạng thái"), ..new[] { "Chưa trả", "Đang thuê", "Đến hạn", "Quá hạn", "Đã trả" }.Select(Choice.Of)],
                Page.Members or Page.Overdue => [new("","Tất cả hạng thẻ"),..MemberTier.All.Select(Choice.Of)],
                Page.Boxes => [new("","Tất cả tình trạng"),Choice.Of("Sẵn sàng"),Choice.Of("Đang thuê"),Choice.Of("Thiếu / hỏng")],
                Page.Games => [new("","Tất cả thể loại"),..CategoryChoices()],
                Page.Imports => [new("","Tất cả tựa game"),..GameChoices()],
                _ => []
            };
            if (type != null)
            {
                type.Populate(options,filter);
                type.SelectedIndexChanged += (_,_) => LoadRows();
            }
            query.TextChanged += (_,_) => LoadRows();
        }

        void LoadRows()
        {
            index = 0;
            rows.Clear();
            csvRows.Clear();
            var q = query?.Text ?? "";
            var key = type?.Key() ?? "";
            bool Any(string value) => key == "" || value == key;
            switch (page)
            {
                case Page.Rentals:
                    foreach (var t in cafe.Rentals.GetAll())
                    {
                        bool active = t.TinhTrang == RentalStatus.DangThue;
                        if (!Any(RentalLabel(t)) && !(key == "Chưa trả" && active)) continue;
                        if (!Matches(q,t.MaPhieuThue,t.MaHopGame,t.MaTheThanhVien,t.Member!.HoTen,t.GameBox!.BoardGame!.TenTuaGame)) continue;
                        rows.Add(new([t.MaPhieuThue,t.Member.HoTen,t.GameBox.BoardGame.TenTuaGame,t.MaHopGame,
                            t.HanTra.ToString("dd/MM/yyyy"),RentalLabel(t)],() => RentalDetails(t),active ? "Trả game" : "Chi tiết"));
                    }
                    break;
                case Page.Members:
                    var activeById = cafe.Rentals.GetActiveRentals().ToLookup(t => t.MaTheThanhVien);
                    foreach (var m in cafe.Members.Search(q,key))
                        rows.Add(new([m.MaTheThanhVien,m.HoTen,m.SoDienThoai ?? "",m.HangThe,$"{activeById[m.MaTheThanhVien].Count()} / 3"],
                            () => EditMember(m),"Sửa",() => Delete(m.HoTen,() => cafe.Members.Delete(m.MaTheThanhVien))));
                    break;
                case Page.Categories:
                    foreach (var c in cafe.Categories.GetAll().Where(c => Matches(q,c.MaTheLoai,c.TenTheLoai,c.MoTa)))
                        rows.Add(new([c.MaTheLoai,c.TenTheLoai,c.MoTa ?? "",cafe.Games.GetByCategory(c.MaTheLoai).Count.ToString()],
                            () => EditCategory(c),"Sửa",() => Delete(c.TenTheLoai,() => cafe.Categories.Delete(c.MaTheLoai))));
                    break;
                case Page.Games:
                    foreach (var g in cafe.Games.GetAll().Where(g => Any(g.MaTheLoai) && Matches(q,g.MaTuaGame,g.TenTuaGame,g.NhaPhatHanh,g.TacGiaThietKe)))
                        rows.Add(new([g.MaTuaGame,g.TenTuaGame,g.GameCategory!.TenTheLoai,g.NhaPhatHanh,g.TacGiaThietKe,g.SoLuong.ToString()],
                            () => EditGame(g),"Sửa",() => Delete(g.TenTuaGame,() => cafe.Games.Delete(g.MaTuaGame))));
                    break;
                case Page.Boxes:
                    foreach (var b in cafe.Boxes.GetAll().Where(b => Any(BoxLabel(b)) && Matches(q,b.MaHopGame,b.MaTuaGame,b.BoardGame!.TenTuaGame)))
                    {
                        bool rented = b.TinhTrang == GameBoxStatus.DangChoThue;
                        rows.Add(new([b.MaHopGame,b.BoardGame!.TenTuaGame,b.BoardGame.GameCategory!.TenTheLoai,BoxLabel(b)],
                            () => EditBox(b),rented ? "Xem phiếu" : "Cập nhật"));
                    }
                    break;
                case Page.Imports:
                    foreach (var t in cafe.Imports.GetAll().Where(t => Any(t.MaTuaGame) && Matches(q,t.MaPhieuNhap,t.MaTuaGame,t.BoardGame!.TenTuaGame,t.MaNhanVienNhap,t.Staff!.TenNhanVien)))
                        rows.Add(new([t.MaPhieuNhap,t.NgayNhap.ToString("dd/MM/yyyy"),t.BoardGame!.TenTuaGame,t.MaNhanVienNhap,
                            t.SoLuongNhap.ToString(),Money(t.DonGia),Money(t.DonGia*t.SoLuongNhap)],() => EditImport(t),"Sửa",
                            () => Delete($"phiếu {t.MaPhieuNhap} và {t.SoLuongNhap} hộp của lô này",() => cafe.Demo.ChangeLot(t,null))));
                    break;
                case Page.Top:
                    csvHeader = ["Tháng","Năm","Hạng","Mã tựa","Tên tựa game","Thể loại","Nhà phát hành","Lượt thuê"];
                    var top = cafe.Reports.GetTopRentedBoardGames((int)limit!.Value,int.Parse(month!.Key()),int.Parse(year!.Key()));
                    highest = top.FirstOrDefault()?.SoLuotThue ?? 0;
                    foreach (var g in top)
                    {
                        var rank = (rows.Count+1).ToString();
                        rows.Add(new([rank,g.TenTuaGame,g.TenTheLoai,g.NhaPhatHanh,g.SoLuotThue.ToString()]));
                        csvRows.Add([month!.Key(),year!.Key(),rank,g.MaTuaGame,g.TenTuaGame,g.TenTheLoai,g.NhaPhatHanh,g.SoLuotThue.ToString()]);
                    }
                    break;
                case Page.Overdue:
                    csvHeader = ["Mã phiếu","Mã thẻ","Họ tên","Hạng thẻ","Điện thoại","Mã hộp","Tựa game","Ngày thuê","Hạn trả","Số ngày quá hạn"];
                    foreach (var t in cafe.Reports.GetOverdueRentals(hangThe:key).Where(t =>
                        Matches(q,t.MaTheThanhVien,t.HoTenHoiVien,t.SoDienThoai,t.MaHopGame,t.TenTuaGame,t.MaPhieuThue)))
                    {
                        var phone = t.SoDienThoai ?? "";
                        rows.Add(new([t.MaTheThanhVien,t.HoTenHoiVien,t.HangThe,phone,t.TenTuaGame,t.HanTra.ToString("dd/MM/yyyy"),$"{t.SoNgayQuaHan} ngày"],
                            () => RentalDetails(cafe.Rentals.GetById(t.MaPhieuThue)!),"Trả game"));
                        csvRows.Add([t.MaPhieuThue,t.MaTheThanhVien,t.HoTenHoiVien,t.HangThe,phone,t.MaHopGame,t.TenTuaGame,
                            t.NgayThue.ToString("dd/MM/yyyy"),t.HanTra.ToString("dd/MM/yyyy"),t.SoNgayQuaHan.ToString()]);
                    }
                    break;
            }
            Render();
        }
        LoadRows();
    }

    internal static void WriteCsv(string path, string[] header, IEnumerable<string[]> rows)
    {
        static string Escape(string field)
        {
            var clean = field.Replace("\r"," ").Replace("\n"," ").Trim();
            if (clean.Length > 0 && "=+-@".Contains(clean[0])) clean = "'" + clean;
            return "\"" + clean.Replace("\"","\"\"") + "\"";
        }
        using var writer = new StreamWriter(path,false,new UTF8Encoding(true));
        foreach (var row in rows.Prepend(header)) writer.WriteLine(string.Join(",",row.Select(Escape)));
    }
}
