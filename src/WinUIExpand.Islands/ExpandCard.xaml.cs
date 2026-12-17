using Microsoft.UI.Xaml.Controls;

namespace WinUIExpand.Islands;

/// <summary>A Fluent card that can be hosted in a WinUI app or a XAML Island.</summary>
public sealed partial class ExpandCard : UserControl
{
    public ExpandCard() => InitializeComponent();

    public string Title
    {
        get => TitleElement.Text;
        set => TitleElement.Text = value;
    }

    public string Description
    {
        get => DescriptionElement.Text;
        set => DescriptionElement.Text = value;
    }

    public string IconGlyph
    {
        get => IconElement.Glyph;
        set => IconElement.Glyph = value;
    }

    public object? CardContent
    {
        get => CardContentPresenter.Content;
        set => CardContentPresenter.Content = value;
    }
}
