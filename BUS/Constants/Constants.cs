namespace BUS.Constants
{
    /// <summary>
    /// Các hằng số chuẩn hóa trạng thái và quy tắc nghiệp vụ của hệ thống Board Game Cafe
    /// </summary>
    public static class BusinessConstants
    {
        public static class GameBoxStatus
        {
            public const string NguyenVen = "Nguyên vẹn tại quán";
            public const string DangChoThue = "Đang cho thuê về nhà";
            public const string Hong = "Thiếu quân bài/Hỏng";

            public static readonly IReadOnlyList<string> All =
            [
                NguyenVen,
                DangChoThue,
                Hong
            ];
        }

        public static class RentalStatus
        {
            public const string DangThue = "Đang thuê";
            public const string DaTra = "Đã trả";
        }

        public static class MemberTier
        {
            public const string SinhVien = "Sinh viên";
            public const string Thuong = "Thường";

            public static readonly IReadOnlyList<string> All =
            [
                SinhVien,
                Thuong
            ];
        }

        public static class RentalRules
        {
            public const int MaxActiveBoxesPerMember = 3;
            public const int MinRentalDays = 7;
            public const int MaxRentalDays = 14;
            public const int DefaultRentalDays = 7;
        }
    }
}
