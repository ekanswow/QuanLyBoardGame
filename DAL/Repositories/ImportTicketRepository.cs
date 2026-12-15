using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ImportTicketRepository : Repository<ImportTicket>, IImportTicketRepository
    {
        public ImportTicketRepository(BoardGameContext context) : base(context)
        {
        }

        public List<ImportTicket> GetAllWithDetails()
        {
            return _context.ImportTickets
                           .AsNoTracking()
                           .Include(it => it.BoardGame)
                           .Include(it => it.Staff)
                           .OrderByDescending(it => it.NgayNhap)
                           .ToList();
        }

        public ImportTicket? GetByIdWithDetails(string maPhieuNhap)
        {
            return _context.ImportTickets
                           .Include(it => it.BoardGame)
                           .Include(it => it.Staff)
                           .FirstOrDefault(it => it.MaPhieuNhap == maPhieuNhap);
        }

        public List<ImportTicket> GetByBoardGame(string maTuaGame)
        {
            return _context.ImportTickets
                           .AsNoTracking()
                           .Include(it => it.BoardGame)
                           .Include(it => it.Staff)
                           .Where(it => it.MaTuaGame == maTuaGame)
                           .OrderByDescending(it => it.NgayNhap)
                           .ToList();
        }
    }
}
