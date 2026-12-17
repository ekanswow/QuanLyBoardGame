using BUS.Constants;
using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class GameBoxService(IUnitOfWork unitOfWork) : IGameBoxService
    {
        public List<GameBox> GetAll() => unitOfWork.GameBoxes.GetAllWithBoardGame();

        public List<GameBox> GetByBoardGame(string maTuaGame)
        {
            if (string.IsNullOrWhiteSpace(maTuaGame))
                return [];

            return unitOfWork.GameBoxes.GetByBoardGame(maTuaGame.Trim());
        }

        public List<GameBox> GetAvailableBoxes() => unitOfWork.GameBoxes.GetAvailableBoxes();

        public GameBox? GetById(string maHopGame)
        {
            if (string.IsNullOrWhiteSpace(maHopGame))
                return null;

            return unitOfWork.GameBoxes.GetByIdWithBoardGame(maHopGame.Trim());
        }

        public void UpdateStatus(string maHopGame, string tinhTrangMoi)
        {
            var id = EntityValidator.RequireNonEmpty(maHopGame, "Mã hộp game");
            var status = EntityValidator.RequireNonEmpty(tinhTrangMoi, "Tình trạng mới");

            if (!BusinessConstants.GameBoxStatus.All.Contains(status))
                throw new InvalidOperationException(
                    $"Tình trạng hộp game không hợp lệ. Chỉ chấp nhận: {string.Join(", ", BusinessConstants.GameBoxStatus.All)}.");

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var box = unitOfWork.GameBoxes.GetById(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy hộp game '{id}'.");

                if (unitOfWork.GameBoxes.IsBeingRented(id))
                    throw new InvalidOperationException("Không thể đổi tình trạng thủ công khi hộp game đang được cho thuê.");

                if (status == BusinessConstants.GameBoxStatus.DangChoThue)
                    throw new InvalidOperationException("Trạng thái 'Đang cho thuê về nhà' chỉ được cập nhật thông qua nghiệp vụ tạo phiếu thuê.");

                box.TinhTrang = status;
                unitOfWork.GameBoxes.Update(box);
            });
        }

        public void Delete(string maHopGame)
        {
            var id = EntityValidator.RequireNonEmpty(maHopGame, "Mã hộp game");

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var box = unitOfWork.GameBoxes.GetById(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy hộp game '{id}'.");

                if (unitOfWork.GameBoxes.IsBeingRented(id))
                    throw new InvalidOperationException("Không thể xóa hộp game đang được cho thuê.");

                if (unitOfWork.RentalTickets.Any(rt => rt.MaHopGame == id))
                    throw new InvalidOperationException("Không thể xóa hộp game đã phát sinh lịch sử thuê.");

                var boardGame = unitOfWork.BoardGames.GetById(box.MaTuaGame);
                if (boardGame is not null && boardGame.SoLuong > 0)
                {
                    boardGame.SoLuong -= 1;
                    unitOfWork.BoardGames.Update(boardGame);
                }

                unitOfWork.GameBoxes.Remove(box);
            });
        }
    }
}
