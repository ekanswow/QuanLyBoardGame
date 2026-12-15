using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IGameCategoryRepository : IRepository<GameCategory>
    {
        /// <summary>
        /// Kiểm tra thể loại đã có tựa game nào thuộc về chưa
        /// </summary>
        bool HasBoardGames(string maTheLoai);
    }
}
