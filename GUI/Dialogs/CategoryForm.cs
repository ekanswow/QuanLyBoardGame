namespace GUI;

public partial class CategoryForm : Form
{
    public CategoryForm()
    {
        InitializeComponent();
    }

    internal bool Edit(Form owner, IGameCategoryService categories, GameCategory? category)
    {
        if (category != null) Text = lblTitle.Text = "Sửa thể loại";
        DialogActions.SetCode(code, category?.MaTheLoai, "");
        categoryName.Text = category?.TenTheLoai ?? "";
        description.Text = category?.MoTa ?? "";
        return DialogActions.Show(this, owner, lblError, async () =>
        {
            var item = new GameCategory
            {
                MaTheLoai = code.Text.Trim(),
                TenTheLoai = categoryName.Text.Trim(),
                MoTa = description.Text.Trim()
            };
            if (category == null) await categories.AddAsync(item);
            else await categories.UpdateAsync(item);
        }, code, categoryName);
    }
}
