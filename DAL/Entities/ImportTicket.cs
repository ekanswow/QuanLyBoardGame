using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    /// <summary>
    /// Phiếu nhập tựa game mới hoặc nhập bổ sung hộp game vào quán
    /// </summary>
    public class ImportTicket
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuNhap { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [ForeignKey(nameof(BoardGame))]
        public string MaTuaGame { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [ForeignKey(nameof(Staff))]
        public string MaNhanVienNhap { get; set; } = string.Empty;

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        public int SoLuongNhap { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        // Navigation properties
        public virtual BoardGame? BoardGame { get; set; }
        public virtual Staff? Staff { get; set; }
    }
}
