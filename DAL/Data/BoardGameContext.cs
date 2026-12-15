using System.Configuration;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data
{
    public class BoardGameContext : DbContext
    {
        public DbSet<GameCategory> GameCategories { get; set; } = null!;
        public DbSet<BoardGame> BoardGames { get; set; } = null!;
        public DbSet<GameBox> GameBoxes { get; set; } = null!;
        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<Staff> Staffs { get; set; } = null!;
        public DbSet<ImportTicket> ImportTickets { get; set; } = null!;
        public DbSet<RentalTicket> RentalTickets { get; set; } = null!;

        public BoardGameContext()
        {
        }

        public BoardGameContext(DbContextOptions<BoardGameContext> options) : base(options)
        {
        }

        public static string GetConnectionString()
        {
            string connStr = ConfigurationManager.ConnectionStrings["BoardGameDB"]?.ConnectionString ?? string.Empty;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                connStr = "server=localhost;port=3306;database=QuanLyBoardGameDB;user=root;password=Hoang6799;";
            }
            return connStr;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connStr = GetConnectionString();
                try
                {
                    var serverVersion = ServerVersion.AutoDetect(connStr);
                    optionsBuilder.UseMySql(connStr, serverVersion);
                }
                catch
                {
                    optionsBuilder.UseMySql(connStr, new MySqlServerVersion(new Version(8, 0, 36)));
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình quan hệ và DeleteBehavior.Restrict để bảo vệ toàn vẹn dữ liệu
            modelBuilder.Entity<BoardGame>()
                .HasOne(bg => bg.GameCategory)
                .WithMany(gc => gc.BoardGames)
                .HasForeignKey(bg => bg.MaTheLoai)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GameBox>()
                .HasOne(gb => gb.BoardGame)
                .WithMany(bg => bg.GameBoxes)
                .HasForeignKey(gb => gb.MaTuaGame)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImportTicket>()
                .HasOne(it => it.BoardGame)
                .WithMany(bg => bg.ImportTickets)
                .HasForeignKey(it => it.MaTuaGame)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImportTicket>()
                .HasOne(it => it.Staff)
                .WithMany(s => s.ImportTickets)
                .HasForeignKey(it => it.MaNhanVienNhap)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RentalTicket>()
                .HasOne(rt => rt.GameBox)
                .WithMany(gb => gb.RentalTickets)
                .HasForeignKey(rt => rt.MaHopGame)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RentalTicket>()
                .HasOne(rt => rt.Member)
                .WithMany(m => m.RentalTickets)
                .HasForeignKey(rt => rt.MaTheThanhVien)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RentalTicket>()
                .HasOne(rt => rt.Staff)
                .WithMany(s => s.RentalTickets)
                .HasForeignKey(rt => rt.MaNhanVienChoThue)
                .OnDelete(DeleteBehavior.Restrict);

            // =================================================================
            // SEED DATA MẪU CHO MÔ HÌNH BOARD GAME CAFE
            // =================================================================

            // 1. Nhân viên (Staff)
            modelBuilder.Entity<Staff>().HasData(
                new Staff { MaNhanVien = "NV01", TenNhanVien = "Nguyễn Thái Hoàng", Password = "admin" },
                new Staff { MaNhanVien = "NV02", TenNhanVien = "Trần Minh Giang", Password = "123" }
            );

            // 2. Thể loại game (GameCategory)
            modelBuilder.Entity<GameCategory>().HasData(
                new GameCategory { MaTheLoai = "CT", TenTheLoai = "Chiến thuật", MoTa = "Trò chơi đòi hỏi tư duy, tính toán tài nguyên và lập kế hoạch" },
                new GameCategory { MaTheLoai = "NV", TenTheLoai = "Nhập vai / Ma sói", MoTa = "Trò chơi ẩn danh, suy luận xã hội và nhập vai theo nhóm" },
                new GameCategory { MaTheLoai = "GD", TenTheLoai = "Giải đố", MoTa = "Trò chơi suy luận logic, phá án và giải mã" },
                new GameCategory { MaTheLoai = "PG", TenTheLoai = "Party Game", MoTa = "Trò chơi giải trí vui nhộn, dễ chơi cho nhóm đông người" }
            );

            // 3. Tựa game (BoardGame)
            modelBuilder.Entity<BoardGame>().HasData(
                new BoardGame
                {
                    MaTuaGame = "BG01",
                    TenTuaGame = "Catan",
                    NhaPhatHanh = "KOSMOS",
                    TacGiaThietKe = "Klaus Teuber",
                    SoLuong = 3,
                    MaTheLoai = "CT"
                },
                new BoardGame
                {
                    MaTuaGame = "BG02",
                    TenTuaGame = "Splendor",
                    NhaPhatHanh = "Space Cowboys",
                    TacGiaThietKe = "Marc André",
                    SoLuong = 2,
                    MaTheLoai = "CT"
                },
                new BoardGame
                {
                    MaTuaGame = "BG03",
                    TenTuaGame = "Uno",
                    NhaPhatHanh = "Mattel",
                    TacGiaThietKe = "Merle Robbins",
                    SoLuong = 2,
                    MaTheLoai = "PG"
                },
                new BoardGame
                {
                    MaTuaGame = "BG04",
                    TenTuaGame = "Exploding Kittens",
                    NhaPhatHanh = "Exploding Kittens LLC",
                    TacGiaThietKe = "Elan Lee & Matthew Inman",
                    SoLuong = 2,
                    MaTheLoai = "PG"
                },
                new BoardGame
                {
                    MaTuaGame = "BG05",
                    TenTuaGame = "Ma Sói Ultimate Werewolf",
                    NhaPhatHanh = "Bezier Games",
                    TacGiaThietKe = "Ted Alspach",
                    SoLuong = 1,
                    MaTheLoai = "NV"
                }
            );

            // 4. Hộp game vật lý (GameBox)
            modelBuilder.Entity<GameBox>().HasData(
                new GameBox { MaHopGame = "BG01-01", MaTuaGame = "BG01", TinhTrang = "Nguyên vẹn tại quán" },
                new GameBox { MaHopGame = "BG01-02", MaTuaGame = "BG01", TinhTrang = "Đang cho thuê về nhà" },
                new GameBox { MaHopGame = "BG01-03", MaTuaGame = "BG01", TinhTrang = "Nguyên vẹn tại quán" },
                new GameBox { MaHopGame = "BG02-01", MaTuaGame = "BG02", TinhTrang = "Nguyên vẹn tại quán" },
                new GameBox { MaHopGame = "BG02-02", MaTuaGame = "BG02", TinhTrang = "Thiếu quân bài/Hỏng" },
                new GameBox { MaHopGame = "BG03-01", MaTuaGame = "BG03", TinhTrang = "Nguyên vẹn tại quán" },
                new GameBox { MaHopGame = "BG03-02", MaTuaGame = "BG03", TinhTrang = "Đang cho thuê về nhà" },
                new GameBox { MaHopGame = "BG04-01", MaTuaGame = "BG04", TinhTrang = "Nguyên vẹn tại quán" },
                new GameBox { MaHopGame = "BG04-02", MaTuaGame = "BG04", TinhTrang = "Nguyên vẹn tại quán" },
                new GameBox { MaHopGame = "BG05-01", MaTuaGame = "BG05", TinhTrang = "Nguyên vẹn tại quán" }
            );

            // 5. Hội viên (Member)
            modelBuilder.Entity<Member>().HasData(
                new Member { MaTheThanhVien = "HV001", HangThe = "Sinh viên", HoTen = "Lê Minh Quân", SoDienThoai = "0901234567" },
                new Member { MaTheThanhVien = "HV002", HangThe = "Thường", HoTen = "Phạm Thu Hà", SoDienThoai = "0912345678" },
                new Member { MaTheThanhVien = "HV003", HangThe = "Sinh viên", HoTen = "Nguyễn Đức Anh", SoDienThoai = "0987654321" }
            );

            // 6. Phiếu nhập mẫu (ImportTicket)
            modelBuilder.Entity<ImportTicket>().HasData(
                new ImportTicket
                {
                    MaPhieuNhap = "PN001",
                    MaTuaGame = "BG01",
                    MaNhanVienNhap = "NV01",
                    NgayNhap = new DateTime(2026, 11, 1, 9, 0, 0),
                    SoLuongNhap = 3,
                    DonGia = 850000m
                },
                new ImportTicket
                {
                    MaPhieuNhap = "PN002",
                    MaTuaGame = "BG02",
                    MaNhanVienNhap = "NV01",
                    NgayNhap = new DateTime(2026, 11, 5, 14, 30, 0),
                    SoLuongNhap = 2,
                    DonGia = 750000m
                }
            );

            // 7. Phiếu thuê mẫu (RentalTicket) - gồm 1 phiếu đã trả, 1 phiếu đang thuê đúng hạn, 1 phiếu quá hạn
            modelBuilder.Entity<RentalTicket>().HasData(
                new RentalTicket
                {
                    MaPhieuThue = "PT001",
                    MaHopGame = "BG01-01",
                    MaTheThanhVien = "HV001",
                    MaNhanVienChoThue = "NV01",
                    NgayThue = new DateTime(2026, 11, 10, 10, 0, 0),
                    HanTra = new DateTime(2026, 11, 17, 10, 0, 0),
                    NgayTraThucTe = new DateTime(2026, 11, 16, 15, 0, 0),
                    TinhTrang = "Đã trả"
                },
                new RentalTicket
                {
                    MaPhieuThue = "PT002",
                    MaHopGame = "BG01-02",
                    MaTheThanhVien = "HV001",
                    MaNhanVienChoThue = "NV01",
                    NgayThue = new DateTime(2026, 12, 1, 14, 0, 0),
                    HanTra = new DateTime(2026, 12, 8, 14, 0, 0),
                    NgayTraThucTe = null,
                    TinhTrang = "Đang thuê"
                },
                new RentalTicket
                {
                    MaPhieuThue = "PT003",
                    MaHopGame = "BG03-02",
                    MaTheThanhVien = "HV002",
                    MaNhanVienChoThue = "NV02",
                    NgayThue = new DateTime(2026, 12, 12, 16, 0, 0),
                    HanTra = new DateTime(2026, 12, 22, 16, 0, 0),
                    NgayTraThucTe = null,
                    TinhTrang = "Đang thuê"
                }
            );
        }
    }
}
