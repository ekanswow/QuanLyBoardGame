using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IStaffService
    {
        Staff? Authenticate(string maNhanVien, string password);
        List<Staff> GetAll();
        Staff? GetById(string maNhanVien);
    }
}
