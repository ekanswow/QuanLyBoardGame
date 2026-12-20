using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IGameBoxService
    {
        Task<List<GameBox>> GetAllAsync();
        Task<List<GameBox>> GetByBoardGameAsync(string maTuaGame);
        Task<List<GameBox>> GetAvailableBoxesAsync();
        Task<GameBox?> GetByIdAsync(string maHopGame);
        Task UpdateStatusAsync(string maHopGame, string tinhTrangMoi);
        Task DeleteAsync(string maHopGame);
    }
}
