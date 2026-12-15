namespace DAL.DTOs
{
    /// <summary>
    /// DTO thống kê tựa game "hot" có lượt thuê cao nhất
    /// </summary>
    public class TopBoardGameDTO
    {
        public string MaTuaGame { get; set; } = string.Empty;
        public string TenTuaGame { get; set; } = string.Empty;
        public string TenTheLoai { get; set; } = string.Empty;
        public string NhaPhatHanh { get; set; } = string.Empty;
        public int SoLuotThue { get; set; }
    }

    /// <summary>
    /// DTO báo cáo hội viên đang giữ hộp game quá hạn trả
    /// </summary>
    public class OverdueMemberDTO
    {
        public string MaPhieuThue { get; set; } = string.Empty;
        public string MaTheThanhVien { get; set; } = string.Empty;
        public string HoTenHoiVien { get; set; } = string.Empty;
        public string HangThe { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string MaHopGame { get; set; } = string.Empty;
        public string TenTuaGame { get; set; } = string.Empty;
        public DateTime NgayThue { get; set; }
        public DateTime HanTra { get; set; }
        public int SoNgayQuaHan { get; set; }
    }
}
