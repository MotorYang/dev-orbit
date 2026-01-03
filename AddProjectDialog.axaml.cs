using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using dev_orbit.Models;
using dev_orbit.ViewModels;

namespace dev_orbit;

public partial class AddProjectDialog : Window
{
    private AddProjectDialogViewModel? ViewModel => DataContext as AddProjectDialogViewModel;
    public Project? Result { get; private set; }

    public AddProjectDialog()
    {
        InitializeComponent();
        DataContext = new AddProjectDialogViewModel();
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close();
    }

    private void OnCreateProjectClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel == null)
        {
            Close();
            return;
        }

        // Validate inputs
        if (string.IsNullOrWhiteSpace(ViewModel.ProjectName))
        {
            // TODO: Show validation error
            return;
        }

        if (string.IsNullOrWhiteSpace(ViewModel.LocalPath))
        {
            // TODO: Show validation error
            return;
        }

        Result = ViewModel.CreateProject();
        Close();
    }

    private async void OnBrowseFolderClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Project Folder",
            AllowMultiple = false
        });

        if (folders.Count > 0 && ViewModel != null)
        {
            var folder = folders[0];
            ViewModel.LocalPath = folder.Path.LocalPath;

            // If project name is empty, use folder name
            if (string.IsNullOrWhiteSpace(ViewModel.ProjectName))
            {
                ViewModel.ProjectName = folder.Name;
            }
        }
    }

    private void OnAddVariableClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.AddEnvironmentVariable();
    }

    private void OnRemoveVariableClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.CommandParameter is EnvironmentVariable variable)
        {
            ViewModel?.RemoveEnvironmentVariable(variable);
        }
    }
}
