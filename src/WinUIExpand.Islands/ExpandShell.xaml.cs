using Microsoft.UI.Xaml.Controls;

namespace WinUIExpand.Islands;

/// <summary>A minimal WinUI page shell for island-hosted surfaces.</summary>
public sealed partial class ExpandShell : UserControl
{
    public ExpandShell() => InitializeComponent();

    public string Title
    {
        get => TitleElement.Text;
        set => TitleElement.Text = value;
    }

    public string Subtitle
    {
        get => SubtitleElement.Text;
        set => SubtitleElement.Text = value;
    }

    public object? ShellContent
    {
        get => ShellContentPresenter.Content;
        set => ShellContentPresenter.Content = value;
    }
}
