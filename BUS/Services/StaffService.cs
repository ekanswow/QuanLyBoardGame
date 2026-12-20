using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class StaffService(IUnitOfWork unitOfWork) : IStaffService
    {
        public async Task<Staff?> AuthenticateAsync(string maNhanVien, string password)
        {
            var id = EntityValidator.RequireNonEmpty(maNhanVien, "Mã nhân viên");
            var pwd = EntityValidator.RequireNonEmpty(password, "Mật khẩu");

            var staff = await unitOfWork.Staffs.GetByCredentialsAsync(id, pwd);
            if (staff is null)
                return null;

            return new Staff
            {
                MaNhanVien = staff.MaNhanVien,
                TenNhanVien = staff.TenNhanVien,
                Password = string.Empty
            };
        }

        public Task<List<Staff>> GetAllAsync() => unitOfWork.Staffs.GetAllAsync();

        public Task<Staff?> GetByIdAsync(string maNhanVien)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien))
                return Task.FromResult<Staff?>(null);

            return unitOfWork.Staffs.GetByIdAsync(maNhanVien.Trim());
        }
    }
}
