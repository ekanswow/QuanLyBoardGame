using BUS.Interfaces;
using DAL.Entities;

namespace GUI
{
    public partial class FormDangNhap : Form
    {
        private readonly IStaffService _staffService;
        public Staff? CurrentStaff { get; private set; }

        public FormDangNhap(IStaffService staffService)
        {
            InitializeComponent();
            _staffService = staffService;
        }

        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private async void btnDangNhap_Click(object? sender, EventArgs e)
        {
            try
            {
                btnDangNhap.Enabled = false;
                var staff = await _staffService.AuthenticateAsync(txtMaNV.Text, txtPassword.Text);
                if (staff == null)
                {
                    MessageBox.Show("Mã nhân viên hoặc mật khẩu không đúng!", "Lỗi đăng nhập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                    return;
                }

                CurrentStaff = staff;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed) btnDangNhap.Enabled = true;
            }
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
