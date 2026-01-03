using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dev_orbit.Models;

public class CommitInfo : INotifyPropertyChanged
{
    private bool _isExpanded;

    public string Message { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ShortHash { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string RelativeTime { get; set; } = string.Empty;
    public ObservableCollection<string> FilesChanged { get; set; } = new();

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded != value)
            {
                _isExpanded = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
