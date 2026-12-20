using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IGameCategoryRepository : IRepository<GameCategory>
    {
        Task<bool> HasBoardGamesAsync(string maTheLoai);
    }
}
