using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    /// <summary>
    /// Hộp game vật lý cụ thể của một tựa game
    /// Tình trạng: "Nguyên vẹn tại quán", "Đang cho thuê về nhà", "Thiếu quân bài/Hỏng"
    /// </summary>
    public class GameBox
    {
        [Key]
        [StringLength(30)]
        public string MaHopGame { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [ForeignKey(nameof(BoardGame))]
        public string MaTuaGame { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TinhTrang { get; set; } = "Nguyên vẹn tại quán";

        // Navigation properties
        public virtual BoardGame? BoardGame { get; set; }

        // Quan hệ 1 - N: Một hộp game có lịch sử trong các phiếu thuê
        public virtual ICollection<RentalTicket> RentalTickets { get; set; } = new List<RentalTicket>();
    }
}
