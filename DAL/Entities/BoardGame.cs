using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    /// <summary>
    /// Tựa game (VD: Catan, Splendor, Uno, Exploding Kittens)
    /// </summary>
    public class BoardGame
    {
        [Key]
        [StringLength(20)]
        public string MaTuaGame { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string TenTuaGame { get; set; } = string.Empty;

        [StringLength(150)]
        public string NhaPhatHanh { get; set; } = string.Empty;

        [StringLength(150)]
        public string TacGiaThietKe { get; set; } = string.Empty;

        public int SoLuong { get; set; } = 0;

        [Required]
        [StringLength(20)]
        [ForeignKey(nameof(GameCategory))]
        public string MaTheLoai { get; set; } = string.Empty;

        // Navigation properties
        public virtual GameCategory? GameCategory { get; set; }

        // Quan hệ 1 - N: Một tựa game có nhiều hộp game vật lý
        public virtual ICollection<GameBox> GameBoxes { get; set; } = new List<GameBox>();

        // Quan hệ 1 - N: Một tựa game có thể xuất hiện trong nhiều phiếu nhập
        public virtual ICollection<ImportTicket> ImportTickets { get; set; } = new List<ImportTicket>();
    }
}
