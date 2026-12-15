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

        public override List<GameCategory> GetAll()
        {
            return _context.GameCategories
                           .AsNoTracking()
                           .OrderBy(c => c.MaTheLoai)
                           .ToList();
        }

        public bool HasBoardGames(string maTheLoai)
        {
            return _context.BoardGames.Any(bg => bg.MaTheLoai == maTheLoai);
        }
    }
}
