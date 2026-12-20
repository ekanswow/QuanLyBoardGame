using DAL.DTOs;

namespace BUS.Interfaces
{
    public interface IReportService
    {
        Task<List<TopBoardGameDTO>> GetTopRentedBoardGamesAsync(int topCount = 10, int? month = null, int? year = null);
        Task<List<OverdueMemberDTO>> GetOverdueRentalsAsync(string? maTheThanhVien = null, string? hangThe = null);
    }
}
