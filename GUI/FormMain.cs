using System.Text;
using BUS.Constants;
using BUS.Interfaces;
using DAL.DTOs;
using DAL.Entities;

namespace GUI
{
    public partial class FormMain : Form
    {
        private readonly Staff _currentStaff;
        private readonly IGameCategoryService _categoryService;
        private readonly IBoardGameService _gameService;
        private readonly IGameBoxService _boxService;
        private readonly IImportTicketService _importService;
        private readonly IMemberService _memberService;
        private readonly IRentalService _rentalService;
        private readonly IReportService _reportService;

        private List<OverdueMemberDTO> _currentOverdue = new();
        private bool _isLoadingCombo;
        public bool IsLoggedOut { get; private set; }

        public FormMain(
            Staff staff,
            IGameCategoryService categoryService,
            IBoardGameService gameService,
            IGameBoxService boxService,
            IImportTicketService importService,
            IMemberService memberService,
            IRentalService rentalService,
            IReportService reportService)
        {
            InitializeComponent();
            _currentStaff = staff;
            _categoryService = categoryService;
            _gameService = gameService;
            _boxService = boxService;
            _importService = importService;
            _memberService = memberService;
            _rentalService = rentalService;
            _reportService = reportService;
        }

        private async void FormMain_Load(object? sender, EventArgs e)
        {
            lblStaffInfo.Text = $"Nhân viên: {_currentStaff.TenNhanVien} ({_currentStaff.MaNhanVien})";
            UpdateThanhTien();
            UpdateHanTraLabel();

            await RefreshAllAsync();
            ResetCategoryForm();
            ResetGameForm();
            ResetImportForm();
            ResetMemberForm();
        }

        private async Task RefreshAllAsync()
        {
            await LoadCategoriesAsync();
            await LoadGamesAsync();
            await LoadBoxesAsync();
            await LoadImportsAsync();
            await LoadMembersAsync();
            await LoadRentalComboBoxesAsync();
            await LoadRentalsAsync();
            await LoadTopGamesAsync();
            await LoadOverdueAsync();
        }

        private static void SetHeaders(DataGridView dgv, params (string Col, string Title)[] headers)
        {
            foreach (var (col, title) in headers)
            {
                if (dgv.Columns.Contains(col))
                    dgv.Columns[col]!.HeaderText = title;
            }
        }

        // =====================================================================
        // TAB 1: THỂ LOẠI GAME
        // =====================================================================
        private async Task LoadCategoriesAsync()
        {
            var list = await _categoryService.GetAllAsync();
            cboTheLoai.DataSource = list.ToList();
            cboTheLoai.DisplayMember = "TenTheLoai";
            cboTheLoai.ValueMember = "MaTheLoai";

            dgvTheLoai.DataSource = list.Select(c => new
            {
                c.MaTheLoai,
                c.TenTheLoai,
                MoTa = c.MoTa ?? ""
            }).ToList();

            SetHeaders(dgvTheLoai,
                ("MaTheLoai", "Mã thể loại"),
                ("TenTheLoai", "Tên thể loại"),
                ("MoTa", "Mô tả chi tiết"));
        }

        private void dgvTheLoai_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvTheLoai.Rows[e.RowIndex];
            txtMaTL.Text = row.Cells["MaTheLoai"].Value?.ToString() ?? "";
            txtTenTL.Text = row.Cells["TenTheLoai"].Value?.ToString() ?? "";
            txtMoTaTL.Text = row.Cells["MoTa"].Value?.ToString() ?? "";
            txtMaTL.ReadOnly = true;
            btnThemTL.Enabled = false;
            btnSuaTL.Enabled = true;
            btnXoaTL.Enabled = true;
        }

        private async void btnThemTL_Click(object? sender, EventArgs e)
        {
            try
            {
                await _categoryService.AddAsync(new GameCategory
                {
                    MaTheLoai = txtMaTL.Text.Trim(),
                    TenTheLoai = txtTenTL.Text.Trim(),
                    MoTa = txtMoTaTL.Text.Trim()
                });
                MessageBox.Show("Thêm thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCategoriesAsync();
                ResetCategoryForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnSuaTL_Click(object? sender, EventArgs e)
        {
            try
            {
                await _categoryService.UpdateAsync(new GameCategory
                {
                    MaTheLoai = txtMaTL.Text.Trim(),
                    TenTheLoai = txtTenTL.Text.Trim(),
                    MoTa = txtMoTaTL.Text.Trim()
                });
                MessageBox.Show("Cập nhật thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCategoriesAsync();
                ResetCategoryForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnXoaTL_Click(object? sender, EventArgs e)
        {
            string ma = txtMaTL.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;
            if (MessageBox.Show($"Xác nhận xóa thể loại [{ma}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await _categoryService.DeleteAsync(ma);
                MessageBox.Show("Xóa thể loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCategoriesAsync();
                ResetCategoryForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ResetCategoryForm()
        {
            txtMaTL.Clear();
            txtTenTL.Clear();
            txtMoTaTL.Clear();
            txtMaTL.ReadOnly = false;
            btnThemTL.Enabled = true;
            btnSuaTL.Enabled = false;
            btnXoaTL.Enabled = false;
            dgvTheLoai.ClearSelection();
        }

        // =====================================================================
        // TAB 2: TỰA GAME
        // =====================================================================
        private async Task LoadGamesAsync(string keyword = "")
        {
            var list = await _gameService.SearchAsync(keyword);
            dgvGame.DataSource = list.Select(g => new
            {
                g.MaTuaGame,
                g.TenTuaGame,
                TheLoai = g.GameCategory?.TenTheLoai ?? g.MaTheLoai,
                g.NhaPhatHanh,
                g.TacGiaThietKe,
                g.SoLuong
            }).ToList();

            SetHeaders(dgvGame,
                ("MaTuaGame", "Mã tựa game"),
                ("TenTuaGame", "Tên tựa game"),
                ("TheLoai", "Thể loại"),
                ("NhaPhatHanh", "Nhà phát hành"),
                ("TacGiaThietKe", "Tác giả thiết kế"),
                ("SoLuong", "Số lượng hộp"));

            // Cập nhật ComboBox chọn game bên Tab Nhập kho & Tab Hộp Game
            _isLoadingCombo = true;
            var allGames = string.IsNullOrEmpty(keyword) ? list : await _gameService.GetAllAsync();

            cboGameNhap.DataSource = allGames.Select(g => new { g.MaTuaGame, Display = $"{g.MaTuaGame} - {g.TenTuaGame}" }).ToList();
            cboGameNhap.DisplayMember = "Display";
            cboGameNhap.ValueMember = "MaTuaGame";

            var hopFilter = new List<object> { new { MaTuaGame = "ALL", Display = "-- Tất cả tựa game --" } };
            hopFilter.AddRange(allGames.Select(g => (object)new { g.MaTuaGame, Display = $"{g.MaTuaGame} - {g.TenTuaGame}" }));
            cboLocGameHop.DataSource = hopFilter;
            cboLocGameHop.DisplayMember = "Display";
            cboLocGameHop.ValueMember = "MaTuaGame";
            _isLoadingCombo = false;
        }

        private async void dgvGame_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = dgvGame.Rows[e.RowIndex].Cells["MaTuaGame"].Value?.ToString() ?? "";
            var game = await _gameService.GetByIdAsync(ma);
            if (game == null) return;

            txtMaGame.Text = game.MaTuaGame;
            txtTenGame.Text = game.TenTuaGame;
            txtNXB.Text = game.NhaPhatHanh;
            txtTacGia.Text = game.TacGiaThietKe;
            cboTheLoai.SelectedValue = game.MaTheLoai;

            txtMaGame.ReadOnly = true;
            btnThemGame.Enabled = false;
            btnSuaGame.Enabled = true;
            btnXoaGame.Enabled = true;
        }

        private async void btnThemGame_Click(object? sender, EventArgs e)
        {
            try
            {
                await _gameService.AddAsync(new BoardGame
                {
                    MaTuaGame = txtMaGame.Text.Trim(),
                    TenTuaGame = txtTenGame.Text.Trim(),
                    NhaPhatHanh = txtNXB.Text.Trim(),
                    TacGiaThietKe = txtTacGia.Text.Trim(),
                    MaTheLoai = cboTheLoai.SelectedValue?.ToString() ?? ""
                });
                MessageBox.Show("Thêm tựa game thành công! Hãy qua Tab 4 (Phiếu Nhập) để nhập hộp vào kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadGamesAsync();
                ResetGameForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnSuaGame_Click(object? sender, EventArgs e)
        {
            try
            {
                await _gameService.UpdateAsync(new BoardGame
                {
                    MaTuaGame = txtMaGame.Text.Trim(),
                    TenTuaGame = txtTenGame.Text.Trim(),
                    NhaPhatHanh = txtNXB.Text.Trim(),
                    TacGiaThietKe = txtTacGia.Text.Trim(),
                    MaTheLoai = cboTheLoai.SelectedValue?.ToString() ?? ""
                });
                MessageBox.Show("Cập nhật tựa game thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadGamesAsync();
                ResetGameForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnXoaGame_Click(object? sender, EventArgs e)
        {
            string ma = txtMaGame.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;
            if (MessageBox.Show($"Xác nhận xóa tựa game [{ma}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await _gameService.DeleteAsync(ma);
                MessageBox.Show("Xóa tựa game thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadGamesAsync();
                ResetGameForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ResetGameForm()
        {
            txtMaGame.Clear();
            txtTenGame.Clear();
            txtNXB.Clear();
            txtTacGia.Clear();
            txtMaGame.ReadOnly = false;
            btnThemGame.Enabled = true;
            btnSuaGame.Enabled = false;
            btnXoaGame.Enabled = false;
            dgvGame.ClearSelection();
        }

        // =====================================================================
        // TAB 3: HỘP GAME VẬT LÝ
        // =====================================================================
        private async Task LoadBoxesAsync()
        {
            if (_isLoadingCombo) return;
            string maGame = cboLocGameHop.SelectedValue?.ToString() ?? "ALL";
            var boxes = maGame == "ALL"
                ? await _boxService.GetAllAsync()
                : await _boxService.GetByBoardGameAsync(maGame);

            dgvHopGame.DataSource = boxes.Select(b => new
            {
                b.MaHopGame,
                b.MaTuaGame,
                TenTuaGame = b.BoardGame?.TenTuaGame ?? "",
                b.TinhTrang
            }).ToList();

            SetHeaders(dgvHopGame,
                ("MaHopGame", "Mã hộp game"),
                ("MaTuaGame", "Mã tựa game"),
                ("TenTuaGame", "Tên tựa game"),
                ("TinhTrang", "Tình trạng hiện tại"));
        }

        private void dgvHopGame_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvHopGame.Rows[e.RowIndex];
            txtMaHop.Text = row.Cells["MaHopGame"].Value?.ToString() ?? "";
            cboTinhTrangHop.SelectedItem = row.Cells["TinhTrang"].Value?.ToString();
        }

        private async void btnCapNhatHop_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHop.Text) || cboTinhTrangHop.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn 1 hộp game và tình trạng mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await _boxService.UpdateStatusAsync(txtMaHop.Text.Trim(), cboTinhTrangHop.SelectedItem.ToString()!);
                MessageBox.Show("Cập nhật tình trạng hộp game thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadBoxesAsync();
                await LoadRentalComboBoxesAsync();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // =====================================================================
        // TAB 4: PHIẾU NHẬP KHO (3 BẢNG + TRANSACTION)
        // =====================================================================
        private void UpdateThanhTien() =>
            lblThanhTien.Text = $"Thành tiền: {(numSoLuongNhap.Value * numDonGia.Value):N0} đ";

        private async Task LoadImportsAsync()
        {
            var list = await _importService.GetAllAsync();
            dgvPhieuNhap.DataSource = list.Select(i => new
            {
                i.MaPhieuNhap,
                TenGame = i.BoardGame?.TenTuaGame ?? i.MaTuaGame,
                NhanVien = i.Staff?.TenNhanVien ?? i.MaNhanVienNhap,
                NgayNhap = i.NgayNhap.ToString("dd/MM/yyyy"),
                i.SoLuongNhap,
                DonGia = i.DonGia.ToString("N0"),
                ThanhTien = (i.DonGia * i.SoLuongNhap).ToString("N0")
            }).ToList();

            SetHeaders(dgvPhieuNhap,
                ("MaPhieuNhap", "Mã phiếu nhập"),
                ("TenGame", "Tựa game"),
                ("NhanVien", "Nhân viên nhập"),
                ("NgayNhap", "Ngày nhập"),
                ("SoLuongNhap", "Số lượng"),
                ("DonGia", "Đơn giá (đ)"),
                ("ThanhTien", "Thành tiền (đ)"));
        }

        private async void dgvPhieuNhap_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = dgvPhieuNhap.Rows[e.RowIndex].Cells["MaPhieuNhap"].Value?.ToString() ?? "";
            var ticket = await _importService.GetByIdAsync(ma);
            if (ticket == null) return;

            txtMaPN.Text = ticket.MaPhieuNhap;
            cboGameNhap.SelectedValue = ticket.MaTuaGame;
            dtpNgayNhap.Value = ticket.NgayNhap;
            numSoLuongNhap.Value = Math.Clamp(ticket.SoLuongNhap, 1, 500);
            numDonGia.Value = Math.Clamp(ticket.DonGia, 0, 50000000);
            txtMaPN.ReadOnly = true;
            btnThemPN.Enabled = false;
            btnSuaPN.Enabled = true;
            btnXoaPN.Enabled = true;
        }

        private async void btnThemPN_Click(object? sender, EventArgs e)
        {
            try
            {
                await _importService.CreateImportAsync(new ImportTicket
                {
                    MaPhieuNhap = txtMaPN.Text.Trim(),
                    MaTuaGame = cboGameNhap.SelectedValue?.ToString() ?? "",
                    MaNhanVienNhap = _currentStaff.MaNhanVien,
                    NgayNhap = dtpNgayNhap.Value.Date,
                    SoLuongNhap = (int)numSoLuongNhap.Value,
                    DonGia = numDonGia.Value
                });
                MessageBox.Show("Tạo phiếu nhập thành công! Đã tự sinh hộp game và cộng tồn kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshAllAsync();
                ResetImportForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnSuaPN_Click(object? sender, EventArgs e)
        {
            try
            {
                await _importService.UpdateImportAsync(new ImportTicket
                {
                    MaPhieuNhap = txtMaPN.Text.Trim(),
                    MaTuaGame = cboGameNhap.SelectedValue?.ToString() ?? "",
                    MaNhanVienNhap = _currentStaff.MaNhanVien,
                    NgayNhap = dtpNgayNhap.Value.Date,
                    SoLuongNhap = (int)numSoLuongNhap.Value,
                    DonGia = numDonGia.Value
                });
                MessageBox.Show("Cập nhật phiếu nhập và tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshAllAsync();
                ResetImportForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnXoaPN_Click(object? sender, EventArgs e)
        {
            string ma = txtMaPN.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;
            if (MessageBox.Show($"Xác nhận xóa phiếu nhập [{ma}] và gỡ các hộp của lô này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await _importService.DeleteImportAsync(ma);
                MessageBox.Show("Xóa phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RefreshAllAsync();
                ResetImportForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ResetImportForm()
        {
            txtMaPN.Clear();
            dtpNgayNhap.Value = DateTime.Today;
            numSoLuongNhap.Value = 1;
            numDonGia.Value = 500000;
            txtMaPN.ReadOnly = false;
            btnThemPN.Enabled = true;
            btnSuaPN.Enabled = false;
            btnXoaPN.Enabled = false;
            dgvPhieuNhap.ClearSelection();
        }

        // =====================================================================
        // TAB 5: HỘI VIÊN
        // =====================================================================
        private async Task LoadMembersAsync(string? keyword = null, string? hangThe = null)
        {
            var list = await _memberService.SearchAsync(keyword, hangThe == "Tất cả" ? null : hangThe);
            dgvHoiVien.DataSource = list.Select(m => new
            {
                m.MaTheThanhVien,
                m.HoTen,
                m.HangThe,
                SoDienThoai = m.SoDienThoai ?? ""
            }).ToList();

            SetHeaders(dgvHoiVien,
                ("MaTheThanhVien", "Mã thẻ thành viên"),
                ("HoTen", "Họ và tên"),
                ("HangThe", "Hạng thẻ"),
                ("SoDienThoai", "Số điện thoại"));
        }

        private void dgvHoiVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvHoiVien.Rows[e.RowIndex];
            txtMaHV.Text = row.Cells["MaTheThanhVien"].Value?.ToString() ?? "";
            txtHoTenHV.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            cboHangThe.SelectedItem = row.Cells["HangThe"].Value?.ToString() ?? "Thường";
            txtSDTHV.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
            txtMaHV.ReadOnly = true;
            btnThemHV.Enabled = false;
            btnSuaHV.Enabled = true;
            btnXoaHV.Enabled = true;
        }

        private async void btnThemHV_Click(object? sender, EventArgs e)
        {
            try
            {
                await _memberService.AddAsync(new Member
                {
                    MaTheThanhVien = txtMaHV.Text.Trim(),
                    HoTen = txtHoTenHV.Text.Trim(),
                    HangThe = cboHangThe.SelectedItem?.ToString() ?? "Thường",
                    SoDienThoai = txtSDTHV.Text.Trim()
                });
                MessageBox.Show("Đăng ký hội viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadMembersAsync();
                await LoadRentalComboBoxesAsync();
                ResetMemberForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnSuaHV_Click(object? sender, EventArgs e)
        {
            try
            {
                await _memberService.UpdateAsync(new Member
                {
                    MaTheThanhVien = txtMaHV.Text.Trim(),
                    HoTen = txtHoTenHV.Text.Trim(),
                    HangThe = cboHangThe.SelectedItem?.ToString() ?? "Thường",
                    SoDienThoai = txtSDTHV.Text.Trim()
                });
                MessageBox.Show("Cập nhật hội viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadMembersAsync();
                await LoadRentalComboBoxesAsync();
                ResetMemberForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnXoaHV_Click(object? sender, EventArgs e)
        {
            string ma = txtMaHV.Text.Trim();
            if (string.IsNullOrEmpty(ma)) return;
            if (MessageBox.Show($"Xác nhận xóa hội viên [{ma}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await _memberService.DeleteAsync(ma);
                MessageBox.Show("Xóa hội viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadMembersAsync();
                await LoadRentalComboBoxesAsync();
                ResetMemberForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ResetMemberForm()
        {
            txtMaHV.Clear();
            txtHoTenHV.Clear();
            txtSDTHV.Clear();
            cboHangThe.SelectedIndex = 0;
            txtMaHV.ReadOnly = false;
            btnThemHV.Enabled = true;
            btnSuaHV.Enabled = false;
            btnXoaHV.Enabled = false;
            dgvHoiVien.ClearSelection();
        }

        // =====================================================================
        // TAB 6: CHO THUÊ & TRẢ BOARD GAME (2 BẢNG + TRANSACTION)
        // =====================================================================
        private void UpdateHanTraLabel() =>
            lblHanTraDuKien.Text = $"Hạn trả dự kiến: {DateTime.Today.AddDays((int)numSoNgayThue.Value):dd/MM/yyyy}";

        private async Task LoadRentalComboBoxesAsync()
        {
            var members = await _memberService.GetAllAsync();
            cboHoiVienThue.DataSource = members.Select(m => new { m.MaTheThanhVien, Display = $"{m.MaTheThanhVien} - {m.HoTen} ({m.HangThe})" }).ToList();
            cboHoiVienThue.DisplayMember = "Display";
            cboHoiVienThue.ValueMember = "MaTheThanhVien";

            var boxes = await _boxService.GetAvailableBoxesAsync();
            cboHopThue.DataSource = boxes.Select(b => new { b.MaHopGame, Display = $"{b.MaHopGame} - {b.BoardGame?.TenTuaGame}" }).ToList();
            cboHopThue.DisplayMember = "Display";
            cboHopThue.ValueMember = "MaHopGame";
        }

        private async Task LoadRentalsAsync()
        {
            var list = await _rentalService.GetAllAsync();
            if (radDangThue.Checked) list = list.Where(r => r.TinhTrang == BusinessConstants.RentalStatus.DangThue).ToList();
            else if (radDaTra.Checked) list = list.Where(r => r.TinhTrang == BusinessConstants.RentalStatus.DaTra).ToList();

            dgvPhieuThue.DataSource = list.Select(r => new
            {
                r.MaPhieuThue,
                HoiVien = r.Member?.HoTen ?? r.MaTheThanhVien,
                r.MaHopGame,
                TenGame = r.GameBox?.BoardGame?.TenTuaGame ?? "",
                NgayThue = r.NgayThue.ToString("dd/MM/yyyy"),
                HanTra = r.HanTra.ToString("dd/MM/yyyy"),
                NgayTra = r.NgayTraThucTe.HasValue ? r.NgayTraThucTe.Value.ToString("dd/MM/yyyy") : "",
                r.TinhTrang
            }).ToList();

            SetHeaders(dgvPhieuThue,
                ("MaPhieuThue", "Mã phiếu"),
                ("HoiVien", "Hội viên"),
                ("MaHopGame", "Mã hộp"),
                ("TenGame", "Tựa game"),
                ("NgayThue", "Ngày thuê"),
                ("HanTra", "Hạn trả"),
                ("NgayTra", "Ngày trả thực tế"),
                ("TinhTrang", "Tình trạng"));
        }

        private async void btnLapPhieuThue_Click(object? sender, EventArgs e)
        {
            try
            {
                await _rentalService.CreateRentalAsync(
                    txtMaPT.Text.Trim(),
                    cboHopThue.SelectedValue?.ToString() ?? "",
                    cboHoiVienThue.SelectedValue?.ToString() ?? "",
                    _currentStaff.MaNhanVien,
                    (int)numSoNgayThue.Value);

                MessageBox.Show("Lập phiếu thuê thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaPT.Clear();
                await RefreshAllAsync();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnTraGame_Click(object? sender, EventArgs e)
        {
            if (dgvPhieuThue.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 phiếu thuê trên bảng để trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maPT = dgvPhieuThue.SelectedRows[0].Cells["MaPhieuThue"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xác nhận nhận trả game cho phiếu [{maPT}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await _rentalService.ReturnGameBoxAsync(maPT, chkHongKhiTra.Checked);
                MessageBox.Show("Trả game thành công! Trạng thái phiếu và hộp game đã được cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkHongKhiTra.Checked = false;
                await RefreshAllAsync();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // =====================================================================
        // TAB 7: THỐNG KÊ TOP GAME & BÁO CÁO QUÁ HẠN
        // =====================================================================
        private async Task LoadTopGamesAsync()
        {
            int? month = numThang.Value == 0 ? null : (int)numThang.Value;
            int? year = month.HasValue ? (int)numNam.Value : null;
            var list = await _reportService.GetTopRentedBoardGamesAsync((int)numTopN.Value, month, year);
            dgvTopGame.DataSource = list;

            SetHeaders(dgvTopGame,
                ("MaTuaGame", "Mã tựa game"),
                ("TenTuaGame", "Tên tựa game"),
                ("TenTheLoai", "Thể loại"),
                ("NhaPhatHanh", "Nhà phát hành"),
                ("SoLuotThue", "Số lượt thuê"));
        }

        private async Task LoadOverdueAsync()
        {
            string? hang = cboLocHangQH.Text == "Tất cả" ? null : cboLocHangQH.Text;
            _currentOverdue = await _reportService.GetOverdueRentalsAsync(txtLocMaHVQH.Text.Trim(), hang);
            dgvQuaHan.DataSource = _currentOverdue.Select(x => new
            {
                x.MaPhieuThue,
                x.MaTheThanhVien,
                x.HoTenHoiVien,
                x.HangThe,
                x.MaHopGame,
                x.TenTuaGame,
                HanTra = x.HanTra.ToString("dd/MM/yyyy"),
                SoNgayQuaHan = $"{x.SoNgayQuaHan} ngày"
            }).ToList();

            SetHeaders(dgvQuaHan,
                ("MaPhieuThue", "Mã phiếu"),
                ("MaTheThanhVien", "Mã thẻ HV"),
                ("HoTenHoiVien", "Họ tên hội viên"),
                ("HangThe", "Hạng thẻ"),
                ("MaHopGame", "Mã hộp"),
                ("TenTuaGame", "Tựa game"),
                ("HanTra", "Hạn trả"),
                ("SoNgayQuaHan", "Quá hạn"));
        }

        private void btnXuatCsv_Click(object? sender, EventArgs e)
        {
            if (_currentOverdue.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu quá hạn để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var sfd = new SaveFileDialog { Filter = "CSV UTF-8 (*.csv)|*.csv", FileName = $"QuaHan_{DateTime.Today:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            using var sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true));
            sw.WriteLine("MaPhieuThue,MaTheThanhVien,HoTenHoiVien,HangThe,SoDienThoai,MaHopGame,TenTuaGame,HanTra,SoNgayQuaHan");
            foreach (var x in _currentOverdue)
            {
                sw.WriteLine($"\"{x.MaPhieuThue}\",\"{x.MaTheThanhVien}\",\"{x.HoTenHoiVien}\",\"{x.HangThe}\",\"{x.SoDienThoai}\",\"{x.MaHopGame}\",\"{x.TenTuaGame}\",\"{x.HanTra:dd/MM/yyyy}\",{x.SoNgayQuaHan}");
            }
            MessageBox.Show($"Đã xuất {_currentOverdue.Count} dòng ra file CSV thành công!", "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================================
        // ĐĂNG XUẤT, ĐÓNG FORM & HIỂN THỊ LỖI
        // =====================================================================
        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                IsLoggedOut = true;
                Close();
            }
        }

        private void FormMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!IsLoggedOut)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
