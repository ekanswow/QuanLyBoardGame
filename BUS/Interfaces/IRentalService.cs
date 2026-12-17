using DAL.Entities;

namespace BUS.Interfaces
{
    public interface IRentalService
    {
        List<RentalTicket> GetAll();
        List<RentalTicket> GetActiveRentals();
        RentalTicket? GetById(string maPhieuThue);
        RentalTicket CreateRental(string maPhieuThue, string maHopGame, string maTheThanhVien, string maNhanVienChoThue, int rentalDays = 7);
        RentalTicket CreateRental(string maPhieuThue, string maHopGame, string maTheThanhVien, string maNhanVienChoThue, DateTime hanTra);
        RentalTicket ReturnGameBox(string maPhieuThue, bool isDamaged = false, DateTime? returnDate = null);
    }
}
