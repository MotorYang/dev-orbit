using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using dev_orbit.Models;
using System.Reflection;

namespace dev_orbit.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    public ObservableCollection<Project> Projects { get; } = new();
    public ObservableCollection<CommitInfo> RecentCommits { get; } = new();
    public ObservableCollection<DiskUsageInfo> DiskUsage { get; } = new();

    public string ActiveProjectName { get; set; } = "E-Commerce Backend";
    public string ActiveProjectPath { get; set; } = "/Users/dev/work/ecommerce-api";
    public bool IsProjectActive { get; set; } = true;

    public double TotalDiskUsageMB { get; set; }

    private bool _isEditing = false;
    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            if (_isEditing != value)
            {
                _isEditing = value;
                OnPropertyChanged(nameof(IsEditing));
                OnPropertyChanged(nameof(IsNotEditing));
            }
        }
    }

    public bool IsNotEditing => !IsEditing;

    private bool _isSidebarCollapsed = false;
    public bool IsSidebarCollapsed
    {
        get => _isSidebarCollapsed;
        set
        {
            if (_isSidebarCollapsed != value)
            {
                _isSidebarCollapsed = value;
                OnPropertyChanged(nameof(IsSidebarCollapsed));
                OnPropertyChanged(nameof(IsSidebarExpanded));
                OnPropertyChanged(nameof(SidebarWidth));
            }
        }
    }

    public bool IsSidebarExpanded => !IsSidebarCollapsed;

    public double SidebarWidth => IsSidebarCollapsed ? 60 : 200;

    private bool _isLibraryFullscreen = false;
    public bool IsLibraryFullscreen
    {
        get => _isLibraryFullscreen;
        set
        {
            if (_isLibraryFullscreen != value)
            {
                _isLibraryFullscreen = value;
                OnPropertyChanged(nameof(IsLibraryFullscreen));
                OnPropertyChanged(nameof(IsLibraryNormal));
            }
        }
    }

    public bool IsLibraryNormal => !IsLibraryFullscreen;

    private bool _isSplitViewEnabled = false;
    public bool IsSplitViewEnabled
    {
        get => _isSplitViewEnabled;
        set
        {
            if (_isSplitViewEnabled != value)
            {
                _isSplitViewEnabled = value;
                OnPropertyChanged(nameof(IsSplitViewEnabled));
                OnPropertyChanged(nameof(IsSingleView));
            }
        }
    }

    public bool IsSingleView => !IsSplitViewEnabled;

    private string _markdownContent = @"# Architecture Overview

## Architecture Notes

- Using Eureka for service discovery.
- Need to refactor the payment gateway integration next sprint.
- **TODO:** Upgrade Spring Cloud version.";

    public string MarkdownContent
    {
        get => _markdownContent;
        set
        {
            if (_markdownContent != value)
            {
                _markdownContent = value;
                OnPropertyChanged(nameof(MarkdownContent));
            }
        }
    }

    public MainWindowViewModel()
    {
        LoadSampleData();
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public void ToggleEditMode()
    {
        IsEditing = !IsEditing;
    }

    public void ToggleSidebar()
    {
        IsSidebarCollapsed = !IsSidebarCollapsed;
    }

    public void ToggleLibraryFullscreen()
    {
        IsLibraryFullscreen = !IsLibraryFullscreen;
    }

    public void ToggleSplitView()
    {
        IsSplitViewEnabled = !IsSplitViewEnabled;
    }

    private void LoadSampleData()
    {
        // Load projects
        Projects.Add(new Project
        {
            Name = "E-Commerce Backend",
            Path = "/Users/dev/work/ecommerce-...",
            IsActive = true
        });
        Projects.Add(new Project
        {
            Name = "Admin Dashboard UI",
            Path = "/Users/dev/work/admin-ui"
        });

        // Load recent commits
        RecentCommits.Add(new CommitInfo
        {
            Message = "fix: payment callback handling",
            Author = "Me",
            ShortHash = "a1b3c3d",
            Timestamp = DateTime.Now.AddMinutes(-10),
            RelativeTime = "10 mins ago"
        });
        RecentCommits.Add(new CommitInfo
        {
            Message = "feat: add stripe webhook",
            Author = "Me",
            ShortHash = "e5f6g7h",
            Timestamp = DateTime.Now.AddHours(-5),
            RelativeTime = "2024-05-19 14:20"
        });
        RecentCommits.Add(new CommitInfo
        {
            Message = "chore: update deps",
            Author = "Alex",
            ShortHash = "18j9kk1",
            Timestamp = DateTime.Now.AddDays(-1),
            RelativeTime = "2024-05-18 11:00"
        });

        // Load disk usage
        DiskUsage.Add(new DiskUsageInfo { Category = "CODE", SizeMB = 120, Color = "#4A9EFF" });
        DiskUsage.Add(new DiskUsageInfo { Category = "IMAGE", SizeMB = 50, Color = "#00D9B5" });
        DiskUsage.Add(new DiskUsageInfo { Category = "CONFIG", SizeMB = 5, Color = "#FFB84D" });
        DiskUsage.Add(new DiskUsageInfo { Category = "OTHER", SizeMB = 275, Color = "#6B7280" });

        TotalDiskUsageMB = DiskUsage.Sum(d => d.SizeMB);
    }
}
