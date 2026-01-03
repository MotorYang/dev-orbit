using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using dev_orbit.Models;

namespace dev_orbit;

public partial class AddDocumentDialog : Window
{
    public DocumentInfo? Result { get; private set; }

    public AddDocumentDialog()
    {
        InitializeComponent();
    }

    private void OnCreateClick(object? sender, RoutedEventArgs e)
    {
        var title = this.FindControl<TextBox>("TitleTextBox")?.Text?.Trim();
        var icon = this.FindControl<TextBox>("IconTextBox")?.Text?.Trim();
        var content = this.FindControl<TextBox>("ContentTextBox")?.Text?.Trim();

        if (string.IsNullOrEmpty(title))
        {
            // Could show validation error
            return;
        }

        Result = new DocumentInfo
        {
            Title = title,
            Icon = string.IsNullOrEmpty(icon) ? "📘" : icon,
            Content = string.IsNullOrEmpty(content) ? $"# {title}\n\n在这里开始编写文档内容..." : content,
            CreatedDate = DateTime.Now
        };

        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close();
    }
}