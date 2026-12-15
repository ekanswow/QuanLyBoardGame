using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class BoardGameRepository : Repository<BoardGame>, IBoardGameRepository
    {
        public BoardGameRepository(BoardGameContext context) : base(context)
        {
        }

        public List<BoardGame> GetAllWithDetails()
        {
            return _context.BoardGames
                           .AsNoTracking()
                           .Include(bg => bg.GameCategory)
                           .Include(bg => bg.GameBoxes)
                           .OrderBy(bg => bg.MaTuaGame)
                           .ToList();
        }

        public List<BoardGame> GetByCategory(string maTheLoai)
        {
            return _context.BoardGames
                           .AsNoTracking()
                           .Include(bg => bg.GameCategory)
                           .Include(bg => bg.GameBoxes)
                           .Where(bg => bg.MaTheLoai == maTheLoai)
                           .OrderBy(bg => bg.MaTuaGame)
                           .ToList();
        }

        public BoardGame? GetByIdWithDetails(string maTuaGame)
        {
            return _context.BoardGames
                           .Include(bg => bg.GameCategory)
                           .Include(bg => bg.GameBoxes)
                           .FirstOrDefault(bg => bg.MaTuaGame == maTuaGame);
        }

        public bool HasGameBoxes(string maTuaGame)
        {
            return _context.GameBoxes.Any(gb => gb.MaTuaGame == maTuaGame);
        }
    }
}
