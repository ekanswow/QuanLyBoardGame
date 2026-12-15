using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IMemberRepository : IRepository<Member>
    {
        /// <summary>
        /// Kiểm tra hội viên đã từng phát sinh giao dịch thuê game tại quán chưa (để kiểm soát điều kiện xóa)
        /// </summary>
        bool HasRentalTickets(string maTheThanhVien);

        List<Member> Search(string? keyword, string? hangThe = null);
    }
}
