using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IImportTicketService
    {
        List<ImportTicket> GetAll();
        ImportTicket? GetById(string maPhieuNhap);
        List<ImportTicket> GetByBoardGame(string maTuaGame);
        void CreateImport(ImportTicket ticket);
    }
}
