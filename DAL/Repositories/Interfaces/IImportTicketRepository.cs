using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IImportTicketRepository : IRepository<ImportTicket>
    {
        List<ImportTicket> GetAllWithDetails();
        ImportTicket? GetByIdWithDetails(string maPhieuNhap);
        List<ImportTicket> GetByBoardGame(string maTuaGame);
    }
}
