using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IImportTicketRepository : IRepository<ImportTicket>
    {
        Task<List<ImportTicket>> GetAllWithDetailsAsync();
        Task<ImportTicket?> GetByIdWithDetailsAsync(string maPhieuNhap);
        Task<List<ImportTicket>> GetByBoardGameAsync(string maTuaGame);
    }
}
