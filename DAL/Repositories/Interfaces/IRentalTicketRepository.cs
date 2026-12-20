using DAL.DTOs;
using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IRentalTicketRepository : IRepository<RentalTicket>
    {
        Task<List<RentalTicket>> GetAllWithDetailsAsync();
        Task<RentalTicket?> GetByIdWithDetailsAsync(string maPhieuThue);
        Task<List<RentalTicket>> GetByStatusAsync(string tinhTrang);
        Task<int> CountActiveRentalsAsync(string maTheThanhVien);
        Task<List<TopBoardGameDTO>> GetTopRentedBoardGamesAsync(int topCount, int? month = null, int? year = null);
        Task<List<OverdueMemberDTO>> GetOverdueRentalsAsync(string? maTheThanhVien = null, string? hangThe = null);
    }
}
