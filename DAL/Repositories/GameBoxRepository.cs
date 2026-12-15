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

        public List<GameBox> GetAllWithBoardGame()
        {
            return _context.GameBoxes
                           .AsNoTracking()
                           .Include(gb => gb.BoardGame)
                           .ThenInclude(bg => bg!.GameCategory)
                           .OrderBy(gb => gb.MaHopGame)
                           .ToList();
        }

        public List<GameBox> GetByBoardGame(string maTuaGame)
        {
            return _context.GameBoxes
                           .AsNoTracking()
                           .Include(gb => gb.BoardGame)
                           .Where(gb => gb.MaTuaGame == maTuaGame)
                           .OrderBy(gb => gb.MaHopGame)
                           .ToList();
        }

        public GameBox? GetByIdWithBoardGame(string maHopGame)
        {
            return _context.GameBoxes
                           .Include(gb => gb.BoardGame)
                           .FirstOrDefault(gb => gb.MaHopGame == maHopGame);
        }

        public List<GameBox> GetAvailableBoxes()
        {
            return _context.GameBoxes
                           .AsNoTracking()
                           .Include(gb => gb.BoardGame)
                           .Where(gb => gb.TinhTrang == "Nguyên vẹn tại quán")
                           .OrderBy(gb => gb.MaHopGame)
                           .ToList();
        }

        public bool IsBeingRented(string maHopGame)
        {
            return _context.RentalTickets.Any(rt => rt.MaHopGame == maHopGame && rt.TinhTrang == "Đang thuê");
        }
    }
}
