using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IMemberRepository : IRepository<Member>
    {
        Task<bool> HasRentalTicketsAsync(string maTheThanhVien);
        Task<List<Member>> SearchAsync(string? keyword, string? hangThe = null);
    }
}
