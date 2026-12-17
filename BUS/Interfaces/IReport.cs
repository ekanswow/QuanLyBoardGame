using DAL.DTOs;

namespace BUS.Interfaces
{
    public interface IReportService
    {
        List<TopBoardGameDTO> GetTopRentedBoardGames(int topCount = 10, int? month = null, int? year = null);
        List<OverdueMemberDTO> GetOverdueRentals(string? maTheThanhVien = null, string? hangThe = null);
    }
}
