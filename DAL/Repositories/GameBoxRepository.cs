using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class GameBoxRepository : Repository<GameBox>, IGameBoxRepository
    {
        public GameBoxRepository(BoardGameContext context) : base(context)
        {
        }

        public async Task<List<GameBox>> GetAllWithBoardGameAsync()
        {
            return await _context.GameBoxes
                                 .AsNoTracking()
                                 .Include(gb => gb.BoardGame)
                                 .ThenInclude(bg => bg!.GameCategory)
                                 .OrderBy(gb => gb.MaHopGame)
                                 .ToListAsync();
        }

        public async Task<List<GameBox>> GetByBoardGameAsync(string maTuaGame)
        {
            return await _context.GameBoxes
                                 .AsNoTracking()
                                 .Include(gb => gb.BoardGame)
                                 .Where(gb => gb.MaTuaGame == maTuaGame)
                                 .OrderBy(gb => gb.MaHopGame)
                                 .ToListAsync();
        }

        public async Task<GameBox?> GetByIdWithBoardGameAsync(string maHopGame)
        {
            return await _context.GameBoxes
                                 .Include(gb => gb.BoardGame)
                                 .FirstOrDefaultAsync(gb => gb.MaHopGame == maHopGame);
        }

        public async Task<List<GameBox>> GetAvailableBoxesAsync()
        {
            return await _context.GameBoxes
                                 .AsNoTracking()
                                 .Include(gb => gb.BoardGame)
                                 .Where(gb => gb.TinhTrang == "Nguyên vẹn tại quán")
                                 .OrderBy(gb => gb.MaHopGame)
                                 .ToListAsync();
        }

        public async Task<bool> IsBeingRentedAsync(string maHopGame)
        {
            return await _context.RentalTickets.AnyAsync(rt => rt.MaHopGame == maHopGame && rt.TinhTrang == "Đang thuê");
        }
    }
}
