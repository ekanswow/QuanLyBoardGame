using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IStaffRepository : IRepository<Staff>
    {
        Task<Staff?> GetByCredentialsAsync(string maNhanVien, string password);
    }
}
