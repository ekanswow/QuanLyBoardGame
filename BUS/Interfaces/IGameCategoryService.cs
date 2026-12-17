using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IGameCategoryService
    {
        List<GameCategory> GetAll();
        GameCategory? GetById(string maTheLoai);
        List<GameCategory> Search(string? keyword);
        void Add(GameCategory category);
        void Update(GameCategory category);
        void Delete(string maTheLoai);
    }
}