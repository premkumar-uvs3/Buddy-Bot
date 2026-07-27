using System;

namespace BuddyBot.Models;

public class ChatMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Sender { get; set; } = "Assistant"; // "User" or "Assistant"
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string FormattedTimestamp => Timestamp.ToString("h:mm tt");
    public bool IsUser => Sender.Equals("User", StringComparison.OrdinalIgnoreCase);
    public bool IsAssistant => !IsUser;
    public string? ImageUrl { get; set; }
    public bool HasImage => !string.IsNullOrEmpty(ImageUrl);
}
