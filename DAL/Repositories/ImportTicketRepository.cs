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

        public async Task<List<ImportTicket>> GetAllWithDetailsAsync()
        {
            return await _context.ImportTickets
                                 .AsNoTracking()
                                 .Include(it => it.BoardGame)
                                 .Include(it => it.Staff)
                                 .OrderByDescending(it => it.NgayNhap)
                                 .ToListAsync();
        }

        public async Task<ImportTicket?> GetByIdWithDetailsAsync(string maPhieuNhap)
        {
            return await _context.ImportTickets
                                 .Include(it => it.BoardGame)
                                 .Include(it => it.Staff)
                                 .FirstOrDefaultAsync(it => it.MaPhieuNhap == maPhieuNhap);
        }

        public async Task<List<ImportTicket>> GetByBoardGameAsync(string maTuaGame)
        {
            return await _context.ImportTickets
                                 .AsNoTracking()
                                 .Include(it => it.BoardGame)
                                 .Include(it => it.Staff)
                                 .Where(it => it.MaTuaGame == maTuaGame)
                                 .OrderByDescending(it => it.NgayNhap)
                                 .ToListAsync();
        }
    }
}
