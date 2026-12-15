using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IStaffRepository : IRepository<Staff>
    {
        /// <summary>
        /// Xác thực tài khoản đăng nhập của nhân viên
        /// </summary>
        Staff? GetByCredentials(string maNhanVien, string password);
    }
}
