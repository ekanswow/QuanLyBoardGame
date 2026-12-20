using BUS.Constants;
using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class RentalService(IUnitOfWork unitOfWork) : IRentalService
    {
        public Task<List<RentalTicket>> GetAllAsync() => unitOfWork.RentalTickets.GetAllWithDetailsAsync();

        public Task<List<RentalTicket>> GetActiveRentalsAsync() =>
            unitOfWork.RentalTickets.GetByStatusAsync(BusinessConstants.RentalStatus.DangThue);

        public Task<RentalTicket?> GetByIdAsync(string maPhieuThue)
        {
            if (string.IsNullOrWhiteSpace(maPhieuThue))
                return Task.FromResult<RentalTicket?>(null);

            return unitOfWork.RentalTickets.GetByIdWithDetailsAsync(maPhieuThue.Trim());
        }

        public Task<RentalTicket> CreateRentalAsync(
            string maPhieuThue,
            string maHopGame,
            string maTheThanhVien,
            string maNhanVienChoThue,
            int rentalDays = BusinessConstants.RentalRules.DefaultRentalDays)
        {
            if (rentalDays < BusinessConstants.RentalRules.MinRentalDays ||
                rentalDays > BusinessConstants.RentalRules.MaxRentalDays)
            {
                throw new InvalidOperationException(
                    $"Thời hạn thuê phải từ {BusinessConstants.RentalRules.MinRentalDays} đến {BusinessConstants.RentalRules.MaxRentalDays} ngày.");
            }

            var now = DateTime.Now;
            return CreateRentalInternalAsync(maPhieuThue, maHopGame, maTheThanhVien, maNhanVienChoThue, now, now.Date.AddDays(rentalDays));
        }

        public Task<RentalTicket> CreateRentalAsync(
            string maPhieuThue,
            string maHopGame,
            string maTheThanhVien,
            string maNhanVienChoThue,
            DateTime hanTra)
        {
            var now = DateTime.Now;
            int totalDays = (hanTra.Date - now.Date).Days;

            if (totalDays < BusinessConstants.RentalRules.MinRentalDays ||
                totalDays > BusinessConstants.RentalRules.MaxRentalDays)
            {
                throw new InvalidOperationException(
                    $"Hạn trả phải nằm trong khoảng {BusinessConstants.RentalRules.MinRentalDays} đến {BusinessConstants.RentalRules.MaxRentalDays} ngày kể từ ngày thuê.");
            }

            return CreateRentalInternalAsync(maPhieuThue, maHopGame, maTheThanhVien, maNhanVienChoThue, now, hanTra.Date);
        }

        public Task<RentalTicket> ReturnGameBoxAsync(string maPhieuThue, bool isDamaged = false, DateTime? returnDate = null)
        {
            var ticketId = EntityValidator.RequireNonEmpty(maPhieuThue, "Mã phiếu thuê");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var ticket = await unitOfWork.RentalTickets.GetByIdAsync(ticketId)
                    ?? throw new InvalidOperationException($"Không tìm thấy phiếu thuê '{ticketId}'.");

                if (ticket.TinhTrang != BusinessConstants.RentalStatus.DangThue)
                    throw new InvalidOperationException($"Phiếu thuê '{ticketId}' đã được trả trước đó.");

                var box = await unitOfWork.GameBoxes.GetByIdAsync(ticket.MaHopGame)
                    ?? throw new InvalidOperationException($"Không tìm thấy hộp game '{ticket.MaHopGame}'.");

                ticket.TinhTrang = BusinessConstants.RentalStatus.DaTra;
                ticket.NgayTraThucTe = returnDate ?? DateTime.Now;
                EntityValidator.Validate(ticket);
                unitOfWork.RentalTickets.Update(ticket);

                box.TinhTrang = isDamaged
                    ? BusinessConstants.GameBoxStatus.Hong
                    : BusinessConstants.GameBoxStatus.NguyenVen;
                unitOfWork.GameBoxes.Update(box);

                return ticket;
            });
        }

        private Task<RentalTicket> CreateRentalInternalAsync(
            string maPhieuThue,
            string maHopGame,
            string maTheThanhVien,
            string maNhanVienChoThue,
            DateTime ngayThue,
            DateTime hanTra)
        {
            var ticketId = EntityValidator.RequireNonEmpty(maPhieuThue, "Mã phiếu thuê");
            var boxId = EntityValidator.RequireNonEmpty(maHopGame, "Mã hộp game");
            var memberId = EntityValidator.RequireNonEmpty(maTheThanhVien, "Mã thẻ thành viên");
            var staffId = EntityValidator.RequireNonEmpty(maNhanVienChoThue, "Mã nhân viên cho thuê");

            var ticket = new RentalTicket
            {
                MaPhieuThue = ticketId,
                MaHopGame = boxId,
                MaTheThanhVien = memberId,
                MaNhanVienChoThue = staffId,
                NgayThue = ngayThue,
                HanTra = hanTra,
                TinhTrang = BusinessConstants.RentalStatus.DangThue
            };
            EntityValidator.Validate(ticket);

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                if (await unitOfWork.RentalTickets.GetByIdAsync(ticketId) is not null)
                    throw new InvalidOperationException($"Mã phiếu thuê '{ticketId}' đã tồn tại.");

                if (await unitOfWork.Members.GetByIdAsync(memberId) is null)
                    throw new InvalidOperationException($"Không tìm thấy hội viên '{memberId}'.");

                if (await unitOfWork.Staffs.GetByIdAsync(staffId) is null)
                    throw new InvalidOperationException($"Không tìm thấy nhân viên '{staffId}'.");

                var box = await unitOfWork.GameBoxes.GetByIdAsync(boxId)
                    ?? throw new InvalidOperationException($"Không tìm thấy hộp game '{boxId}'.");

                if (box.TinhTrang != BusinessConstants.GameBoxStatus.NguyenVen ||
                    await unitOfWork.GameBoxes.IsBeingRentedAsync(boxId))
                {
                    throw new InvalidOperationException(
                        $"Hộp game '{boxId}' hiện không sẵn sàng để cho thuê (tình trạng: {box.TinhTrang}).");
                }

                int activeCount = await unitOfWork.RentalTickets.CountActiveRentalsAsync(memberId);
                if (activeCount >= BusinessConstants.RentalRules.MaxActiveBoxesPerMember)
                {
                    throw new InvalidOperationException(
                        $"Hội viên '{memberId}' đã đạt giới hạn tối đa {BusinessConstants.RentalRules.MaxActiveBoxesPerMember} hộp game đang thuê.");
                }

                unitOfWork.RentalTickets.Add(ticket);

                box.TinhTrang = BusinessConstants.GameBoxStatus.DangChoThue;
                unitOfWork.GameBoxes.Update(box);

                return ticket;
            });
        }
    }
}
