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

                var existingBoxes = await unitOfWork.GameBoxes.GetByBoardGameAsync(boardGame.MaTuaGame);
                int nextIndex = GetNextBoxIndex(boardGame.MaTuaGame, existingBoxes);

                var newBoxes = new List<GameBox>(ticket.SoLuongNhap);
                for (int i = 0; i < ticket.SoLuongNhap; i++)
                {
                    string boxId;
                    do
                    {
                        boxId = $"{boardGame.MaTuaGame}-{nextIndex:D2}";
                        nextIndex++;
                    }
                    while (await unitOfWork.GameBoxes.GetByIdAsync(boxId) is not null);

                    newBoxes.Add(new GameBox
                    {
                        MaHopGame = boxId,
                        MaTuaGame = boardGame.MaTuaGame,
                        TinhTrang = BusinessConstants.GameBoxStatus.NguyenVen
                    });
                }

                unitOfWork.ImportTickets.Add(ticket);
                unitOfWork.GameBoxes.AddRange(newBoxes);

                boardGame.SoLuong += ticket.SoLuongNhap;
                unitOfWork.BoardGames.Update(boardGame);
            });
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
