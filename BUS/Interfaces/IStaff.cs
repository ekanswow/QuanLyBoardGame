using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IStaffService
    {
        Task<Staff?> AuthenticateAsync(string maNhanVien, string password);
        Task<List<Staff>> GetAllAsync();
        Task<Staff?> GetByIdAsync(string maNhanVien);
    }
}
