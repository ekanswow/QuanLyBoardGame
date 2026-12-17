using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IBoardGameService
    {
        List<BoardGame> GetAll();
        BoardGame? GetById(string maTuaGame);
        List<BoardGame> GetByCategory(string maTheLoai);
        List<BoardGame> Search(string? keyword, string? maTheLoai = null);
        void Add(BoardGame boardGame);
        void Update(BoardGame boardGame);
        void Delete(string maTuaGame);
    }
}
