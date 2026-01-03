using System;

namespace dev_orbit.Models;

public class CommitInfo
{
    public string Message { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ShortHash { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string RelativeTime { get; set; } = string.Empty;
}
