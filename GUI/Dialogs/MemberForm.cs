namespace GUI;

public partial class MemberForm : Form
{
    public MemberForm()
    {
        InitializeComponent();
    }

    internal bool Edit(Form owner, IMemberService members, Member? member)
    {
        if (member != null) Text = lblTitle.Text = "Sửa hội viên";
        DialogActions.SetCode(memberId, member?.MaTheThanhVien, NextId("HV", members.GetAll().Select(m => m.MaTheThanhVien)));
        tier.Populate(MemberTier.All.Select(Choice.Of), member?.HangThe ?? MemberTier.Thuong);
        fullName.Text = member?.HoTen ?? "";
        phone.Text = member?.SoDienThoai ?? "";
        return DialogActions.Show(this, owner, lblError, () =>
        {
            var item = new Member
            {
                MaTheThanhVien = memberId.Text.Trim(), HoTen = fullName.Text.Trim(),
                HangThe = tier.Key(), SoDienThoai = phone.Text.Trim()
            };
            if (member == null) members.Add(item); else members.Update(item);
        }, memberId, fullName, phone);
    }
}
