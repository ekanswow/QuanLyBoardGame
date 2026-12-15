using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class StaffRepository : Repository<Staff>, IStaffRepository
    {
        public StaffRepository(BoardGameContext context) : base(context)
        {
        }

        public Staff? GetByCredentials(string maNhanVien, string password)
        {
            return _context.Staffs
                           .AsNoTracking()
                           .FirstOrDefault(s => s.MaNhanVien == maNhanVien && s.Password == password);
        }
    }
}
