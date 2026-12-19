using System.ComponentModel.DataAnnotations;

namespace GUI;

internal static class DialogActions
{
    internal static Choice[] Conditions() =>
        [Choice.Of(GameBoxStatus.NguyenVen), new(GameBoxStatus.Hong,"Thiếu quân bài / Hỏng")];

    internal static void SetCode(TextBox code, string? saved, string proposed)
    {
        code.Text = saved ?? proposed;
        if (saved == null) return;
        code.ReadOnly = true;
        code.TabStop = false;
        code.ForeColor = Muted;
        code.BackColor = Paper;
        if (code.Parent is Surface panel) panel.Fill = Paper;
    }

    internal static bool Show(Form form, Form owner, Label error, Action action, params TextBox[] required)
    {
        ((Button)form.AcceptButton!).Click += (_,_) =>
        {
            foreach (var box in required)
            {
                if (!string.IsNullOrWhiteSpace(box.Text)) continue;
                error.Text = $"Vui lòng nhập {box.AccessibleName?.ToLower()}.";
                box.Focus();
                return;
            }
            try
            {
                action();
                form.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or ValidationException)
            {
                error.Text = ex.Message.Split(Environment.NewLine)[0];
            }
        };
        form.Height = Math.Min(form.Height, Screen.FromControl(owner).WorkingArea.Height-P(8));
        return form.ShowDialog(owner) == DialogResult.OK;
    }
}
