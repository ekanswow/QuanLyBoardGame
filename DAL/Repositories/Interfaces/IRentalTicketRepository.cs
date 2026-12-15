using DAL.DTOs;
using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IRentalTicketRepository : IRepository<RentalTicket>
    {
        List<RentalTicket> GetAllWithDetails();
        RentalTicket? GetByIdWithDetails(string maPhieuThue);
        List<RentalTicket> GetByStatus(string tinhTrang);

        /// <summary>
        /// Đếm số hộp game hội viên hiện ĐANG THUÊ (để kiểm tra giới hạn tối đa 3 hộp cùng lúc)
        /// </summary>
        int CountActiveRentals(string maTheThanhVien);

        /// <summary>
        /// Thống kê danh sách các tựa game "hot" có lượt thuê cao nhất (có thể lọc theo tháng/năm)
        /// </summary>
        List<TopBoardGameDTO> GetTopRentedBoardGames(int topCount, int? month = null, int? year = null);

        /// <summary>
        /// Báo cáo danh sách hội viên đang giữ hộp game quá hạn trả (lọc theo mã thẻ thành viên, hạng thẻ)
        /// </summary>
        List<OverdueMemberDTO> GetOverdueRentals(string? maTheThanhVien = null, string? hangThe = null);
    }
}
