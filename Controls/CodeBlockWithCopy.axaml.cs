using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace dev_orbit.Controls;

public partial class CodeBlockWithCopy : UserControl
{
    public static readonly StyledProperty<string> CodeProperty =
        AvaloniaProperty.Register<CodeBlockWithCopy, string>(nameof(Code), string.Empty);

    public static readonly StyledProperty<string> LanguageProperty =
        AvaloniaProperty.Register<CodeBlockWithCopy, string>(nameof(Language), "code");

    public string Code
    {
        get => GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }

    public string Language
    {
        get => GetValue(LanguageProperty);
        set => SetValue(LanguageProperty, value);
    }

    public CodeBlockWithCopy()
    {
        InitializeComponent();
    }

    private async void OnCopyClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard != null && !string.IsNullOrEmpty(Code))
            {
                await clipboard.SetTextAsync(Code);

                // Show feedback
                if (this.FindControl<TextBlock>("CopyButtonText") is TextBlock textBlock)
                {
                    var originalText = textBlock.Text;
                    textBlock.Text = "已复制!";

                    // Reset after 2 seconds
                    await Task.Delay(2000);
                    textBlock.Text = originalText;
                }
            }
        }
        catch (Exception ex)
        {
            // Handle error silently or log it
            Console.WriteLine($"Copy failed: {ex.Message}");
        }
    }
}
