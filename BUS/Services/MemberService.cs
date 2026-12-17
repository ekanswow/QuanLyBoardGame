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
        public List<Member> GetAll() => unitOfWork.Members.GetAll();

        public Member? GetById(string maTheThanhVien)
        {
            if (string.IsNullOrWhiteSpace(maTheThanhVien))
                return null;

            return unitOfWork.Members.GetById(maTheThanhVien.Trim());
        }

        public List<Member> Search(string? keyword, string? hangThe = null) =>
            unitOfWork.Members.Search(keyword, hangThe);

        public void Add(Member member)
        {
            ValidateMember(member);

            TransactionHelper.Execute(unitOfWork, () =>
            {
                if (unitOfWork.Members.GetById(member.MaTheThanhVien) is not null)
                    throw new InvalidOperationException($"Mã thẻ thành viên '{member.MaTheThanhVien}' đã tồn tại.");

                unitOfWork.Members.Add(member);
            });
        }

        public void Update(Member member)
        {
            ValidateMember(member);

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var existing = unitOfWork.Members.GetById(member.MaTheThanhVien)
                    ?? throw new InvalidOperationException($"Không tìm thấy hội viên '{member.MaTheThanhVien}'.");

                existing.HoTen = member.HoTen;
                existing.HangThe = member.HangThe;
                existing.SoDienThoai = member.SoDienThoai;

                unitOfWork.Members.Update(existing);
            });
        }

        public void Delete(string maTheThanhVien)
        {
            var id = EntityValidator.RequireNonEmpty(maTheThanhVien, "Mã thẻ thành viên");

            TransactionHelper.Execute(unitOfWork, () =>
            {
                var existing = unitOfWork.Members.GetById(id)
                    ?? throw new InvalidOperationException($"Không tìm thấy hội viên '{id}'.");

                if (unitOfWork.Members.HasRentalTickets(id))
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
