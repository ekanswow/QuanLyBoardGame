using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class StaffService(IUnitOfWork unitOfWork) : IStaffService
    {
        public Staff? Authenticate(string maNhanVien, string password)
        {
            var id = EntityValidator.RequireNonEmpty(maNhanVien, "Mã nhân viên");
            var pwd = EntityValidator.RequireNonEmpty(password, "Mật khẩu");

            var staff = unitOfWork.Staffs.GetByCredentials(id, pwd);
            if (staff is null)
                return null;

            // Trả về bản sao không chứa mật khẩu để tránh lộ thông tin lên GUI
            return new Staff
            {
                MaNhanVien = staff.MaNhanVien,
                TenNhanVien = staff.TenNhanVien,
                Password = string.Empty
            };
        }

        public List<Staff> GetAll() => unitOfWork.Staffs.GetAll();

        public Staff? GetById(string maNhanVien)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien))
                return null;

            return unitOfWork.Staffs.GetById(maNhanVien.Trim());
        }
    }
}
