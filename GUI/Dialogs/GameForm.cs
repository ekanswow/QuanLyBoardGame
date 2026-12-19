namespace GUI;

public partial class GameForm : Form
{
    public GameForm()
    {
        InitializeComponent();
    }

    internal bool Edit(Form owner, IBoardGameService games, IEnumerable<Choice> categories, BoardGame? game)
    {
        if (game != null) Text = lblTitle.Text = "Sửa tựa game";
        DialogActions.SetCode(code, game?.MaTuaGame, NextId("BG", games.GetAll().Select(g => g.MaTuaGame), 2));
        category.Populate(categories, game?.MaTheLoai);
        gameName.Text = game?.TenTuaGame ?? "";
        publisher.Text = game?.NhaPhatHanh ?? "";
        author.Text = game?.TacGiaThietKe ?? "";
        return DialogActions.Show(this, owner, lblError, () =>
        {
            var item = new BoardGame
            {
                MaTuaGame = code.Text.Trim(), TenTuaGame = gameName.Text.Trim(), MaTheLoai = category.Key(),
                NhaPhatHanh = publisher.Text.Trim(), TacGiaThietKe = author.Text.Trim()
            };
            if (game == null) games.Add(item); else games.Update(item);
        }, code, gameName);
    }
}
