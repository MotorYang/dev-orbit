using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using dev_orbit.Models;

namespace dev_orbit.ViewModels;

public class AddProjectDialogViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _projectName = string.Empty;
    public string ProjectName
    {
        get => _projectName;
        set
        {
            if (_projectName != value)
            {
                _projectName = value;
                OnPropertyChanged(nameof(ProjectName));
            }
        }
    }

    private string _localPath = string.Empty;
    public string LocalPath
    {
        get => _localPath;
        set
        {
            if (_localPath != value)
            {
                _localPath = value;
                OnPropertyChanged(nameof(LocalPath));
            }
        }
    }

    private string _description = string.Empty;
    public string Description
    {
        get => _description;
        set
        {
            if (_description != value)
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }
    }

    public ObservableCollection<EnvironmentVariable> EnvironmentVariables { get; } = new();

    public AddProjectDialogViewModel()
    {
        // Add some default environment variables
        EnvironmentVariables.Add(new EnvironmentVariable { Name = "JDK", Value = "17" });
        EnvironmentVariables.Add(new EnvironmentVariable { Name = "Node", Value = "18.x" });
        EnvironmentVariables.Add(new EnvironmentVariable { Name = "Python", Value = "" });
    }

    public void AddEnvironmentVariable()
    {
        EnvironmentVariables.Add(new EnvironmentVariable { Name = "", Value = "" });
    }

    public void RemoveEnvironmentVariable(EnvironmentVariable variable)
    {
        EnvironmentVariables.Remove(variable);
    }

    public Project CreateProject()
    {
        return new Project
        {
            Name = ProjectName,
            Path = LocalPath,
            Description = Description,
            IsActive = false,
            EnvironmentVariables = new ObservableCollection<EnvironmentVariable>(EnvironmentVariables)
        };
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
