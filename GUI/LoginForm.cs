namespace GUI;

public partial class LoginForm : Form
{
    private readonly IStaffService? auth;
    internal event Action<Staff>? SignedIn;

    public LoginForm()
    {
        InitializeComponent();
    }

    internal LoginForm(IStaffService service) : this()
    {
        auth = service;
        var area = Screen.PrimaryScreen!.WorkingArea;
        int before = ClientSize.Height;
        ClientSize = new Size(Math.Min(ClientSize.Width, area.Width - P(24)), Math.Min(before, area.Height - P(48)));
        loginPanel.Top += (ClientSize.Height - before) / 2;
        Shown += (_, _) => employeeId.Focus();
    }

    private async void Login_Click(object? sender, EventArgs e)
    {
        if (auth == null) return;
        if (string.IsNullOrWhiteSpace(employeeId.Text) || string.IsNullOrWhiteSpace(password.Text))
        {
            lblError.Text = "Vui lòng nhập mã nhân viên và mật khẩu.";
            (string.IsNullOrWhiteSpace(employeeId.Text) ? employeeId : password).Focus();
            return;
        }

        try
        {
            btnLogin.Enabled = false;
            var staff = await auth.AuthenticateAsync(employeeId.Text, password.Text);
            if (staff == null)
            {
                lblError.Text = "Mã nhân viên hoặc mật khẩu chưa đúng.";
                password.SelectAll();
                password.Focus();
                return;
            }
            SignedIn?.Invoke(staff);
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }

    private void ClearError(object? sender, EventArgs e) => lblError.Text = "";

    private void TogglePassword_Click(object? sender, EventArgs e)
    {
        SetPasswordMask(!password.UseSystemPasswordChar);
        password.Focus();
    }

    private void SetPasswordMask(bool masked)
    {
        password.UseSystemPasswordChar = masked;
        btnEye.Glyph = masked ? "\uE7B3" : "\uED1A";
        btnEye.AccessibleName = masked ? "Hiện mật khẩu" : "Ẩn mật khẩu";
        btnEye.Invalidate();
    }

    internal void ResetLogin()
    {
        password.Clear();
        employeeId.Clear();
        SetPasswordMask(true);
        Show();
        employeeId.Focus();
    }
}
