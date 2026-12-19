namespace GUI;

internal sealed partial class DemoStore
{
    private void Seed()
    {
        Staffs.Add(new Staff { MaNhanVien = "NV01", TenNhanVien = "Nguyễn Thái Hoàng", Password = "admin" });
        Staffs.Add(new Staff { MaNhanVien = "NV02", TenNhanVien = "Trần Minh Giang", Password = "123" });
        void Category(string id, string name, string description) =>
            GameCategories.Add(new GameCategory { MaTheLoai = id, TenTheLoai = name, MoTa = description });
        Category("CT", "Chiến thuật", "Xây dựng, tính toán tài nguyên và lập kế hoạch.");
        Category("PG", "Party Game", "Trò chơi nhanh dành cho nhóm đông người.");
        Category("NV", "Nhập vai", "Nhập vai, suy luận và tìm kiếm danh tính ẩn.");
        Category("GD", "Giải đố", "Thử thách suy luận logic và giải mật mã.");
        Category("HT", "Hợp tác", "Phối hợp đồng đội để hoàn thành mục tiêu chung.");

        int next = 0;
        void Game(string name, string publisher, string author, string category, int count, int price)
        {
            var id = $"BG{++next:D2}";
            BoardGames.Add(new BoardGame { MaTuaGame = id, TenTuaGame = name, NhaPhatHanh = publisher,
                TacGiaThietKe = author, SoLuong = count, MaTheLoai = category });
            var code = $"PN{next:D3}";
            ImportTickets.Add(new ImportTicket { MaPhieuNhap = code, MaTuaGame = id, NgayNhap = DateTime.Today.AddDays(-80 + next * 2),
                MaNhanVienNhap = next % 2 == 0 ? "NV02" : "NV01", SoLuongNhap = count, DonGia = price });
            for (int i = 1; i <= count; i++)
            {
                var box = new GameBox { MaHopGame = $"{id}-{i:D2}", MaTuaGame = id };
                GameBoxes.Add(box);
                lots.Add(box, code);
            }
        }
        Game("Catan", "KOSMOS", "Klaus Teuber", "CT", 5, 850000);
        Game("Splendor", "Space Cowboys", "Marc André", "CT", 4, 750000);
        Game("Uno", "Mattel", "Merle Robbins", "PG", 5, 99000);
        Game("Exploding Kittens", "Exploding Kittens", "Elan Lee & Matthew Inman", "PG", 3, 395000);
        Game("Ma Sói", "Bezier Games", "Ted Alspach", "NV", 4, 235000);
        Game("Dixit", "Libellud", "Jean-Louis Roubira", "PG", 2, 645000);
        Game("Azul", "Next Move Games", "Michael Kiesling", "CT", 3, 890000);
        Game("Codenames", "Czech Games Edition", "Vlaada Chvátil", "GD", 3, 480000);
        Game("The Mind", "NSV", "Wolfgang Warsch", "HT", 2, 250000);
        Game("Pandemic", "Z-Man Games", "Matt Leacock", "HT", 3, 790000);
        Game("Carcassonne", "Hans im Glück", "Klaus-Jürgen Wrede", "CT", 2, 595000);
        Game("The Resistance", "Indie Boards & Cards", "Don Eskridge", "NV", 2, 360000);
        GameBoxes.GetById("BG02-04")!.TinhTrang = GameBoxStatus.Hong;
        GameBoxes.GetById("BG09-02")!.TinhTrang = GameBoxStatus.Hong;

        string[] names = ["Lê Minh Quân", "Phạm Thu Hà", "Nguyễn Đức Anh", "Trần Ngọc Linh", "Hoàng Nam",
            "Vũ Hải Yến", "Đỗ Khánh An", "Bùi Gia Huy", "Lý Minh Thư", "Ngô Tuấn Kiệt", "Phan Hải Đăng", "Lê Hà My"];
        for (var i = 1; i <= names.Length; i++)
            Members.Add(new Member { MaTheThanhVien = $"HV{i:D3}", HoTen = names[i-1],
                HangThe = i % 2 == 0 ? MemberTier.Thuong : MemberTier.SinhVien, SoDienThoai = $"090000{i:D4}" });

        int sequence = 0;
        void Rent(string box, int member, int age, int days = 7, int? returned = null)
        {
            var start = age == 0 ? DateTime.Now.AddMinutes(-1) : DateTime.Today.AddDays(-age).AddHours(9);
            RentalTickets.Add(new RentalTicket { MaPhieuThue = $"PT{++sequence:D3}", MaHopGame = box,
                MaTheThanhVien = $"HV{member:D3}", MaNhanVienChoThue = member % 2 == 1 ? "NV01" : "NV02",
                NgayThue = start, HanTra = start.Date.AddDays(days), NgayTraThucTe = returned.HasValue ? start.AddDays(returned.Value) : null,
                TinhTrang = returned.HasValue ? RentalStatus.DaTra : RentalStatus.DangThue });
            if (!returned.HasValue) GameBoxes.GetById(box)!.TinhTrang = GameBoxStatus.DangChoThue;
        }
        Rent("BG01-01", 1, 33, 10, 8);
        Rent("BG04-02", 2, 27, 7, 6);
        Rent("BG02-02", 4, 21, 7, 6);
        Rent("BG01-03", 8, 19, 14, 12);
        Rent("BG07-02", 7, 15, 7, 5);
        Rent("BG01-02", 3, 13, 7);
        Rent("BG06-01", 6, 11, 7);
        Rent("BG05-01", 5, 8, 14);
        Rent("BG03-02", 2, 7, 7);
        Rent("BG01-01", 4, 5, 7, 3);
        Rent("BG08-02", 1, 4, 10);
        Rent("BG04-01", 9, 3, 7, 2);
        Rent("BG02-01", 7, 2, 7);
        Rent("BG01-05", 2, 1, 14);
        Rent("BG03-01", 8, 0, 7);
    }
}
