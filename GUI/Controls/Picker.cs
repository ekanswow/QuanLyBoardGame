namespace GUI;

internal record Choice(string Key, string Label)
{
    public override string ToString() => Label;
    internal static Choice Of(string text) => new(text,text);
}

internal static class Picker
{
    internal static string Key(this ComboBox combo) => (combo.SelectedItem as Choice)?.Key ?? "";

    internal static void Populate(this ComboBox combo, IEnumerable<Choice> options, string? selected = null)
    {
        var choices = options.ToArray();
        combo.Items.Clear();
        combo.Items.AddRange(choices);
        if (choices.Length > 0)
            combo.SelectedIndex = Math.Max(0, Array.FindIndex(choices, x => x.Key == selected));
        int max = choices.Select(x => TextRenderer.MeasureText(x.Label,combo.Font).Width).DefaultIfEmpty().Max();
        combo.DropDownWidth = Math.Max(combo.Width, Math.Min(P(590),max+P(32)));
    }
}
