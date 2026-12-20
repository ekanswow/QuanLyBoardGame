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

        public async Task<List<BoardGame>> GetAllWithDetailsAsync()
        {
            return await _context.BoardGames
                                 .AsNoTracking()
                                 .Include(bg => bg.GameCategory)
                                 .Include(bg => bg.GameBoxes)
                                 .OrderBy(bg => bg.MaTuaGame)
                                 .ToListAsync();
        }

        public async Task<List<BoardGame>> GetByCategoryAsync(string maTheLoai)
        {
            return await _context.BoardGames
                                 .AsNoTracking()
                                 .Include(bg => bg.GameCategory)
                                 .Include(bg => bg.GameBoxes)
                                 .Where(bg => bg.MaTheLoai == maTheLoai)
                                 .OrderBy(bg => bg.MaTuaGame)
                                 .ToListAsync();
        }

        public async Task<BoardGame?> GetByIdWithDetailsAsync(string maTuaGame)
        {
            return await _context.BoardGames
                                 .Include(bg => bg.GameCategory)
                                 .Include(bg => bg.GameBoxes)
                                 .FirstOrDefaultAsync(bg => bg.MaTuaGame == maTuaGame);
        }

        public async Task<bool> HasGameBoxesAsync(string maTuaGame)
        {
            return await _context.GameBoxes.AnyAsync(gb => gb.MaTuaGame == maTuaGame);
        }
    }
}
