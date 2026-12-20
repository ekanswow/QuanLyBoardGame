using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IBoardGameRepository : IRepository<BoardGame>
    {
        Task<List<BoardGame>> GetAllWithDetailsAsync();
        Task<List<BoardGame>> GetByCategoryAsync(string maTheLoai);
        Task<BoardGame?> GetByIdWithDetailsAsync(string maTuaGame);
        Task<bool> HasGameBoxesAsync(string maTuaGame);
    }
}
