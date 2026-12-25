namespace GUI
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null!;

        // Header & Left Sidebar
        private Panel pnlTop = null!;
        private Panel pnlSidebar = null!;
        private Button[] menuButtons = null!;
        private Label lblHeader = null!;
        private Label lblStaffInfo = null!;
        private Button btnDangXuat = null!;
        private TabControl tabMain = null!;

        // Tab 1: Thể loại
        private TabPage tabTheLoai = null!;
        private TextBox txtMaTL = null!, txtTenTL = null!, txtMoTaTL = null!;
        private Button btnThemTL = null!, btnSuaTL = null!, btnXoaTL = null!, btnMoiTL = null!;
        private DataGridView dgvTheLoai = null!;

        // Tab 2: Tựa Game
        private TabPage tabGame = null!;
        private TextBox txtMaGame = null!, txtTenGame = null!, txtNXB = null!, txtTacGia = null!, txtTimGame = null!;
        private ComboBox cboTheLoai = null!;
        private Button btnThemGame = null!, btnSuaGame = null!, btnXoaGame = null!, btnMoiGame = null!, btnTimGame = null!;
        private DataGridView dgvGame = null!;

        // Tab 3: Hộp Game
        private TabPage tabHopGame = null!;
        private ComboBox cboLocGameHop = null!, cboTinhTrangHop = null!;
        private TextBox txtMaHop = null!;
        private Button btnCapNhatHop = null!;
        private DataGridView dgvHopGame = null!;

        // Tab 4: Phiếu Nhập
        private TabPage tabNhapKho = null!;
        private TextBox txtMaPN = null!;
        private ComboBox cboGameNhap = null!;
        private DateTimePicker dtpNgayNhap = null!;
        private NumericUpDown numSoLuongNhap = null!, numDonGia = null!;
        private Label lblThanhTien = null!;
        private Button btnThemPN = null!, btnSuaPN = null!, btnXoaPN = null!, btnMoiPN = null!;
        private DataGridView dgvPhieuNhap = null!;

        // Tab 5: Hội Viên
        private TabPage tabHoiVien = null!;
        private TextBox txtMaHV = null!, txtHoTenHV = null!, txtSDTHV = null!, txtTimHV = null!;
        private ComboBox cboHangThe = null!, cboLocHangThe = null!;
        private Button btnThemHV = null!, btnSuaHV = null!, btnXoaHV = null!, btnMoiHV = null!, btnTimHV = null!;
        private DataGridView dgvHoiVien = null!;

        // Tab 6: Cho Thuê & Trả
        private TabPage tabThueTra = null!;
        private TextBox txtMaPT = null!;
        private ComboBox cboHoiVienThue = null!, cboHopThue = null!;
        private NumericUpDown numSoNgayThue = null!;
        private Label lblHanTraDuKien = null!;
        private Button btnLapPhieuThue = null!;
        private RadioButton radTatCaPT = null!, radDangThue = null!, radDaTra = null!;
        private CheckBox chkHongKhiTra = null!;
        private Button btnTraGame = null!;
        private DataGridView dgvPhieuThue = null!;

        // Tab 7: Thống Kê & Quá Hạn
        private TabPage tabThongKe = null!;
        private NumericUpDown numTopN = null!, numThang = null!, numNam = null!;
        private Button btnThongKeTop = null!;
        private DataGridView dgvTopGame = null!;
        private TextBox txtLocMaHVQH = null!;
        private ComboBox cboLocHangQH = null!;
        private Button btnLocQuaHan = null!, btnXuatCsv = null!;
        private DataGridView dgvQuaHan = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        // Các hàm tạo Control dùng chung với AutoSize + Margin hợp lý để không bao giờ bị đè chữ ở mọi DPI
        private static Label MakeLabel(string text) => new()
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(6, 8, 10, 8),
            Text = text
        };

        private static TextBox MakeText(int minWidth = 180, bool readOnly = false, string placeholder = "") => new()
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(minWidth, 28),
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 5, 16, 5),
            ReadOnly = readOnly,
            PlaceholderText = placeholder
        };

        private static ComboBox MakeCombo(int minWidth = 180) => new()
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(minWidth, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 5, 16, 5)
        };

        private static Button MakeButton(string text, Color bg, Color? fg = null, int minWidth = 96) => new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(minWidth, 34),
            Padding = new Padding(10, 0, 10, 0),
            Margin = new Padding(0, 4, 8, 4),
            BackColor = bg,
            ForeColor = fg ?? Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = text,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };

        private static FlowLayoutPanel MakeFlow(int topPad = 4) => new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            WrapContents = true,
            Margin = new Padding(0, topPad, 0, 2)
        };

        private static TableLayoutPanel MakeFormTable(int colPairs)
        {
            var t = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Top,
                ColumnCount = colPairs * 2,
                Padding = new Padding(8, 6, 8, 6)
            };
            for (int i = 0; i < colPairs; i++)
            {
                t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));                // Cột Nhãn: tự đo độ rộng theo chữ + DPI
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / colPairs)); // Cột Ô nhập: tự co giãn đều
            }
            return t;
        }

        private static GroupBox MakeGroup(string title, Control inner)
        {
            var g = new GroupBox
            {
                Text = title,
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(8, 6, 8, 8),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White
            };
            g.Controls.Add(inner);
            return g;
        }

        private static DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                Dock = DockStyle.Fill,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.5F),
                GridColor = Color.FromArgb(226, 232, 240),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 67, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 248, 246);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 83, 45);
            return dgv;
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            // Header Top
            pnlTop = new Panel { BackColor = Color.FromArgb(27, 67, 50), Dock = DockStyle.Top, Height = 56, Padding = new Padding(16, 0, 14, 0) };
            lblHeader = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Left,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = "QUẢN LÝ CHO THUÊ BOARD GAME – DICEHUB",
                TextAlign = ContentAlignment.MiddleLeft
            };
            var pnlTopRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0)
            };
            lblStaffInfo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(220, 252, 231),
                Margin = new Padding(0, 8, 14, 0)
            };
            btnDangXuat = MakeButton("Đăng xuất", Color.FromArgb(185, 28, 28), minWidth: 95);
            btnDangXuat.Margin = new Padding(0);
            btnDangXuat.Click += btnDangXuat_Click;
            pnlTopRight.Controls.AddRange([lblStaffInfo, btnDangXuat]);
            pnlTop.Controls.AddRange([pnlTopRight, lblHeader]);

            // TabControl (ẩn thanh tab ngang, điều khiển bằng menu dọc bên trái)
            tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(0, 1),
                SizeMode = TabSizeMode.Fixed
            };

            BuildTabTheLoai();
            BuildTabGame();
            BuildTabHopGame();
            BuildTabNhapKho();
            BuildTabHoiVien();
            BuildTabThueTra();
            BuildTabThongKe();

            tabMain.Controls.AddRange([tabTheLoai, tabGame, tabHopGame, tabNhapKho, tabHoiVien, tabThueTra, tabThongKe]);

            // Menu dọc bên trái (FlowLayoutPanel để nút không bao giờ bị cắt chữ ở mọi DPI)
            pnlSidebar = new Panel
            {
                BackColor = Color.FromArgb(20, 52, 39),
                Dock = DockStyle.Left,
                Width = 250,
                Padding = new Padding(8, 12, 8, 12)
            };
            var flowMenu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            string[] menuTitles =
            [
                "  1. Thể loại",
                "  2. Tựa Game",
                "  3. Hộp Game",
                "  4. Phiếu Nhập",
                "  5. Hội Viên",
                "  6. Cho Thuê & Trả",
                "  7. Thống Kê & Quá Hạn"
            ];
            menuButtons = new Button[menuTitles.Length];
            for (int i = 0; i < menuTitles.Length; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = menuTitles[i],
                    UseMnemonic = false,
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(220, 252, 231),
                    BackColor = Color.Transparent,
                    Size = new Size(232, 44),
                    Margin = new Padding(0, 0, 0, 6),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 106, 79);
                btn.Click += (_, _) => SelectTab(idx);
                menuButtons[i] = btn;
                flowMenu.Controls.Add(btn);
            }
            pnlSidebar.Controls.Add(flowMenu);
            SelectTab(0);

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1300, 720);
            MinimumSize = new Size(1120, 640);
            Controls.Add(tabMain);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTop);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Cho thuê Board Game – Nhóm 19";
            Load += FormMain_Load;
            FormClosing += FormMain_FormClosing;
            ResumeLayout(false);
        }

        private void SelectTab(int index)
        {
            tabMain.SelectedIndex = index;
            for (int i = 0; i < menuButtons.Length; i++)
            {
                bool active = i == index;
                menuButtons[i].BackColor = active ? Color.FromArgb(64, 145, 108) : Color.Transparent;
                menuButtons[i].ForeColor = active ? Color.White : Color.FromArgb(220, 252, 231);
            }
        }

        // TAB 1: THỂ LOẠI GAME
        private void BuildTabTheLoai()
        {
            tabTheLoai = new TabPage("1. Thể loại") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var t = MakeFormTable(2);

            txtMaTL = MakeText();
            txtTenTL = MakeText();
            txtMoTaTL = MakeText();

            var flowBtns = MakeFlow();
            btnThemTL = MakeButton("Thêm", Color.FromArgb(22, 163, 74));
            btnSuaTL = MakeButton("Sửa", Color.FromArgb(234, 179, 8), Color.Black);
            btnXoaTL = MakeButton("Xóa", Color.FromArgb(220, 38, 38));
            btnMoiTL = MakeButton("Làm mới", Color.FromArgb(100, 116, 139));
            btnThemTL.Click += btnThemTL_Click;
            btnSuaTL.Click += btnSuaTL_Click;
            btnXoaTL.Click += btnXoaTL_Click;
            btnMoiTL.Click += (_, _) => ResetCategoryForm();
            flowBtns.Controls.AddRange([btnThemTL, btnSuaTL, btnXoaTL, btnMoiTL]);

            t.Controls.Add(MakeLabel("Mã thể loại:"), 0, 0); t.Controls.Add(txtMaTL, 1, 0);
            t.Controls.Add(MakeLabel("Tên thể loại:"), 2, 0); t.Controls.Add(txtTenTL, 3, 0);
            t.Controls.Add(MakeLabel("Mô tả:"), 0, 1); t.Controls.Add(txtMoTaTL, 1, 1); t.SetColumnSpan(txtMoTaTL, 3);
            t.Controls.Add(flowBtns, 1, 2); t.SetColumnSpan(flowBtns, 3);

            var grp = MakeGroup("Thông tin Thể loại Game", t);
            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgvTheLoai = MakeGrid();
            dgvTheLoai.CellClick += dgvTheLoai_CellClick;
            pnlGrid.Controls.Add(dgvTheLoai);
            tabTheLoai.Controls.AddRange([pnlGrid, grp]);
        }

        // TAB 2: TỰA GAME
        private void BuildTabGame()
        {
            tabGame = new TabPage("2. Tựa Game") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var t = MakeFormTable(3);

            txtMaGame = MakeText(140);
            txtTenGame = MakeText(200);
            cboTheLoai = MakeCombo(180);
            txtNXB = MakeText(160);
            txtTacGia = MakeText(180);

            var flowBtns = MakeFlow();
            btnThemGame = MakeButton("Thêm", Color.FromArgb(22, 163, 74));
            btnSuaGame = MakeButton("Sửa", Color.FromArgb(234, 179, 8), Color.Black);
            btnXoaGame = MakeButton("Xóa", Color.FromArgb(220, 38, 38));
            btnMoiGame = MakeButton("Làm mới", Color.FromArgb(100, 116, 139));
            btnThemGame.Click += btnThemGame_Click;
            btnSuaGame.Click += btnSuaGame_Click;
            btnXoaGame.Click += btnXoaGame_Click;
            btnMoiGame.Click += (_, _) => ResetGameForm();
            flowBtns.Controls.AddRange([btnThemGame, btnSuaGame, btnXoaGame, btnMoiGame]);

            txtTimGame = MakeText(260, false, "Nhập mã, tên game, nhà phát hành hoặc tác giả...");
            btnTimGame = MakeButton("Tìm kiếm", Color.FromArgb(2, 132, 199));
            btnTimGame.Click += async (_, _) => await LoadGamesAsync(txtTimGame.Text.Trim());

            t.Controls.Add(MakeLabel("Mã tựa game:"), 0, 0); t.Controls.Add(txtMaGame, 1, 0);
            t.Controls.Add(MakeLabel("Tên tựa game:"), 2, 0); t.Controls.Add(txtTenGame, 3, 0);
            t.Controls.Add(MakeLabel("Thể loại:"), 4, 0); t.Controls.Add(cboTheLoai, 5, 0);

            t.Controls.Add(MakeLabel("Nhà phát hành:"), 0, 1); t.Controls.Add(txtNXB, 1, 1);
            t.Controls.Add(MakeLabel("Tác giả thiết kế:"), 2, 1); t.Controls.Add(txtTacGia, 3, 1); t.SetColumnSpan(txtTacGia, 3);

            t.Controls.Add(flowBtns, 1, 2); t.SetColumnSpan(flowBtns, 5);

            t.Controls.Add(MakeLabel("Tìm kiếm:"), 0, 3); t.Controls.Add(txtTimGame, 1, 3); t.SetColumnSpan(txtTimGame, 3);
            t.Controls.Add(btnTimGame, 4, 3);

            var grp = MakeGroup("Thông tin Tựa Game (Số lượng tự tăng khi lập Phiếu Nhập)", t);
            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgvGame = MakeGrid();
            dgvGame.CellClick += dgvGame_CellClick;
            pnlGrid.Controls.Add(dgvGame);
            tabGame.Controls.AddRange([pnlGrid, grp]);
        }

        // TAB 3: HỘP GAME VẬT LÝ
        private void BuildTabHopGame()
        {
            tabHopGame = new TabPage("3. Hộp Game") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var t = MakeFormTable(2);

            cboLocGameHop = MakeCombo(240);
            cboLocGameHop.SelectedIndexChanged += async (_, _) => await LoadBoxesAsync();
            txtMaHop = MakeText(160, readOnly: true);
            cboTinhTrangHop = MakeCombo(220);
            cboTinhTrangHop.Items.AddRange(["Nguyên vẹn tại quán", "Thiếu quân bài/Hỏng"]);
            btnCapNhatHop = MakeButton("Cập nhật tình trạng", Color.FromArgb(2, 132, 199), minWidth: 165);
            btnCapNhatHop.Click += btnCapNhatHop_Click;

            t.Controls.Add(MakeLabel("Lọc theo tựa game:"), 0, 0); t.Controls.Add(cboLocGameHop, 1, 0);
            t.Controls.Add(MakeLabel("Mã hộp đang chọn:"), 0, 1); t.Controls.Add(txtMaHop, 1, 1);
            t.Controls.Add(MakeLabel("Tình trạng mới:"), 2, 1); t.Controls.Add(cboTinhTrangHop, 3, 1);
            t.Controls.Add(btnCapNhatHop, 1, 2);

            var grp = MakeGroup("Theo dõi & Cập nhật tình trạng Hộp Game vật lý (GameBox)", t);
            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgvHopGame = MakeGrid();
            dgvHopGame.CellClick += dgvHopGame_CellClick;
            pnlGrid.Controls.Add(dgvHopGame);
            tabHopGame.Controls.AddRange([pnlGrid, grp]);
        }

        // TAB 4: PHIẾU NHẬP KHO (3 BẢNG + TRANSACTION)
        private void BuildTabNhapKho()
        {
            tabNhapKho = new TabPage("4. Phiếu Nhập") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var t = MakeFormTable(3);

            txtMaPN = MakeText(140);
            cboGameNhap = MakeCombo(220);
            dtpNgayNhap = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 5, 16, 5) };
            numSoLuongNhap = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 500, Value = 1, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 5, 16, 5) };
            numDonGia = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 50000000, Increment = 50000, ThousandsSeparator = true, Value = 500000, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 5, 16, 5) };
            lblThanhTien = MakeLabel("Thành tiền: 500.000 đ");
            lblThanhTien.ForeColor = Color.FromArgb(185, 28, 28);
            numSoLuongNhap.ValueChanged += (_, _) => UpdateThanhTien();
            numDonGia.ValueChanged += (_, _) => UpdateThanhTien();

            var flowBtns = MakeFlow();
            btnThemPN = MakeButton("Tạo phiếu nhập", Color.FromArgb(22, 163, 74), minWidth: 135);
            btnSuaPN = MakeButton("Sửa phiếu", Color.FromArgb(234, 179, 8), Color.Black);
            btnXoaPN = MakeButton("Xóa phiếu", Color.FromArgb(220, 38, 38));
            btnMoiPN = MakeButton("Làm mới", Color.FromArgb(100, 116, 139));
            btnThemPN.Click += btnThemPN_Click;
            btnSuaPN.Click += btnSuaPN_Click;
            btnXoaPN.Click += btnXoaPN_Click;
            btnMoiPN.Click += (_, _) => ResetImportForm();
            flowBtns.Controls.AddRange([btnThemPN, btnSuaPN, btnXoaPN, btnMoiPN]);

            t.Controls.Add(MakeLabel("Mã phiếu nhập:"), 0, 0); t.Controls.Add(txtMaPN, 1, 0);
            t.Controls.Add(MakeLabel("Tựa game:"), 2, 0); t.Controls.Add(cboGameNhap, 3, 0);
            t.Controls.Add(MakeLabel("Ngày nhập:"), 4, 0); t.Controls.Add(dtpNgayNhap, 5, 0);

            t.Controls.Add(MakeLabel("Số lượng nhập:"), 0, 1); t.Controls.Add(numSoLuongNhap, 1, 1);
            t.Controls.Add(MakeLabel("Đơn giá (đ):"), 2, 1); t.Controls.Add(numDonGia, 3, 1);
            t.Controls.Add(lblThanhTien, 4, 1); t.SetColumnSpan(lblThanhTien, 2);

            t.Controls.Add(flowBtns, 1, 2); t.SetColumnSpan(flowBtns, 5);

            var grp = MakeGroup("Nhập kho Board Game (Tự sinh hộp vật lý & cộng tồn kho – Transaction 3 bảng)", t);
            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgvPhieuNhap = MakeGrid();
            dgvPhieuNhap.CellClick += dgvPhieuNhap_CellClick;
            pnlGrid.Controls.Add(dgvPhieuNhap);
            tabNhapKho.Controls.AddRange([pnlGrid, grp]);
        }

        // TAB 5: HỘI VIÊN
        private void BuildTabHoiVien()
        {
            tabHoiVien = new TabPage("5. Hội Viên") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var t = MakeFormTable(3);

            txtMaHV = MakeText(140);
            txtHoTenHV = MakeText(200);
            cboHangThe = MakeCombo(150);
            cboHangThe.Items.AddRange(["Sinh viên", "Thường"]);
            txtSDTHV = MakeText(180);

            var flowBtns = MakeFlow();
            btnThemHV = MakeButton("Thêm", Color.FromArgb(22, 163, 74));
            btnSuaHV = MakeButton("Sửa", Color.FromArgb(234, 179, 8), Color.Black);
            btnXoaHV = MakeButton("Xóa", Color.FromArgb(220, 38, 38));
            btnMoiHV = MakeButton("Làm mới", Color.FromArgb(100, 116, 139));
            btnThemHV.Click += btnThemHV_Click;
            btnSuaHV.Click += btnSuaHV_Click;
            btnXoaHV.Click += btnXoaHV_Click;
            btnMoiHV.Click += (_, _) => ResetMemberForm();
            flowBtns.Controls.AddRange([btnThemHV, btnSuaHV, btnXoaHV, btnMoiHV]);

            txtTimHV = MakeText(220, false, "Tìm theo mã thẻ, họ tên hoặc SĐT...");
            cboLocHangThe = MakeCombo(140);
            cboLocHangThe.Items.AddRange(["Tất cả", "Sinh viên", "Thường"]);
            cboLocHangThe.SelectedIndex = 0;
            btnTimHV = MakeButton("Tìm / Lọc", Color.FromArgb(2, 132, 199));
            btnTimHV.Click += async (_, _) => await LoadMembersAsync(txtTimHV.Text.Trim(), cboLocHangThe.Text);

            t.Controls.Add(MakeLabel("Mã thẻ HV:"), 0, 0); t.Controls.Add(txtMaHV, 1, 0);
            t.Controls.Add(MakeLabel("Họ và tên:"), 2, 0); t.Controls.Add(txtHoTenHV, 3, 0);
            t.Controls.Add(MakeLabel("Hạng thẻ:"), 4, 0); t.Controls.Add(cboHangThe, 5, 0);

            t.Controls.Add(MakeLabel("Số điện thoại:"), 0, 1); t.Controls.Add(txtSDTHV, 1, 1);
            t.Controls.Add(flowBtns, 2, 1); t.SetColumnSpan(flowBtns, 4);

            t.Controls.Add(MakeLabel("Tìm kiếm:"), 0, 2); t.Controls.Add(txtTimHV, 1, 2); t.SetColumnSpan(txtTimHV, 2);
            t.Controls.Add(cboLocHangThe, 3, 2);
            t.Controls.Add(btnTimHV, 4, 2);

            var grp = MakeGroup("Thông tin Hội Viên (Chỉ xóa được hội viên chưa từng phát sinh phiếu thuê)", t);
            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            dgvHoiVien = MakeGrid();
            dgvHoiVien.CellClick += dgvHoiVien_CellClick;
            pnlGrid.Controls.Add(dgvHoiVien);
            tabHoiVien.Controls.AddRange([pnlGrid, grp]);
        }

        // TAB 6: CHO THUÊ & TRẢ GAME (2 BẢNG + TRANSACTION)
        private void BuildTabThueTra()
        {
            tabThueTra = new TabPage("6. Cho Thuê & Trả") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var t = MakeFormTable(3);

            txtMaPT = MakeText(130);
            cboHoiVienThue = MakeCombo(220);
            cboHopThue = MakeCombo(240);
            numSoNgayThue = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 7, Maximum = 14, Value = 7, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 5, 16, 5) };
            lblHanTraDuKien = MakeLabel("");
            lblHanTraDuKien.ForeColor = Color.FromArgb(2, 132, 199);
            numSoNgayThue.ValueChanged += (_, _) => UpdateHanTraLabel();

            btnLapPhieuThue = MakeButton("Ghi nhận phiếu thuê", Color.FromArgb(22, 163, 74), minWidth: 185);
            btnLapPhieuThue.Click += btnLapPhieuThue_Click;

            t.Controls.Add(MakeLabel("Mã phiếu thuê:"), 0, 0); t.Controls.Add(txtMaPT, 1, 0);
            t.Controls.Add(MakeLabel("Hội viên:"), 2, 0); t.Controls.Add(cboHoiVienThue, 3, 0);
            t.Controls.Add(MakeLabel("Hộp sẵn sàng:"), 4, 0); t.Controls.Add(cboHopThue, 5, 0);

            t.Controls.Add(MakeLabel("Số ngày (7–14):"), 0, 1); t.Controls.Add(numSoNgayThue, 1, 1);
            t.Controls.Add(lblHanTraDuKien, 2, 1); t.SetColumnSpan(lblHanTraDuKien, 2);
            t.Controls.Add(btnLapPhieuThue, 4, 1); t.SetColumnSpan(btnLapPhieuThue, 2);

            var grpThue = MakeGroup("Lập phiếu thuê mới (Tối đa 3 hộp/hội viên, thời hạn 7–14 ngày – Transaction 2 bảng)", t);

            var flowAction = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(4, 10, 4, 6),
                WrapContents = true
            };
            radTatCaPT = new RadioButton { Text = "Tất cả phiếu", AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(4, 8, 14, 4) };
            radDangThue = new RadioButton { Text = "Đang thuê", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 8, 14, 4) };
            radDaTra = new RadioButton { Text = "Đã trả", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 8, 24, 4) };
            radTatCaPT.CheckedChanged += async (_, _) => await LoadRentalsAsync();
            radDangThue.CheckedChanged += async (_, _) => await LoadRentalsAsync();
            radDaTra.CheckedChanged += async (_, _) => await LoadRentalsAsync();

            chkHongKhiTra = new CheckBox { Text = "Hộp bị thiếu quân bài / Hỏng khi trả", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(185, 28, 28), Margin = new Padding(0, 8, 16, 4) };
            btnTraGame = MakeButton("Xác nhận Trả Game", Color.FromArgb(2, 132, 199), minWidth: 170);
            btnTraGame.Click += btnTraGame_Click;
            flowAction.Controls.AddRange([radTatCaPT, radDangThue, radDaTra, chkHongKhiTra, btnTraGame]);

            dgvPhieuThue = MakeGrid();
            tabThueTra.Controls.AddRange([dgvPhieuThue, flowAction, grpThue]);
        }

        // TAB 7: THỐNG KÊ TOP GAME & BÁO CÁO QUÁ HẠN
        private void BuildTabThongKe()
        {
            tabThongKe = new TabPage("7. Thống Kê & Quá Hạn") { Padding = new Padding(10), BackColor = Color.FromArgb(248, 250, 252) };
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 285 };

            // Trên: Top Game Hot
            var flowTop = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, BackColor = Color.White, Padding = new Padding(8, 6, 8, 6), WrapContents = true };
            numTopN = new NumericUpDown { Width = 65, Minimum = 1, Maximum = 50, Value = 5, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 16, 4) };
            numThang = new NumericUpDown { Width = 60, Minimum = 0, Maximum = 12, Value = 0, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 16, 4) };
            numNam = new NumericUpDown { Width = 80, Minimum = 2020, Maximum = 2035, Value = DateTime.Today.Year, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 16, 4) };
            btnThongKeTop = MakeButton("Thống kê Top Game", Color.FromArgb(2, 132, 199), minWidth: 165);
            btnThongKeTop.Click += async (_, _) => await LoadTopGamesAsync();
            flowTop.Controls.AddRange([
                MakeLabel("Top game thuê nhiều:"), numTopN,
                MakeLabel("Tháng (0 = cả năm):"), numThang,
                MakeLabel("Năm:"), numNam, btnThongKeTop
            ]);
            dgvTopGame = MakeGrid();
            split.Panel1.Controls.AddRange([dgvTopGame, flowTop]);

            // Dưới: Báo cáo Quá Hạn
            var flowQH = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, BackColor = Color.White, Padding = new Padding(8, 6, 8, 6), WrapContents = true };
            txtLocMaHVQH = new TextBox { Width = 150, Font = new Font("Segoe UI", 9.5F), PlaceholderText = "Nhập mã thẻ HV...", Margin = new Padding(0, 5, 16, 4) };
            cboLocHangQH = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 5, 16, 4) };
            cboLocHangQH.Items.AddRange(["Tất cả", "Sinh viên", "Thường"]);
            cboLocHangQH.SelectedIndex = 0;
            btnLocQuaHan = MakeButton("Lọc quá hạn", Color.FromArgb(2, 132, 199), minWidth: 115);
            btnXuatCsv = MakeButton("Xuất báo cáo CSV", Color.FromArgb(22, 163, 74), minWidth: 150);
            btnLocQuaHan.Click += async (_, _) => await LoadOverdueAsync();
            btnXuatCsv.Click += btnXuatCsv_Click;
            flowQH.Controls.AddRange([
                MakeLabel("Quá hạn – Mã HV:"), txtLocMaHVQH,
                MakeLabel("Hạng thẻ:"), cboLocHangQH, btnLocQuaHan, btnXuatCsv
            ]);
            dgvQuaHan = MakeGrid();
            split.Panel2.Controls.AddRange([dgvQuaHan, flowQH]);

            tabThongKe.Controls.Add(split);
        }
    }
}
