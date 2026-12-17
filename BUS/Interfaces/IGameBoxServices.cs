using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IGameBoxService
    {
        List<GameBox> GetAll();
        List<GameBox> GetByBoardGame(string maTuaGame);
        List<GameBox> GetAvailableBoxes();
        GameBox? GetById(string maHopGame);
        void UpdateStatus(string maHopGame, string tinhTrangMoi);
        void Delete(string maHopGame);
    }
}
