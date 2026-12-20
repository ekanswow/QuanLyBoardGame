using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IGameCategoryService
    {
        Task<List<GameCategory>> GetAllAsync();
        Task<GameCategory?> GetByIdAsync(string maTheLoai);
        Task<List<GameCategory>> SearchAsync(string? keyword);
        Task AddAsync(GameCategory category);
        Task UpdateAsync(GameCategory category);
        Task DeleteAsync(string maTheLoai);
    }
}
