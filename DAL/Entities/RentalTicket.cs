using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    /// <summary>
    /// Phiếu thuê Board Game mang về
    /// Tình trạng: "Đang thuê", "Đã trả"
    /// </summary>
    public class RentalTicket
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuThue { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [ForeignKey(nameof(GameBox))]
        public string MaHopGame { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [ForeignKey(nameof(Member))]
        public string MaTheThanhVien { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [ForeignKey(nameof(Staff))]
        public string MaNhanVienChoThue { get; set; } = string.Empty;

        public DateTime NgayThue { get; set; } = DateTime.Now;

        public DateTime HanTra { get; set; } = DateTime.Now.AddDays(7);

        public DateTime? NgayTraThucTe { get; set; }

        [Required]
        [StringLength(50)]
        public string TinhTrang { get; set; } = "Đang thuê";

        // Navigation properties
        public virtual GameBox? GameBox { get; set; }
        public virtual Member? Member { get; set; }
        public virtual Staff? Staff { get; set; }
    }
}
