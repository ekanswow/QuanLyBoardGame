using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class BoardGameService(IUnitOfWork unitOfWork) : IBoardGameService
    {
        public Task<List<BoardGame>> GetAllAsync() => unitOfWork.BoardGames.GetAllWithDetailsAsync();

        public Task<BoardGame?> GetByIdAsync(string maTuaGame)
        {
            if (string.IsNullOrWhiteSpace(maTuaGame))
                return Task.FromResult<BoardGame?>(null);

            return unitOfWork.BoardGames.GetByIdWithDetailsAsync(maTuaGame.Trim());
        }

        public Task<List<BoardGame>> GetByCategoryAsync(string maTheLoai)
        {
            if (string.IsNullOrWhiteSpace(maTheLoai))
                return Task.FromResult<List<BoardGame>>([]);

            return unitOfWork.BoardGames.GetByCategoryAsync(maTheLoai.Trim());
        }

        public async Task<List<BoardGame>> SearchAsync(string? keyword, string? maTheLoai = null)
        {
            var list = string.IsNullOrWhiteSpace(maTheLoai)
                ? await unitOfWork.BoardGames.GetAllWithDetailsAsync()
                : await unitOfWork.BoardGames.GetByCategoryAsync(maTheLoai.Trim());

            if (string.IsNullOrWhiteSpace(keyword))
                return list;

            var term = keyword.Trim();
            return list.Where(bg =>
                bg.MaTuaGame.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                bg.TenTuaGame.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                bg.NhaPhatHanh.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                bg.TacGiaThietKe.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Task AddAsync(BoardGame boardGame)
        {
            EntityValidator.Validate(boardGame);
            boardGame.MaTuaGame = boardGame.MaTuaGame.Trim();
            boardGame.TenTuaGame = boardGame.TenTuaGame.Trim();
            boardGame.MaTheLoai = boardGame.MaTheLoai.Trim();

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                if (await unitOfWork.GameCategories.GetByIdAsync(boardGame.MaTheLoai) is null)
                    throw new InvalidOperationException($"Mã thể loại '{boardGame.MaTheLoai}' không tồn tại.");

                if (await unitOfWork.BoardGames.GetByIdAsync(boardGame.MaTuaGame) is not null)
                    throw new InvalidOperationException($"Mã tựa game '{boardGame.MaTuaGame}' đã tồn tại.");

                boardGame.SoLuong = 0;
                unitOfWork.BoardGames.Add(boardGame);
            });
        }

        public Task UpdateAsync(BoardGame boardGame)
        {
            EntityValidator.Validate(boardGame);
            boardGame.MaTuaGame = boardGame.MaTuaGame.Trim();
            boardGame.TenTuaGame = boardGame.TenTuaGame.Trim();
            boardGame.MaTheLoai = boardGame.MaTheLoai.Trim();

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                if (await unitOfWork.GameCategories.GetByIdAsync(boardGame.MaTheLoai) is null)
                    throw new InvalidOperationException($"Mã thể loại '{boardGame.MaTheLoai}' không tồn tại.");

                var existing = await unitOfWork.BoardGames.GetByIdAsync(boardGame.MaTuaGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{boardGame.MaTuaGame}'.");

                existing.TenTuaGame = boardGame.TenTuaGame;
                existing.NhaPhatHanh = boardGame.NhaPhatHanh;
                existing.TacGiaThietKe = boardGame.TacGiaThietKe;
                existing.MaTheLoai = boardGame.MaTheLoai;

                unitOfWork.BoardGames.Update(existing);
            });
        }

        public Task DeleteAsync(string maTuaGame)
        {
            var id = EntityValidator.RequireNonEmpty(maTuaGame, "Mã tựa game");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.BoardGames.GetByIdAsync(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{id}'.");

                if (await unitOfWork.BoardGames.HasGameBoxesAsync(id) || existing.SoLuong > 0)
                    throw new InvalidOperationException("Không thể xóa tựa game đã có hộp game nhập kho.");

                if ((await unitOfWork.ImportTickets.GetByBoardGameAsync(id)).Count > 0)
                    throw new InvalidOperationException("Không thể xóa tựa game đã có lịch sử phiếu nhập.");

                unitOfWork.BoardGames.Remove(existing);
            });
        }
    }
}
