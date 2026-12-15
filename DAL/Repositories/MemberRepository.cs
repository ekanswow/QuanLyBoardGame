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

        public override List<Member> GetAll()
        {
            return _context.Members
                           .AsNoTracking()
                           .OrderBy(m => m.MaTheThanhVien)
                           .ToList();
        }

        public bool HasRentalTickets(string maTheThanhVien)
        {
            return _context.RentalTickets.Any(rt => rt.MaTheThanhVien == maTheThanhVien);
        }

        public List<Member> Search(string? keyword, string? hangThe = null)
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

            return query.OrderBy(m => m.MaTheThanhVien).ToList();
        }
    }
}
