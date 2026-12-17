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
        public List<ImportTicket> GetAll() => unitOfWork.ImportTickets.GetAllWithDetails();

        public ImportTicket? GetById(string maPhieuNhap)
        {
            if (string.IsNullOrWhiteSpace(maPhieuNhap))
                return null;

            return unitOfWork.ImportTickets.GetByIdWithDetails(maPhieuNhap.Trim());
        }

        public List<ImportTicket> GetByBoardGame(string maTuaGame)
        {
            if (string.IsNullOrWhiteSpace(maTuaGame))
                return [];

            return unitOfWork.ImportTickets.GetByBoardGame(maTuaGame.Trim());
        }

        public void CreateImport(ImportTicket ticket)
        {
            EntityValidator.Validate(ticket);
            ticket.MaPhieuNhap = ticket.MaPhieuNhap.Trim();
            ticket.MaTuaGame = ticket.MaTuaGame.Trim();
            ticket.MaNhanVienNhap = ticket.MaNhanVienNhap.Trim();

            if (ticket.SoLuongNhap <= 0)
                throw new InvalidOperationException("Số lượng nhập phải lớn hơn 0.");

            if (ticket.DonGia < 0)
                throw new InvalidOperationException("Đơn giá nhập không được âm.");

            TransactionHelper.Execute(unitOfWork, () =>
            {
                if (unitOfWork.ImportTickets.GetById(ticket.MaPhieuNhap) is not null)
                    throw new InvalidOperationException($"Mã phiếu nhập '{ticket.MaPhieuNhap}' đã tồn tại.");

                var boardGame = unitOfWork.BoardGames.GetById(ticket.MaTuaGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy tựa game '{ticket.MaTuaGame}'.");

                if (unitOfWork.Staffs.GetById(ticket.MaNhanVienNhap) is null)
                    throw new InvalidOperationException($"Không tìm thấy nhân viên '{ticket.MaNhanVienNhap}'.");

                var existingBoxes = unitOfWork.GameBoxes.GetByBoardGame(boardGame.MaTuaGame);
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
                    while (unitOfWork.GameBoxes.GetById(boxId) is not null);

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
