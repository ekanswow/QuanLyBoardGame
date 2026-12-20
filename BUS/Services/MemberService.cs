using BUS.Constants;
using BUS.Helpers;
using BUS.Interfaces;
using BUS.Validation;
using DAL.Entities;
using DAL.Repositories.Interfaces;

namespace BUS.Services
{
    public class MemberService(IUnitOfWork unitOfWork) : IMemberService
    {
        public Task<List<Member>> GetAllAsync() => unitOfWork.Members.GetAllAsync();

        public Task<Member?> GetByIdAsync(string maTheThanhVien)
        {
            if (string.IsNullOrWhiteSpace(maTheThanhVien))
                return Task.FromResult<Member?>(null);

            return unitOfWork.Members.GetByIdAsync(maTheThanhVien.Trim());
        }

        public Task<List<Member>> SearchAsync(string? keyword, string? hangThe = null) =>
            unitOfWork.Members.SearchAsync(keyword, hangThe);

        public Task AddAsync(Member member)
        {
            ValidateMember(member);

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                if (await unitOfWork.Members.GetByIdAsync(member.MaTheThanhVien) is not null)
                    throw new InvalidOperationException($"Mã thẻ thành viên '{member.MaTheThanhVien}' đã tồn tại.");

                unitOfWork.Members.Add(member);
            });
        }

        public Task UpdateAsync(Member member)
        {
            ValidateMember(member);

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.Members.GetByIdAsync(member.MaTheThanhVien)
                    ?? throw new InvalidOperationException($"Không tìm thấy hội viên '{member.MaTheThanhVien}'.");

                existing.HoTen = member.HoTen;
                existing.HangThe = member.HangThe;
                existing.SoDienThoai = member.SoDienThoai;

                unitOfWork.Members.Update(existing);
            });
        }

        public Task DeleteAsync(string maTheThanhVien)
        {
            var id = EntityValidator.RequireNonEmpty(maTheThanhVien, "Mã thẻ thành viên");

            return TransactionHelper.ExecuteAsync(unitOfWork, async () =>
            {
                var existing = await unitOfWork.Members.GetByIdAsync(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy hội viên '{id}'.");

                if (await unitOfWork.Members.HasRentalTicketsAsync(id))
                    throw new InvalidOperationException("Không thể xóa hội viên đã phát sinh lịch sử thuê game.");

                unitOfWork.Members.Remove(existing);
            });
        }

        private static void ValidateMember(Member member)
        {
            EntityValidator.Validate(member);
            member.MaTheThanhVien = member.MaTheThanhVien.Trim();
            member.HoTen = member.HoTen.Trim();
            member.HangThe = member.HangThe.Trim();

            if (!BusinessConstants.MemberTier.All.Contains(member.HangThe))
                throw new InvalidOperationException(
                    $"Hạng thẻ không hợp lệ. Chỉ chấp nhận: {string.Join(", ", BusinessConstants.MemberTier.All)}.");

            if (!string.IsNullOrWhiteSpace(member.SoDienThoai))
            {
                var phone = member.SoDienThoai.Trim();
                if (phone.Length is < 9 or > 15 || !phone.All(char.IsDigit))
                    throw new InvalidOperationException("Số điện thoại phải gồm 9–15 chữ số.");
                member.SoDienThoai = phone;
            }
        }
    }
}
