using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class GameCategoryService(IUnitOfWork unitOfWork) : IGameCategoryService
    {
        public Task<List<GameCategory>> GetAllAsync() => unitOfWork.GameCategories.GetAllAsync();

        public Task<GameCategory?> GetByIdAsync(string maTheLoai)
        {
            if (string.IsNullOrWhiteSpace(maTheLoai))
                return Task.FromResult<GameCategory?>(null);

            return unitOfWork.GameCategories.GetByIdAsync(maTheLoai.Trim());
        }

        public async Task<List<GameCategory>> SearchAsync(string? keyword)
        {
            var all = await unitOfWork.GameCategories.GetAllAsync();
            if (string.IsNullOrWhiteSpace(keyword))
                return all;

            var term = keyword.Trim();
            return all.Where(c =>
                c.MaTheLoai.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.TenTheLoai.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (c.MoTa != null && c.MoTa.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public Task AddAsync(GameCategory category)
        {
            EntityValidator.Validate(category);
            category.MaTheLoai = category.MaTheLoai.Trim();
            category.TenTheLoai = category.TenTheLoai.Trim();

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                if (await unitOfWork.GameCategories.GetByIdAsync(category.MaTheLoai) is not null)
                    throw new InvalidOperationException($"Mã thể loại '{category.MaTheLoai}' đã tồn tại.");

                unitOfWork.GameCategories.Add(category);
            });
        }

        public Task UpdateAsync(GameCategory category)
        {
            EntityValidator.Validate(category);
            category.MaTheLoai = category.MaTheLoai.Trim();
            category.TenTheLoai = category.TenTheLoai.Trim();

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.GameCategories.GetByIdAsync(category.MaTheLoai)
                    ?? throw new InvalidOperationException($"Không tìm thấy thể loại '{category.MaTheLoai}'.");

                existing.TenTheLoai = category.TenTheLoai;
                existing.MoTa = category.MoTa;
                unitOfWork.GameCategories.Update(existing);
            });
        }

        public Task DeleteAsync(string maTheLoai)
        {
            var id = EntityValidator.RequireNonEmpty(maTheLoai, "Mã thể loại");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.GameCategories.GetByIdAsync(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy thể loại '{id}'.");

                if (await unitOfWork.GameCategories.HasBoardGamesAsync(id))
                    throw new InvalidOperationException("Không thể xóa thể loại đang có tựa game thuộc về.");

                unitOfWork.GameCategories.Remove(existing);
            });
        }
    }
}
