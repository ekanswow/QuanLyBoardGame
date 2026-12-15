using System.ComponentModel.DataAnnotations;

namespace DAL.Entities
{
    /// <summary>
    /// Hội viên đăng ký thẻ thành viên thuê game mang về
    /// Hạng thẻ: "Sinh viên" hoặc "Thường"
    /// </summary>
    public class Member
    {
        [Key]
        [StringLength(20)]
        public string MaTheThanhVien { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string HangThe { get; set; } = "Thường";

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(20)]
        public string? SoDienThoai { get; set; }

        // Quan hệ 1 - N: Một hội viên có thể có nhiều phiếu thuê
        public virtual ICollection<RentalTicket> RentalTickets { get; set; } = new List<RentalTicket>();
    }
}
