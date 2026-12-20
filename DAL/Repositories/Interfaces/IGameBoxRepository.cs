using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IGameBoxRepository : IRepository<GameBox>
    {
        Task<List<GameBox>> GetAllWithBoardGameAsync();
        Task<List<GameBox>> GetByBoardGameAsync(string maTuaGame);
        Task<GameBox?> GetByIdWithBoardGameAsync(string maHopGame);
        Task<List<GameBox>> GetAvailableBoxesAsync();
        Task<bool> IsBeingRentedAsync(string maHopGame);
    }
}
