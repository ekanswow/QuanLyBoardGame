using System.ComponentModel.DataAnnotations;

namespace DAL.Entities
{
    /// <summary>
    /// Thể loại game (VD: Chiến thuật, Nhập vai/Ma sói, Giải đố, Party Game)
    /// </summary>
    public class GameCategory
    {
        [Key]
        [StringLength(20)]
        public string MaTheLoai { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenTheLoai { get; set; } = string.Empty;

        [StringLength(500)]
        public string? MoTa { get; set; }

        // Quan hệ 1 - N: Một thể loại có nhiều tựa game
        public virtual ICollection<BoardGame> BoardGames { get; set; } = new List<BoardGame>();
    }
}
