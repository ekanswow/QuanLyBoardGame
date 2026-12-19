using System.Linq.Expressions;
using DAL.DTOs;
using DAL.Repositories.Interfaces;
using BUS.Validation;

namespace GUI;

// Kho mẫu chỉ sống cùng phiên giao diện. Các service BUS dùng lại hợp đồng DAL hiện có.
internal sealed partial class DemoStore : IUnitOfWork
{
    public IGameCategoryRepository GameCategories { get; }
    public IBoardGameRepository BoardGames { get; }
    public IGameBoxRepository GameBoxes { get; }
    public IMemberRepository Members { get; }
    public IStaffRepository Staffs { get; }
    public IImportTicketRepository ImportTickets { get; }
    public IRentalTicketRepository RentalTickets { get; }

    private readonly Dictionary<GameBox, string> lots = [];
    private readonly List<Action> undo = [];
    private bool editing;

    public DemoStore()
    {
        GameCategories = new Categories(this);
        BoardGames = new Games(this);
        GameBoxes = new Boxes(this);
        Members = new People(this);
        Staffs = new Team(this);
        ImportTickets = new Imports(this);
        RentalTickets = new Rentals(this);
        Seed();
        Link();
    }

    private void Link()
    {
        foreach (var game in BoardGames.GetAll())
        {
            game.GameCategory = GameCategories.GetById(game.MaTheLoai);
            game.GameBoxes = GameBoxes.GetByBoardGame(game.MaTuaGame);
        }
        foreach (var box in GameBoxes.GetAll()) box.BoardGame = BoardGames.GetById(box.MaTuaGame);
        foreach (var t in ImportTickets.GetAll())
        {
            t.BoardGame = BoardGames.GetById(t.MaTuaGame);
            t.Staff = Staffs.GetById(t.MaNhanVienNhap);
        }
        foreach (var t in RentalTickets.GetAll())
        {
            t.Member = Members.GetById(t.MaTheThanhVien);
            t.GameBox = GameBoxes.GetById(t.MaHopGame);
            t.Staff = Staffs.GetById(t.MaNhanVienChoThue);
        }
    }

    public void BeginTransaction() => editing = true;
    public int SaveChanges() { Link(); return undo.Count; }
    public void CommitTransaction()
    {
        SaveChanges();
        editing = false;
        undo.Clear();
    }
    public void RollbackTransaction()
    {
        editing = false;
        for (int i = undo.Count - 1; i >= 0; i--) undo[i]();
        undo.Clear();
        Link();
    }
    public void Dispose() => undo.Clear();

    private class Items<T>(DemoStore store, Func<T, string> key) : IRepository<T> where T : class
    {
        protected readonly List<T> Rows = [];
        protected DemoStore Store => store;
        private static readonly System.Reflection.PropertyInfo[] fields = typeof(T).GetProperties()
            .Where(p => p.CanWrite && (p.PropertyType.IsValueType || p.PropertyType == typeof(string))).ToArray();

        public List<T> GetAll() => [..Rows];
        public T? GetById(object id)
        {
            var row = Rows.FirstOrDefault(x => key(x).Equals(id.ToString(), StringComparison.OrdinalIgnoreCase));
            // BUS sửa trực tiếp đối tượng lấy từ GetById, giữ giá trị cũ để hoàn tác.
            if (row != null && store.editing)
            {
                var values = fields.Select(p => p.GetValue(row)).ToArray();
                store.undo.Add(() =>
                {
                    for (int i = 0; i < fields.Length; i++) fields[i].SetValue(row, values[i]);
                });
            }
            return row;
        }
        public List<T> Find(Expression<Func<T, bool>> predicate) => Rows.Where(predicate.Compile()).ToList();
        public bool Any(Expression<Func<T, bool>> predicate) => Rows.Any(predicate.Compile());
        public int Count(Expression<Func<T, bool>> predicate) => Rows.Count(predicate.Compile());
        public void Add(T entity)
        {
            Rows.Add(entity);
            if (store.editing) store.undo.Add(() => Rows.Remove(entity));
        }
        public void AddRange(IEnumerable<T> entities) { foreach (var x in entities) Add(x); }
        public void Update(T entity)
        {
            if (!Rows.Contains(entity)) throw new InvalidOperationException("Dữ liệu đã thay đổi.");
        }
        public void Remove(T entity)
        {
            int index = Rows.IndexOf(entity);
            if (index < 0) return;
            Rows.RemoveAt(index);
            if (store.editing) store.undo.Add(() => Rows.Insert(index, entity));
        }
        public void RemoveRange(IEnumerable<T> entities) { foreach (var x in entities.ToArray()) Remove(x); }
    }

    private sealed class Categories(DemoStore s) : Items<GameCategory>(s, x => x.MaTheLoai), IGameCategoryRepository
    {
        public bool HasBoardGames(string id) => Store.BoardGames.GetAll().Any(g => g.MaTheLoai == id);
    }
    private sealed class Games(DemoStore s) : Items<BoardGame>(s, x => x.MaTuaGame), IBoardGameRepository
    {
        public List<BoardGame> GetAllWithDetails() => GetAll();
        public List<BoardGame> GetByCategory(string id) => Rows.Where(g => g.MaTheLoai == id).ToList();
        public BoardGame? GetByIdWithDetails(string id) => GetById(id);
        public bool HasGameBoxes(string id) => Store.GameBoxes.GetByBoardGame(id).Count > 0;
    }
    private sealed class Boxes(DemoStore s) : Items<GameBox>(s, x => x.MaHopGame), IGameBoxRepository
    {
        public List<GameBox> GetAllWithBoardGame() => GetAll();
        public List<GameBox> GetByBoardGame(string id) => Rows.Where(b => b.MaTuaGame == id).ToList();
        public GameBox? GetByIdWithBoardGame(string id) => GetById(id);
        public List<GameBox> GetAvailableBoxes() => Rows.Where(b => b.TinhTrang == GameBoxStatus.NguyenVen).ToList();
        public bool IsBeingRented(string id) => Store.RentalTickets.GetByStatus(RentalStatus.DangThue).Any(t => t.MaHopGame == id);
    }
    private sealed class Team(DemoStore s) : Items<Staff>(s, x => x.MaNhanVien), IStaffRepository
    {
        public Staff? GetByCredentials(string id, string password) => GetById(id) is { } x && x.Password == password ? x : null;
    }
    private sealed class People(DemoStore s) : Items<Member>(s, x => x.MaTheThanhVien), IMemberRepository
    {
        public bool HasRentalTickets(string id) => Store.RentalTickets.GetAll().Any(t => t.MaTheThanhVien == id);
        public List<Member> Search(string? keyword, string? hangThe) =>
            Rows.Where(m => (string.IsNullOrEmpty(hangThe) || hangThe == m.HangThe) &&
                Matches(keyword, m.HoTen, m.MaTheThanhVien, m.SoDienThoai)).ToList();
    }
    private sealed class Imports(DemoStore s) : Items<ImportTicket>(s, x => x.MaPhieuNhap), IImportTicketRepository
    {
        public List<ImportTicket> GetAllWithDetails() => Rows.OrderByDescending(t => t.NgayNhap).ToList();
        public ImportTicket? GetByIdWithDetails(string id) => GetById(id);
        public List<ImportTicket> GetByBoardGame(string id) => Rows.Where(t => t.MaTuaGame == id).ToList();
    }
    private sealed class Rentals(DemoStore s) : Items<RentalTicket>(s, x => x.MaPhieuThue), IRentalTicketRepository
    {
        public List<RentalTicket> GetAllWithDetails() => Rows.OrderByDescending(t => t.NgayThue).ToList();
        public RentalTicket? GetByIdWithDetails(string id) => GetById(id);
        public List<RentalTicket> GetByStatus(string status) => GetAllWithDetails().Where(t => t.TinhTrang == status).ToList();
        public int CountActiveRentals(string id) => GetByStatus(RentalStatus.DangThue).Count(t => t.MaTheThanhVien == id);

        public List<TopBoardGameDTO> GetTopRentedBoardGames(int topCount, int? month, int? year) =>
            Rows.Where(t => (!month.HasValue || t.NgayThue.Month == month) && (!year.HasValue || t.NgayThue.Year == year))
                .GroupBy(t => t.GameBox!.BoardGame!).OrderByDescending(g => g.Count()).ThenBy(g => g.Key.TenTuaGame)
                .Take(topCount).Select(g => new TopBoardGameDTO
                {
                    MaTuaGame = g.Key.MaTuaGame, TenTuaGame = g.Key.TenTuaGame, NhaPhatHanh = g.Key.NhaPhatHanh,
                    TenTheLoai = g.Key.GameCategory!.TenTheLoai, SoLuotThue = g.Count()
                }).ToList();

        public List<OverdueMemberDTO> GetOverdueRentals(string? maTheThanhVien, string? hangThe) =>
            GetByStatus(RentalStatus.DangThue).Where(t => t.HanTra.Date < DateTime.Today &&
                Matches(maTheThanhVien, t.MaTheThanhVien) && (hangThe == null || t.Member!.HangThe == hangThe))
                .OrderBy(t => t.HanTra).Select(t => new OverdueMemberDTO
                {
                    MaPhieuThue = t.MaPhieuThue, MaTheThanhVien = t.MaTheThanhVien, HoTenHoiVien = t.Member!.HoTen,
                    HangThe = t.Member.HangThe, SoDienThoai = t.Member.SoDienThoai, MaHopGame = t.MaHopGame,
                    TenTuaGame = t.GameBox!.BoardGame!.TenTuaGame, NgayThue = t.NgayThue, HanTra = t.HanTra,
                    SoNgayQuaHan = (DateTime.Today - t.HanTra.Date).Days
                }).ToList();
    }

    // BUS hiện chỉ có tạo phiếu. Phần chỉnh lô nhập dưới đây chỉ áp dụng cho bản dùng thử.
    public void AddLot(IImportTicketService service, ImportTicket ticket)
    {
        var before = GameBoxes.GetAll().ToHashSet();
        service.CreateImport(ticket);
        foreach (var box in GameBoxes.GetAll().Where(b => !before.Contains(b))) lots[box] = ticket.MaPhieuNhap;
    }

    public void ChangeLot(ImportTicket current, ImportTicket? replacement)
    {
        if (replacement != null) EntityValidator.Validate(replacement);
        var oldGame = current.BoardGame!;
        var target = replacement == null ? oldGame : BoardGames.GetById(replacement.MaTuaGame)!;
        var lot = lots.Where(x => x.Value == current.MaPhieuNhap).Select(x => x.Key).ToList();
        var keep = oldGame == target ? Math.Min(lot.Count, replacement?.SoLuongNhap ?? 0) : 0;
        var remove = lot.Where(b => !RentalTickets.GetAll().Any(t => t.MaHopGame == b.MaHopGame))
                        .Reverse().Take(lot.Count - keep).ToArray();
        if (remove.Length != lot.Count - keep)
            throw new InvalidOperationException("Không thể bỏ hộp đã có lịch sử thuê. Hãy giữ lại các hộp này trong lô nhập.");
        foreach (var b in remove) { GameBoxes.Remove(b); lots.Remove(b); }
        oldGame.SoLuong -= remove.Length;
        if (replacement == null) ImportTickets.Remove(current);
        else
        {
            current.MaTuaGame = replacement.MaTuaGame;
            current.NgayNhap = replacement.NgayNhap;
            current.DonGia = replacement.DonGia;
            current.SoLuongNhap = replacement.SoLuongNhap;
            int i = 0;
            for (int n = keep; n < current.SoLuongNhap; n++)
            {
                string id;
                do { id = $"{target.MaTuaGame}-{++i:D2}"; } while (GameBoxes.GetById(id) != null);
                var box = new GameBox { MaHopGame = id, MaTuaGame = target.MaTuaGame };
                GameBoxes.Add(box);
                lots.Add(box, current.MaPhieuNhap);
                target.SoLuong++;
            }
        }
        Link();
    }
}
