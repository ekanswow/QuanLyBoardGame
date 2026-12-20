using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class GameCategoryRepository : Repository<GameCategory>, IGameCategoryRepository
    {
        public GameCategoryRepository(BoardGameContext context) : base(context)
        {
        }

        public override async Task<List<GameCategory>> GetAllAsync()
        {
            return await _context.GameCategories
                                 .AsNoTracking()
                                 .OrderBy(c => c.MaTheLoai)
                                 .ToListAsync();
        }

        public async Task<bool> HasBoardGamesAsync(string maTheLoai)
        {
            return await _context.BoardGames.AnyAsync(bg => bg.MaTheLoai == maTheLoai);
        }
    }
}
