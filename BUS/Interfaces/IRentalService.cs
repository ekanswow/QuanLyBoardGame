using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalTicket>> GetAllAsync();
        Task<List<RentalTicket>> GetActiveRentalsAsync();
        Task<RentalTicket?> GetByIdAsync(string maPhieuThue);
        Task<RentalTicket> CreateRentalAsync(string maPhieuThue, string maHopGame, string maTheThanhVien, string maNhanVienChoThue, int rentalDays = 7);
        Task<RentalTicket> CreateRentalAsync(string maPhieuThue, string maHopGame, string maTheThanhVien, string maNhanVienChoThue, DateTime hanTra);
        Task<RentalTicket> ReturnGameBoxAsync(string maPhieuThue, bool isDamaged = false, DateTime? returnDate = null);
    }
}
