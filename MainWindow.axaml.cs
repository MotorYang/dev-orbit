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
}