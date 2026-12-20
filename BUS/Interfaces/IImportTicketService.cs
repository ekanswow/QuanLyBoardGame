using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IImportTicketService
    {
        Task<List<ImportTicket>> GetAllAsync();
        Task<ImportTicket?> GetByIdAsync(string maPhieuNhap);
        Task<List<ImportTicket>> GetByBoardGameAsync(string maTuaGame);
        Task CreateImportAsync(ImportTicket ticket);
        Task UpdateImportAsync(ImportTicket ticket);
        Task DeleteImportAsync(string maPhieuNhap);
    }
}
