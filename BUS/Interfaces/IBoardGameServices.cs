using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IBoardGameService
    {
        Task<List<BoardGame>> GetAllAsync();
        Task<BoardGame?> GetByIdAsync(string maTuaGame);
        Task<List<BoardGame>> GetByCategoryAsync(string maTheLoai);
        Task<List<BoardGame>> SearchAsync(string? keyword, string? maTheLoai = null);
        Task AddAsync(BoardGame boardGame);
        Task UpdateAsync(BoardGame boardGame);
        Task DeleteAsync(string maTuaGame);
    }
}
