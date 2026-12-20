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
        public Task<List<GameBox>> GetAllAsync() => unitOfWork.GameBoxes.GetAllWithBoardGameAsync();

        public Task<List<GameBox>> GetByBoardGameAsync(string maTuaGame)
        {
            if (string.IsNullOrWhiteSpace(maTuaGame))
                return Task.FromResult<List<GameBox>>([]);

            return unitOfWork.GameBoxes.GetByBoardGameAsync(maTuaGame.Trim());
        }

        public Task<List<GameBox>> GetAvailableBoxesAsync() => unitOfWork.GameBoxes.GetAvailableBoxesAsync();

        public Task<GameBox?> GetByIdAsync(string maHopGame)
        {
            if (string.IsNullOrWhiteSpace(maHopGame))
                return Task.FromResult<GameBox?>(null);

            return unitOfWork.GameBoxes.GetByIdWithBoardGameAsync(maHopGame.Trim());
        }

        public Task UpdateStatusAsync(string maHopGame, string tinhTrangMoi)
        {
            var id = EntityValidator.RequireNonEmpty(maHopGame, "Mã hộp game");
            var status = EntityValidator.RequireNonEmpty(tinhTrangMoi, "Tình trạng mới");

            if (!BusinessConstants.GameBoxStatus.All.Contains(status))
                throw new InvalidOperationException(
                    $"Tình trạng hộp game không hợp lệ. Chỉ chấp nhận: {string.Join(", ", BusinessConstants.GameBoxStatus.All)}.");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var box = await unitOfWork.GameBoxes.GetByIdAsync(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy hộp game '{id}'.");

                if (await unitOfWork.GameBoxes.IsBeingRentedAsync(id))
                    throw new InvalidOperationException("Không thể đổi tình trạng thủ công khi hộp game đang được cho thuê.");

                if (status == BusinessConstants.GameBoxStatus.DangChoThue)
                    throw new InvalidOperationException("Trạng thái 'Đang cho thuê về nhà' chỉ được cập nhật thông qua nghiệp vụ tạo phiếu thuê.");

                box.TinhTrang = status;
                unitOfWork.GameBoxes.Update(box);
            });
        }

        public Task DeleteAsync(string maHopGame)
        {
            var id = EntityValidator.RequireNonEmpty(maHopGame, "Mã hộp game");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var box = await unitOfWork.GameBoxes.GetByIdAsync(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy hộp game '{id}'.");

                if (await unitOfWork.GameBoxes.IsBeingRentedAsync(id))
                    throw new InvalidOperationException("Không thể xóa hộp game đang được cho thuê.");

                if (await unitOfWork.RentalTickets.AnyAsync(rt => rt.MaHopGame == id))
                    throw new InvalidOperationException("Không thể xóa hộp game đã phát sinh lịch sử thuê.");

                var boardGame = await unitOfWork.BoardGames.GetByIdAsync(box.MaTuaGame);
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
