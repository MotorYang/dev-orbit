using Avalonia.Controls;
using Avalonia.Interactivity;
using dev_orbit.Models;

namespace dev_orbit;

public partial class AddResourceDialog : Window
{
    public Resource? Result { get; private set; }

    public AddResourceDialog()
    {
        InitializeComponent();
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            // Could show error message
            return;
        }

        // Get selected type
        var selectedType = TypeComboBox.SelectedItem as ComboBoxItem;
        var type = selectedType?.Content?.ToString() ?? "OTHER";

        // Create new resource
        Result = new Resource
        {
            Type = type,
            Name = NameTextBox.Text?.Trim() ?? string.Empty,
            Host = HostTextBox.Text?.Trim() ?? string.Empty,
            Port = PortTextBox.Text?.Trim() ?? string.Empty,
            Username = UsernameTextBox.Text?.Trim() ?? string.Empty,
            Password = PasswordTextBox.Text?.Trim() ?? string.Empty,
            Remarks = RemarksTextBox.Text?.Trim() ?? string.Empty
        };

        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close();
    }
}
