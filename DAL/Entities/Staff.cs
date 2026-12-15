using System.ComponentModel.DataAnnotations;

namespace DAL.Entities
{
    /// <summary>
    /// Nhân viên quản lý kho Board Game và thực hiện nghiệp vụ cho thuê/trả tại quầy
    /// </summary>
    public class Staff
    {
        [Key]
        [StringLength(20)]
        public string MaNhanVien { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenNhanVien { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;

        // Quan hệ 1 - N: Nhân viên thực hiện nhiều phiếu nhập và phiếu thuê
        public virtual ICollection<ImportTicket> ImportTickets { get; set; } = new List<ImportTicket>();
        public virtual ICollection<RentalTicket> RentalTickets { get; set; } = new List<RentalTicket>();
    }
}
