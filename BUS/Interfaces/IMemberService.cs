using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IMemberService
    {
        Task<List<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(string maTheThanhVien);
        Task<List<Member>> SearchAsync(string? keyword, string? hangThe = null);
        Task AddAsync(Member member);
        Task UpdateAsync(Member member);
        Task DeleteAsync(string maTheThanhVien);
    }
}
