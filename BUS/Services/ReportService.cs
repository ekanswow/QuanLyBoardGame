using BUS.Interfaces;
using DAL.DTOs;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class ReportService(IUnitOfWork unitOfWork) : IReportService
    {
        public Task<List<TopBoardGameDTO>> GetTopRentedBoardGamesAsync(int topCount = 10, int? month = null, int? year = null)
        {
            if (topCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(topCount), "Số lượng top phải lớn hơn 0.");

            if (month is < 1 or > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "Tháng phải nằm trong khoảng 1 đến 12.");

            if (year is < 2000 or > 2100)
                throw new ArgumentOutOfRangeException(nameof(year), "Năm thống kê không hợp lệ.");

            return unitOfWork.RentalTickets.GetTopRentedBoardGamesAsync(topCount, month, year);
        }

        public Task<List<OverdueMemberDTO>> GetOverdueRentalsAsync(string? maTheThanhVien = null, string? hangThe = null)
        {
            var memberId = string.IsNullOrWhiteSpace(maTheThanhVien) ? null : maTheThanhVien.Trim();
            var tier = string.IsNullOrWhiteSpace(hangThe) ? null : hangThe.Trim();

            return unitOfWork.RentalTickets.GetOverdueRentalsAsync(memberId, tier);
        }
    }
}
