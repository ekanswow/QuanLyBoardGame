using BUS.Constants;
using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class ImportTicketService(IUnitOfWork unitOfWork) : IImportTicketService
    {
        public Task<List<ImportTicket>> GetAllAsync() => unitOfWork.ImportTickets.GetAllWithDetailsAsync();

        public Task<ImportTicket?> GetByIdAsync(string maPhieuNhap)
        {
            if (string.IsNullOrWhiteSpace(maPhieuNhap))
                return Task.FromResult<ImportTicket?>(null);

            return unitOfWork.ImportTickets.GetByIdWithDetailsAsync(maPhieuNhap.Trim());
        }

        public Task<List<ImportTicket>> GetByBoardGameAsync(string maTuaGame)
        {
            if (string.IsNullOrWhiteSpace(maTuaGame))
                return Task.FromResult<List<ImportTicket>>([]);

            return unitOfWork.ImportTickets.GetByBoardGameAsync(maTuaGame.Trim());
        }

        public Task CreateImportAsync(ImportTicket ticket)
        {
            EntityValidator.Validate(ticket);
            ticket.MaPhieuNhap = ticket.MaPhieuNhap.Trim();
            ticket.MaTuaGame = ticket.MaTuaGame.Trim();
            ticket.MaNhanVienNhap = ticket.MaNhanVienNhap.Trim();

            if (ticket.SoLuongNhap <= 0)
                throw new InvalidOperationException("Số lượng nhập phải lớn hơn 0.");

            if (ticket.DonGia < 0)
                throw new InvalidOperationException("Đơn giá nhập không được âm.");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                if (await unitOfWork.ImportTickets.GetByIdAsync(ticket.MaPhieuNhap) is not null)
                    throw new InvalidOperationException($"Mã phiếu nhập '{ticket.MaPhieuNhap}' đã tồn tại.");

                var boardGame = await unitOfWork.BoardGames.GetByIdAsync(ticket.MaTuaGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{ticket.MaTuaGame}'.");

                if (await unitOfWork.Staffs.GetByIdAsync(ticket.MaNhanVienNhap) is null)
                    throw new InvalidOperationException($"Không tìm thấy nhân viên '{ticket.MaNhanVienNhap}'.");

                var newBoxes = await BuildNewBoxesAsync(boardGame.MaTuaGame, ticket.SoLuongNhap);

                unitOfWork.ImportTickets.Add(ticket);
                unitOfWork.GameBoxes.AddRange(newBoxes);

                boardGame.SoLuong += ticket.SoLuongNhap;
                unitOfWork.BoardGames.Update(boardGame);
            });
        }

        public Task UpdateImportAsync(ImportTicket ticket)
        {
            EntityValidator.Validate(ticket);
            ticket.MaPhieuNhap = ticket.MaPhieuNhap.Trim();
            ticket.MaTuaGame = ticket.MaTuaGame.Trim();
            ticket.MaNhanVienNhap = ticket.MaNhanVienNhap.Trim();

            if (ticket.SoLuongNhap <= 0)
                throw new InvalidOperationException("Số lượng nhập phải lớn hơn 0.");

            if (ticket.DonGia < 0)
                throw new InvalidOperationException("Đơn giá nhập không được âm.");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.ImportTickets.GetByIdAsync(ticket.MaPhieuNhap)
                    ?? throw new InvalidOperationException($"Không tìm thấy phiếu nhập '{ticket.MaPhieuNhap}'.");

                var newGame = await unitOfWork.BoardGames.GetByIdAsync(ticket.MaTuaGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{ticket.MaTuaGame}'.");

                if (existing.MaTuaGame == ticket.MaTuaGame)
                {
                    int diff = ticket.SoLuongNhap - existing.SoLuongNhap;
                    if (diff > 0)
                    {
                        var added = await BuildNewBoxesAsync(newGame.MaTuaGame, diff);
                        unitOfWork.GameBoxes.AddRange(added);
                        newGame.SoLuong += diff;
                        unitOfWork.BoardGames.Update(newGame);
                    }
                    else if (diff < 0)
                    {
                        await RemoveUnusedBoxesAsync(newGame, -diff);
                    }
                }
                else
                {
                    var oldGame = await unitOfWork.BoardGames.GetByIdAsync(existing.MaTuaGame)
                        ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{existing.MaTuaGame}'.");

                    await RemoveUnusedBoxesAsync(oldGame, existing.SoLuongNhap);

                    var added = await BuildNewBoxesAsync(newGame.MaTuaGame, ticket.SoLuongNhap);
                    unitOfWork.GameBoxes.AddRange(added);
                    newGame.SoLuong += ticket.SoLuongNhap;
                    unitOfWork.BoardGames.Update(newGame);
                }

                existing.MaTuaGame = ticket.MaTuaGame;
                existing.NgayNhap = ticket.NgayNhap;
                existing.SoLuongNhap = ticket.SoLuongNhap;
                existing.DonGia = ticket.DonGia;
                unitOfWork.ImportTickets.Update(existing);
            });
        }

        public Task DeleteImportAsync(string maPhieuNhap)
        {
            var id = EntityValidator.RequireNonEmpty(maPhieuNhap, "Mã phiếu nhập");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.ImportTickets.GetByIdAsync(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy phiếu nhập '{id}'.");

                var boardGame = await unitOfWork.BoardGames.GetByIdAsync(existing.MaTuaGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{existing.MaTuaGame}'.");

                await RemoveUnusedBoxesAsync(boardGame, existing.SoLuongNhap);
                unitOfWork.ImportTickets.Remove(existing);
            });
        }

        private async Task<List<GameBox>> BuildNewBoxesAsync(string maTuaGame, int count)
        {
            var existingBoxes = await unitOfWork.GameBoxes.GetByBoardGameAsync(maTuaGame);
            int nextIndex = GetNextBoxIndex(maTuaGame, existingBoxes);

            var newBoxes = new List<GameBox>(count);
            for (int i = 0; i < count; i++)
            {
                string boxId;
                do
                {
                    boxId = $"{maTuaGame}-{nextIndex:D2}";
                    nextIndex++;
                }
                while (await unitOfWork.GameBoxes.GetByIdAsync(boxId) is not null);

                newBoxes.Add(new GameBox
                {
                    MaHopGame = boxId,
                    MaTuaGame = maTuaGame,
                    TinhTrang = BusinessConstants.GameBoxStatus.NguyenVen
                });
            }

            return newBoxes;
        }

        private async Task RemoveUnusedBoxesAsync(BoardGame boardGame, int count)
        {
            var allBoxes = await unitOfWork.GameBoxes.GetByBoardGameAsync(boardGame.MaTuaGame);
            var removable = new List<GameBox>();

            foreach (var box in allBoxes.OrderByDescending(b => b.MaHopGame))
            {
                if (box.TinhTrang == BusinessConstants.GameBoxStatus.DangChoThue)
                    continue;

                bool hasHistory = await unitOfWork.RentalTickets.AnyAsync(rt => rt.MaHopGame == box.MaHopGame);
                if (!hasHistory)
                {
                    var tracked = await unitOfWork.GameBoxes.GetByIdAsync(box.MaHopGame);
                    if (tracked != null)
                    {
                        removable.Add(tracked);
                        if (removable.Count == count) break;
                    }
                }
            }

            if (removable.Count < count)
            {
                throw new InvalidOperationException(
                    $"Không thể giảm/xóa {count} hộp của '{boardGame.TenTuaGame}' vì có hộp đã phát sinh giao dịch thuê.");
            }

            unitOfWork.GameBoxes.RemoveRange(removable);
            boardGame.SoLuong = Math.Max(0, boardGame.SoLuong - count);
            unitOfWork.BoardGames.Update(boardGame);
        }

        private static int GetNextBoxIndex(string maTuaGame, List<GameBox> existingBoxes)
        {
            int max = 0;
            foreach (var box in existingBoxes)
            {
                if (!box.MaHopGame.StartsWith(maTuaGame, StringComparison.OrdinalIgnoreCase))
                    continue;

                var suffix = box.MaHopGame.AsSpan(maTuaGame.Length);
                if (suffix.Length > 1 && (suffix[0] == '-' || suffix[0] == '.') &&
                    int.TryParse(suffix[1..], out int parsed))
                {
                    max = Math.Max(max, parsed);
                }
            }
            return max + 1;
        }
    }
}
