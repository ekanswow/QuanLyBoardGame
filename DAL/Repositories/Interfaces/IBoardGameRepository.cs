using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IBoardGameRepository : IRepository<BoardGame>
    {
        List<BoardGame> GetAllWithDetails();
        List<BoardGame> GetByCategory(string maTheLoai);
        BoardGame? GetByIdWithDetails(string maTuaGame);

        /// <summary>
        /// Kiểm tra tựa game đã có hộp game vật lý nào nhập về kho chưa (để kiểm soát điều kiện xóa)
        /// </summary>
        bool HasGameBoxes(string maTuaGame);
    }
}
