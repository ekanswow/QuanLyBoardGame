namespace GUI;

public partial class DeleteForm : Form
{
    public DeleteForm()
    {
        InitializeComponent();
    }

    internal bool Confirm(Form owner, string title, Func<Task> remove)
    {
        lblQuestion.Text = $"Bạn muốn xóa {title}?";
        return DialogActions.Show(this, owner, lblError, remove);
    }
}
