using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IGameBoxRepository : IRepository<GameBox>
    {
        List<GameBox> GetAllWithBoardGame();
        List<GameBox> GetByBoardGame(string maTuaGame);
        GameBox? GetByIdWithBoardGame(string maHopGame);

        /// <summary>
        /// Lấy danh sách hộp game đang ở trạng thái "Nguyên vẹn tại quán" (sẵn sàng cho thuê)
        /// </summary>
        List<GameBox> GetAvailableBoxes();

        /// <summary>
        /// Kiểm tra hộp game có đang nằm trong phiếu thuê chưa trả không
        /// </summary>
        bool IsBeingRented(string maHopGame);
    }
}
