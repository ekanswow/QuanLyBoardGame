using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        public MemberRepository(BoardGameContext context) : base(context)
        {
        }

        public override async Task<List<Member>> GetAllAsync()
        {
            return await _context.Members
                                 .AsNoTracking()
                                 .OrderBy(m => m.MaTheThanhVien)
                                 .ToListAsync();
        }

        public async Task<bool> HasRentalTicketsAsync(string maTheThanhVien)
        {
            return await _context.RentalTickets.AnyAsync(rt => rt.MaTheThanhVien == maTheThanhVien);
        }

        public async Task<List<Member>> SearchAsync(string? keyword, string? hangThe = null)
        {
            var query = _context.Members.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(m => m.MaTheThanhVien.Contains(kw) ||
                                         m.HoTen.Contains(kw) ||
                                         (m.SoDienThoai != null && m.SoDienThoai.Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(hangThe) && hangThe != "Tất cả")
            {
                query = query.Where(m => m.HangThe == hangThe);
            }

            return await query.OrderBy(m => m.MaTheThanhVien).ToListAsync();
        }
    }
}
