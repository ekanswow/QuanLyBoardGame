using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GameCategories",
                columns: table => new
                {
                    MaTheLoai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenTheLoai = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MoTa = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameCategories", x => x.MaTheLoai);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    MaTheThanhVien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HangThe = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HoTen = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoDienThoai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.MaTheThanhVien);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    MaNhanVien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenNhanVien = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Password = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.MaNhanVien);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BoardGames",
                columns: table => new
                {
                    MaTuaGame = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenTuaGame = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NhaPhatHanh = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TacGiaThietKe = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    MaTheLoai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoardGames", x => x.MaTuaGame);
                    table.ForeignKey(
                        name: "FK_BoardGames_GameCategories_MaTheLoai",
                        column: x => x.MaTheLoai,
                        principalTable: "GameCategories",
                        principalColumn: "MaTheLoai",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GameBoxes",
                columns: table => new
                {
                    MaHopGame = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaTuaGame = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TinhTrang = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameBoxes", x => x.MaHopGame);
                    table.ForeignKey(
                        name: "FK_GameBoxes_BoardGames_MaTuaGame",
                        column: x => x.MaTuaGame,
                        principalTable: "BoardGames",
                        principalColumn: "MaTuaGame",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ImportTickets",
                columns: table => new
                {
                    MaPhieuNhap = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaTuaGame = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaNhanVienNhap = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayNhap = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SoLuongNhap = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportTickets", x => x.MaPhieuNhap);
                    table.ForeignKey(
                        name: "FK_ImportTickets_BoardGames_MaTuaGame",
                        column: x => x.MaTuaGame,
                        principalTable: "BoardGames",
                        principalColumn: "MaTuaGame",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImportTickets_Staffs_MaNhanVienNhap",
                        column: x => x.MaNhanVienNhap,
                        principalTable: "Staffs",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RentalTickets",
                columns: table => new
                {
                    MaPhieuThue = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaHopGame = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaTheThanhVien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaNhanVienChoThue = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayThue = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    HanTra = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    NgayTraThucTe = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    TinhTrang = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalTickets", x => x.MaPhieuThue);
                    table.ForeignKey(
                        name: "FK_RentalTickets_GameBoxes_MaHopGame",
                        column: x => x.MaHopGame,
                        principalTable: "GameBoxes",
                        principalColumn: "MaHopGame",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalTickets_Members_MaTheThanhVien",
                        column: x => x.MaTheThanhVien,
                        principalTable: "Members",
                        principalColumn: "MaTheThanhVien",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalTickets_Staffs_MaNhanVienChoThue",
                        column: x => x.MaNhanVienChoThue,
                        principalTable: "Staffs",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "GameCategories",
                columns: new[] { "MaTheLoai", "MoTa", "TenTheLoai" },
                values: new object[,]
                {
                    { "CT", "Trò chơi đòi hỏi tư duy, tính toán tài nguyên và lập kế hoạch", "Chiến thuật" },
                    { "GD", "Trò chơi suy luận logic, phá án và giải mã", "Giải đố" },
                    { "NV", "Trò chơi ẩn danh, suy luận xã hội và nhập vai theo nhóm", "Nhập vai / Ma sói" },
                    { "PG", "Trò chơi giải trí vui nhộn, dễ chơi cho nhóm đông người", "Party Game" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MaTheThanhVien", "HangThe", "HoTen", "SoDienThoai" },
                values: new object[,]
                {
                    { "HV001", "Sinh viên", "Lê Minh Quân", "0901234567" },
                    { "HV002", "Thường", "Phạm Thu Hà", "0912345678" },
                    { "HV003", "Sinh viên", "Nguyễn Đức Anh", "0987654321" }
                });

            migrationBuilder.InsertData(
                table: "Staffs",
                columns: new[] { "MaNhanVien", "Password", "TenNhanVien" },
                values: new object[,]
                {
                    { "NV01", "admin", "Nguyễn Thái Hoàng" },
                    { "NV02", "123", "Trần Minh Giang" }
                });

            migrationBuilder.InsertData(
                table: "BoardGames",
                columns: new[] { "MaTuaGame", "MaTheLoai", "NhaPhatHanh", "SoLuong", "TacGiaThietKe", "TenTuaGame" },
                values: new object[,]
                {
                    { "BG01", "CT", "KOSMOS", 3, "Klaus Teuber", "Catan" },
                    { "BG02", "CT", "Space Cowboys", 2, "Marc André", "Splendor" },
                    { "BG03", "PG", "Mattel", 2, "Merle Robbins", "Uno" },
                    { "BG04", "PG", "Exploding Kittens LLC", 2, "Elan Lee & Matthew Inman", "Exploding Kittens" },
                    { "BG05", "NV", "Bezier Games", 1, "Ted Alspach", "Ma Sói Ultimate Werewolf" }
                });

            migrationBuilder.InsertData(
                table: "GameBoxes",
                columns: new[] { "MaHopGame", "MaTuaGame", "TinhTrang" },
                values: new object[,]
                {
                    { "BG01-01", "BG01", "Nguyên vẹn tại quán" },
                    { "BG01-02", "BG01", "Đang cho thuê về nhà" },
                    { "BG01-03", "BG01", "Nguyên vẹn tại quán" },
                    { "BG02-01", "BG02", "Nguyên vẹn tại quán" },
                    { "BG02-02", "BG02", "Thiếu quân bài/Hỏng" },
                    { "BG03-01", "BG03", "Nguyên vẹn tại quán" },
                    { "BG03-02", "BG03", "Đang cho thuê về nhà" },
                    { "BG04-01", "BG04", "Nguyên vẹn tại quán" },
                    { "BG04-02", "BG04", "Nguyên vẹn tại quán" },
                    { "BG05-01", "BG05", "Nguyên vẹn tại quán" }
                });

            migrationBuilder.InsertData(
                table: "ImportTickets",
                columns: new[] { "MaPhieuNhap", "DonGia", "MaNhanVienNhap", "MaTuaGame", "NgayNhap", "SoLuongNhap" },
                values: new object[,]
                {
                    { "PN001", 850000m, "NV01", "BG01", new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { "PN002", 750000m, "NV01", "BG02", new DateTime(2026, 11, 5, 14, 30, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "RentalTickets",
                columns: new[] { "MaPhieuThue", "HanTra", "MaHopGame", "MaNhanVienChoThue", "MaTheThanhVien", "NgayThue", "NgayTraThucTe", "TinhTrang" },
                values: new object[,]
                {
                    { "PT001", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Unspecified), "BG01-01", "NV01", "HV001", new DateTime(2026, 11, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), "Đã trả" },
                    { "PT002", new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), "BG01-02", "NV01", "HV001", new DateTime(2026, 12, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), null, "Đang thuê" },
                    { "PT003", new DateTime(2026, 12, 22, 16, 0, 0, 0, DateTimeKind.Unspecified), "BG03-02", "NV02", "HV002", new DateTime(2026, 12, 12, 16, 0, 0, 0, DateTimeKind.Unspecified), null, "Đang thuê" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BoardGames_MaTheLoai",
                table: "BoardGames",
                column: "MaTheLoai");

            migrationBuilder.CreateIndex(
                name: "IX_GameBoxes_MaTuaGame",
                table: "GameBoxes",
                column: "MaTuaGame");

            migrationBuilder.CreateIndex(
                name: "IX_ImportTickets_MaNhanVienNhap",
                table: "ImportTickets",
                column: "MaNhanVienNhap");

            migrationBuilder.CreateIndex(
                name: "IX_ImportTickets_MaTuaGame",
                table: "ImportTickets",
                column: "MaTuaGame");

            migrationBuilder.CreateIndex(
                name: "IX_RentalTickets_MaHopGame",
                table: "RentalTickets",
                column: "MaHopGame");

            migrationBuilder.CreateIndex(
                name: "IX_RentalTickets_MaNhanVienChoThue",
                table: "RentalTickets",
                column: "MaNhanVienChoThue");

            migrationBuilder.CreateIndex(
                name: "IX_RentalTickets_MaTheThanhVien",
                table: "RentalTickets",
                column: "MaTheThanhVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImportTickets");

            migrationBuilder.DropTable(
                name: "RentalTickets");

            migrationBuilder.DropTable(
                name: "GameBoxes");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "BoardGames");

            migrationBuilder.DropTable(
                name: "GameCategories");
        }
    }
}
