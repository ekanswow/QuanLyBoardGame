using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class BoardGameService(IUnitOfWork unitOfWork) : IBoardGameService
    {
        public List<BoardGame> GetAll() => unitOfWork.BoardGames.GetAllWithDetails();

        public BoardGame? GetById(string maTuaGame)
        {
            if (string.IsNullOrWhiteSpace(maTuaGame))
                return null;

            return unitOfWork.BoardGames.GetByIdWithDetails(maTuaGame.Trim());
        }

        public List<BoardGame> GetByCategory(string maTheLoai)
        {
            if (string.IsNullOrWhiteSpace(maTheLoai))
                return [];

            return unitOfWork.BoardGames.GetByCategory(maTheLoai.Trim());
        }

        public List<BoardGame> Search(string? keyword, string? maTheLoai = null)
        {
            var list = string.IsNullOrWhiteSpace(maTheLoai)
                ? unitOfWork.BoardGames.GetAllWithDetails()
                : unitOfWork.BoardGames.GetByCategory(maTheLoai.Trim());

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

        public void Add(BoardGame boardGame)
        {
            EntityValidator.Validate(boardGame);
            boardGame.MaTuaGame = boardGame.MaTuaGame.Trim();
            boardGame.TenTuaGame = boardGame.TenTuaGame.Trim();
            boardGame.MaTheLoai = boardGame.MaTheLoai.Trim();

            TransactionHelper.Execute(unitOfWork, () =>
            {
                if (unitOfWork.GameCategories.GetById(boardGame.MaTheLoai) is null)
                    throw new InvalidOperationException($"Mã thể loại '{boardGame.MaTheLoai}' không tồn tại.");

                if (unitOfWork.BoardGames.GetById(boardGame.MaTuaGame) is not null)
                    throw new InvalidOperationException($"Mã tựa game '{boardGame.MaTuaGame}' đã tồn tại.");

                // Số lượng hộp game chỉ tăng thông qua phiếu nhập kho
                boardGame.SoLuong = 0;
                unitOfWork.BoardGames.Add(boardGame);
            });
        }

        public void Update(BoardGame boardGame)
        {
            EntityValidator.Validate(boardGame);
            boardGame.MaTuaGame = boardGame.MaTuaGame.Trim();
            boardGame.TenTuaGame = boardGame.TenTuaGame.Trim();
            boardGame.MaTheLoai = boardGame.MaTheLoai.Trim();

            TransactionHelper.Execute(unitOfWork, () =>
            {
                if (unitOfWork.GameCategories.GetById(boardGame.MaTheLoai) is null)
                    throw new InvalidOperationException($"Mã thể loại '{boardGame.MaTheLoai}' không tồn tại.");

                var existing = unitOfWork.BoardGames.GetById(boardGame.MaTuaGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{boardGame.MaTuaGame}'.");

                existing.TenTuaGame = boardGame.TenTuaGame;
                existing.NhaPhatHanh = boardGame.NhaPhatHanh;
                existing.TacGiaThietKe = boardGame.TacGiaThietKe;
                existing.MaTheLoai = boardGame.MaTheLoai;

                unitOfWork.BoardGames.Update(existing);
            });
        }

        public void Delete(string maTuaGame)
        {
            var id = EntityValidator.RequireNonEmpty(maTuaGame, "Mã tựa game");

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var existing = unitOfWork.BoardGames.GetById(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{id}'.");

                if (unitOfWork.BoardGames.HasGameBoxes(id) || existing.SoLuong > 0)
                    throw new InvalidOperationException("Không thể xóa tựa game đã có hộp game nhập kho.");

                if (unitOfWork.ImportTickets.GetByBoardGame(id).Count > 0)
                    throw new InvalidOperationException("Không thể xóa tựa game đã có lịch sử phiếu nhập.");

                unitOfWork.BoardGames.Remove(existing);
            });
        }
    }
}
