using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class GameCategoryService(IUnitOfWork unitOfWork) : IGameCategoryService
    {
        public List<GameCategory> GetAll() => unitOfWork.GameCategories.GetAll();

        public GameCategory? GetById(string maTheLoai)
        {
            if (string.IsNullOrWhiteSpace(maTheLoai))
                return null;

            return unitOfWork.GameCategories.GetById(maTheLoai.Trim());
        }

        public List<GameCategory> Search(string? keyword)
        {
            var all = unitOfWork.GameCategories.GetAll();
            if (string.IsNullOrWhiteSpace(keyword))
                return all;

            var term = keyword.Trim();
            return all.Where(c =>
                c.MaTheLoai.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.TenTheLoai.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (c.MoTa != null && c.MoTa.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public void Add(GameCategory category)
        {
            EntityValidator.Validate(category);
            category.MaTheLoai = category.MaTheLoai.Trim();
            category.TenTheLoai = category.TenTheLoai.Trim();

            TransactionHelper.Execute(unitOfWork, () =>
            {
                if (unitOfWork.GameCategories.GetById(category.MaTheLoai) is not null)
                    throw new InvalidOperationException($"Mã thể loại '{category.MaTheLoai}' đã tồn tại.");

                unitOfWork.GameCategories.Add(category);
            });
        }

        public void Update(GameCategory category)
        {
            EntityValidator.Validate(category);
            category.MaTheLoai = category.MaTheLoai.Trim();
            category.TenTheLoai = category.TenTheLoai.Trim();

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var existing = unitOfWork.GameCategories.GetById(category.MaTheLoai)
                    ?? throw new InvalidOperationException($"Không tìm thấy thể loại '{category.MaTheLoai}'.");

                existing.TenTheLoai = category.TenTheLoai;
                existing.MoTa = category.MoTa;
                unitOfWork.GameCategories.Update(existing);
            });
        }

        public void Delete(string maTheLoai)
        {
            var id = EntityValidator.RequireNonEmpty(maTheLoai, "Mã thể loại");

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var existing = unitOfWork.GameCategories.GetById(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy thể loại '{id}'.");

                if (unitOfWork.GameCategories.HasBoardGames(id))
                    throw new InvalidOperationException("Không thể xóa thể loại đang có tựa game thuộc về.");

                unitOfWork.GameCategories.Remove(existing);
            });
        }
    }
}
