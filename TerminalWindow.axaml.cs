using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace dev_orbit;

public partial class TerminalWindow : Window
{
    private readonly ObservableCollection<string> _outputLines = new();
    private Process? _shellProcess;
    private string _workingDirectory = "";
    private string _shellName = "cmd";

    public TerminalWindow() : this(Environment.CurrentDirectory)
    {
    }

    public TerminalWindow(string workingDirectory)
    {
        InitializeComponent();

        _workingDirectory = string.IsNullOrWhiteSpace(workingDirectory)
            ? Environment.CurrentDirectory
            : workingDirectory;

        InitializeTerminal();
    }

    private void InitializeTerminal()
    {
        TerminalOutput.ItemsSource = _outputLines;

        // Determine shell and update UI
        if (OperatingSystem.IsWindows())
        {
            _shellName = "powershell";
            TitleShell.Text = "powershell";
        }
        else if (OperatingSystem.IsMacOS() || OperatingSystem.IsLinux())
        {
            _shellName = Environment.GetEnvironmentVariable("SHELL") ?? "/bin/bash";
            TitleShell.Text = Path.GetFileName(_shellName);
        }
        else
        {
            _shellName = "cmd";
            TitleShell.Text = "cmd";
        }

        // Update paths
        TitlePath.Text = _workingDirectory;
        SessionText.Text = $"Current session: {_workingDirectory}";
        PromptPath.Text = $"~{Path.GetFileName(_workingDirectory)}";

        // Focus on command input
        CommandInput.Focus();
    }

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        _shellProcess?.Kill();
        _shellProcess?.Dispose();
        Close();
    }

    private async void OnCopyClick(object? sender, RoutedEventArgs e)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard != null)
        {
            // Copy all terminal output
            var allText = string.Join(Environment.NewLine, _outputLines);
            await clipboard.SetTextAsync(allText);
        }
    }

    private async void OnCommandKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox textBox)
        {
            var command = textBox.Text?.Trim() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(command))
            {
                // Add command to output
                _outputLines.Add($"→ ~{Path.GetFileName(_workingDirectory)} {command}");

                // Execute command
                await ExecuteCommandAsync(command);

                // Clear input
                textBox.Text = string.Empty;

                // Scroll to bottom
                await Task.Delay(50);
                TerminalScrollViewer.ScrollToEnd();
            }
        }
        else if (e.Key == Key.C && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            // Ctrl+C handling
            _outputLines.Add("^C");
            if (sender is TextBox tb)
            {
                tb.Text = string.Empty;
            }
        }
    }

    private async Task ExecuteCommandAsync(string command)
    {
        try
        {
            var processStartInfo = new ProcessStartInfo
            {
                WorkingDirectory = _workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            if (OperatingSystem.IsWindows())
            {
                // Handle special commands
                if (command.StartsWith("cd ", StringComparison.OrdinalIgnoreCase))
                {
                    var newPath = command.Substring(3).Trim().Trim('"');
                    if (Path.IsPathRooted(newPath))
                    {
                        if (Directory.Exists(newPath))
                        {
                            _workingDirectory = newPath;
                            UpdatePromptPath();
                        }
                        else
                        {
                            _outputLines.Add($"Directory not found: {newPath}");
                        }
                    }
                    else
                    {
                        var combined = Path.Combine(_workingDirectory, newPath);
                        if (Directory.Exists(combined))
                        {
                            _workingDirectory = Path.GetFullPath(combined);
                            UpdatePromptPath();
                        }
                        else
                        {
                            _outputLines.Add($"Directory not found: {newPath}");
                        }
                    }
                    return;
                }

                processStartInfo.FileName = "powershell.exe";
                processStartInfo.Arguments = $"-NoProfile -Command \"{command}\"";
            }
            else
            {
                // Handle cd on Unix systems
                if (command.StartsWith("cd ", StringComparison.Ordinal))
                {
                    var newPath = command.Substring(3).Trim().Trim('"');

                    // Handle ~ expansion
                    if (newPath.StartsWith("~"))
                    {
                        newPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + newPath.Substring(1);
                    }

                    if (Path.IsPathRooted(newPath))
                    {
                        if (Directory.Exists(newPath))
                        {
                            _workingDirectory = newPath;
                            UpdatePromptPath();
                        }
                        else
                        {
                            _outputLines.Add($"cd: no such file or directory: {newPath}");
                        }
                    }
                    else
                    {
                        var combined = Path.Combine(_workingDirectory, newPath);
                        if (Directory.Exists(combined))
                        {
                            _workingDirectory = Path.GetFullPath(combined);
                            UpdatePromptPath();
                        }
                        else
                        {
                            _outputLines.Add($"cd: no such file or directory: {newPath}");
                        }
                    }
                    return;
                }

                processStartInfo.FileName = _shellName;
                processStartInfo.Arguments = $"-c \"{command.Replace("\"", "\\\"")}\"";
            }

            using var process = new Process { StartInfo = processStartInfo };

            process.OutputDataReceived += (sender, args) =>
            {
                if (!string.IsNullOrEmpty(args.Data))
                {
                    Dispatcher.UIThread.Post(() => _outputLines.Add(args.Data));
                }
            };

            process.ErrorDataReceived += (sender, args) =>
            {
                if (!string.IsNullOrEmpty(args.Data))
                {
                    Dispatcher.UIThread.Post(() => _outputLines.Add(args.Data));
                }
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            await process.WaitForExitAsync();

            // Add blank line after command output
            if (process.ExitCode != 0)
            {
                _outputLines.Add($"[Exit code: {process.ExitCode}]");
            }
        }
        catch (Exception ex)
        {
            _outputLines.Add($"Error executing command: {ex.Message}");
        }
    }

    private void UpdatePromptPath()
    {
        TitlePath.Text = _workingDirectory;
        SessionText.Text = $"Current session: {_workingDirectory}";
        PromptPath.Text = $"~{Path.GetFileName(_workingDirectory)}";
    }
}
