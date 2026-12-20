namespace GUI;

public partial class BoxForm : Form
{
    public BoxForm()
    {
        InitializeComponent();
    }

    internal bool Edit(Form owner, IGameBoxService boxes, GameBox box)
    {
        lblDescription.Text = $"{box.MaHopGame}   ·   {box.BoardGame!.TenTuaGame}";
        status.Populate(DialogActions.Conditions(), box.TinhTrang);
        return DialogActions.Show(this, owner, lblError, () => boxes.UpdateStatusAsync(box.MaHopGame, status.Key()));
    }
}
