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

        public async Task<Staff?> GetByCredentialsAsync(string maNhanVien, string password)
        {
            return await _context.Staffs
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(s => s.MaNhanVien == maNhanVien && s.Password == password);
        }
    }
}
