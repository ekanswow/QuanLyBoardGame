using DAL.Data;
using DAL.DTOs;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class RentalTicketRepository : Repository<RentalTicket>, IRentalTicketRepository
    {
        public RentalTicketRepository(BoardGameContext context) : base(context)
        {
        }

        public async Task<List<RentalTicket>> GetAllWithDetailsAsync()
        {
            return await _context.RentalTickets
                                 .AsNoTracking()
                                 .Include(rt => rt.GameBox)
                                 .ThenInclude(gb => gb!.BoardGame)
                                 .Include(rt => rt.Member)
                                 .Include(rt => rt.Staff)
                                 .OrderByDescending(rt => rt.NgayThue)
                                 .ToListAsync();
        }

        public async Task<RentalTicket?> GetByIdWithDetailsAsync(string maPhieuThue)
        {
            return await _context.RentalTickets
                                 .Include(rt => rt.GameBox)
                                 .ThenInclude(gb => gb!.BoardGame)
                                 .Include(rt => rt.Member)
                                 .Include(rt => rt.Staff)
                                 .FirstOrDefaultAsync(rt => rt.MaPhieuThue == maPhieuThue);
        }

        public async Task<List<RentalTicket>> GetByStatusAsync(string tinhTrang)
        {
            return await _context.RentalTickets
                                 .AsNoTracking()
                                 .Include(rt => rt.GameBox)
                                 .ThenInclude(gb => gb!.BoardGame)
                                 .Include(rt => rt.Member)
                                 .Include(rt => rt.Staff)
                                 .Where(rt => rt.TinhTrang == tinhTrang)
                                 .OrderByDescending(rt => rt.NgayThue)
                                 .ToListAsync();
        }

        public async Task<int> CountActiveRentalsAsync(string maTheThanhVien)
        {
            return await _context.RentalTickets
                                 .CountAsync(rt => rt.MaTheThanhVien == maTheThanhVien && rt.TinhTrang == "Đang thuê");
        }

        public async Task<List<TopBoardGameDTO>> GetTopRentedBoardGamesAsync(int topCount, int? month = null, int? year = null)
        {
            var query = _context.RentalTickets
                                .AsNoTracking()
                                .Include(rt => rt.GameBox)
                                .ThenInclude(gb => gb!.BoardGame)
                                .ThenInclude(bg => bg!.GameCategory)
                                .Where(rt => rt.GameBox != null && rt.GameBox.BoardGame != null);

            if (month.HasValue)
            {
                query = query.Where(rt => rt.NgayThue.Month == month.Value);
            }

            if (year.HasValue)
            {
                query = query.Where(rt => rt.NgayThue.Year == year.Value);
            }

            return await query.GroupBy(rt => new
                        {
                            rt.GameBox!.BoardGame!.MaTuaGame,
                            rt.GameBox.BoardGame.TenTuaGame,
                            TenTheLoai = rt.GameBox.BoardGame.GameCategory != null
                                ? rt.GameBox.BoardGame.GameCategory.TenTheLoai
                                : rt.GameBox.BoardGame.MaTheLoai,
                            rt.GameBox.BoardGame.NhaPhatHanh
                        })
                        .Select(g => new TopBoardGameDTO
                        {
                            MaTuaGame = g.Key.MaTuaGame,
                            TenTuaGame = g.Key.TenTuaGame,
                            TenTheLoai = g.Key.TenTheLoai,
                            NhaPhatHanh = g.Key.NhaPhatHanh,
                            SoLuotThue = g.Count()
                        })
                        .OrderByDescending(x => x.SoLuotThue)
                        .Take(topCount > 0 ? topCount : 5)
                        .ToListAsync();
        }

        public async Task<List<OverdueMemberDTO>> GetOverdueRentalsAsync(string? maTheThanhVien = null, string? hangThe = null)
        {
            DateTime now = DateTime.Now;

            var query = _context.RentalTickets
                                .AsNoTracking()
                                .Include(rt => rt.Member)
                                .Include(rt => rt.GameBox)
                                .ThenInclude(gb => gb!.BoardGame)
                                .Where(rt => rt.TinhTrang == "Đang thuê" && rt.HanTra < now);

            if (!string.IsNullOrWhiteSpace(maTheThanhVien))
            {
                string ma = maTheThanhVien.Trim();
                query = query.Where(rt => rt.MaTheThanhVien.Contains(ma));
            }

            if (!string.IsNullOrWhiteSpace(hangThe) && hangThe != "Tất cả")
            {
                query = query.Where(rt => rt.Member != null && rt.Member.HangThe == hangThe);
            }

            var list = await query.ToListAsync();

            return list.Select(rt => new OverdueMemberDTO
                        {
                            MaPhieuThue = rt.MaPhieuThue,
                            MaTheThanhVien = rt.MaTheThanhVien,
                            HoTenHoiVien = rt.Member?.HoTen ?? string.Empty,
                            HangThe = rt.Member?.HangThe ?? string.Empty,
                            SoDienThoai = rt.Member?.SoDienThoai,
                            MaHopGame = rt.MaHopGame,
                            TenTuaGame = rt.GameBox?.BoardGame?.TenTuaGame ?? string.Empty,
                            NgayThue = rt.NgayThue,
                            HanTra = rt.HanTra,
                            SoNgayQuaHan = Math.Max(1, (int)(now.Date - rt.HanTra.Date).TotalDays)
                        })
                        .OrderByDescending(x => x.SoNgayQuaHan)
                        .ToList();
        }
    }
}
