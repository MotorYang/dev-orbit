using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform;
using dev_orbit.ViewModels;

namespace dev_orbit;

public partial class MainWindow : Window
{
    private MainWindowViewModel? ViewModel => DataContext as MainWindowViewModel;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private void OnEditToggleClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ToggleEditMode();
    }

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnMinimizeClick(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnMaximizeClick(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnToggleSidebarClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ToggleSidebar();
    }

    private void OnToggleFullscreenClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ToggleLibraryFullscreen();
    }

    private void OnToggleSplitViewClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ToggleSplitView();
    }

    private void OnConsoleClick(object? sender, RoutedEventArgs e)
    {
        // Get the active project path from ViewModel
        var projectPath = ViewModel?.ActiveProjectPath ?? Environment.CurrentDirectory;

        // Create and show terminal window
        var terminalWindow = new TerminalWindow(projectPath);
        terminalWindow.Show();
    }

    private async void OnAddProjectClick(object? sender, RoutedEventArgs e)
    {
        var dialog = new AddProjectDialog();
        await dialog.ShowDialog(this);

        if (dialog.Result != null && ViewModel != null)
        {
            // Add the new project to the collection
            ViewModel.Projects.Add(dialog.Result);

            // Set as active project if it's the first one or marked as active
            if (ViewModel.Projects.Count == 1 || dialog.Result.IsActive)
            {
                // Deactivate other projects
                foreach (var project in ViewModel.Projects)
                {
                    project.IsActive = false;
                }

                dialog.Result.IsActive = true;
                ViewModel.ActiveProjectName = dialog.Result.Name;
                ViewModel.ActiveProjectPath = dialog.Result.Path;
            }
        }
    }

    private void OnProjectItemClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Models.Project selectedProject && ViewModel != null)
        {
            // Deactivate all projects
            foreach (var project in ViewModel.Projects)
            {
                project.IsActive = false;
            }

            // Activate the selected project
            selectedProject.IsActive = true;
            ViewModel.ActiveProjectName = selectedProject.Name;
            ViewModel.ActiveProjectPath = selectedProject.Path;

            // Load project-specific data
            ViewModel.LoadProjectData(selectedProject);
        }
    }

    private void OnToggleGitFullscreenClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ToggleGitFullscreen();
    }

    private void OnToggleResourcesFullscreenClick(object? sender, RoutedEventArgs e)
    {
        ViewModel?.ToggleResourcesFullscreen();
    }

    private void OnCommitItemClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Border border && border.DataContext is Models.CommitInfo commit)
        {
            commit.IsExpanded = !commit.IsExpanded;
        }
    }

    private void OnUnlockResourcesClick(object? sender, RoutedEventArgs e)
    {
        // Find the password TextBox in the visual tree
        if (this.FindControl<TextBox>("ResourcePasswordBox") is TextBox passwordBox)
        {
            if (passwordBox.Text == "123456")
            {
                if (ViewModel != null)
                {
                    ViewModel.IsResourcesUnlocked = true;
                    ViewModel.IsResourcesFullscreen = true; // Directly go to fullscreen
                }
            }
            else
            {
                // Could show an error message here
                passwordBox.Clear();
            }
        }
    }

    private void OnTogglePasswordVisibility(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Models.Resource resource)
        {
            resource.IsPasswordVisible = !resource.IsPasswordVisible;
        }
    }

    private async void OnCopyToClipboard(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string text)
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(text);
            }
        }
    }

    private async void OnAddResourceClick(object? sender, RoutedEventArgs e)
    {
        var dialog = new AddResourceDialog();
        await dialog.ShowDialog(this);

        if (dialog.Result != null && ViewModel != null)
        {
            ViewModel.Resources.Add(dialog.Result);
        }
    }

    private async void OnAddDocumentClick(object? sender, RoutedEventArgs e)
    {
        var dialog = new AddDocumentDialog();
        await dialog.ShowDialog(this);

        if (dialog.Result != null && ViewModel != null)
        {
            ViewModel.AddDocument(dialog.Result);
        }
    }

    private void OnDocumentItemClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Models.DocumentInfo selectedDocument && ViewModel != null)
        {
            ViewModel.SelectDocument(selectedDocument);
        }
    }
}