using System;
using System.Collections.ObjectModel;

namespace BuddyBot.Models;

public class Conversation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "New Conversation";
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string FormattedTimestamp
    {
        get
        {
            if (Timestamp.Date == DateTime.Today)
                return Timestamp.ToString("h:mm tt");
            if (Timestamp.Date == DateTime.Today.AddDays(-1))
                return $"Yesterday, {Timestamp:h:mm tt}";
            return Timestamp.ToString("MMM dd, yyyy");
        }
    }
    public string PreviewSnippet { get; set; } = string.Empty;
    public string Category { get; set; } = "Recent"; // "Pinned", "Recent", "Archived"
    public bool IsPinned { get; set; }
    public string CategoryDisplay => IsPinned ? "Pinned" : "Recent";
    public ObservableCollection<ChatMessage> Messages { get; set; } = new();
}
