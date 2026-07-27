using System.Collections.ObjectModel;
using BuddyBot.Models;

namespace BuddyBot.Services;

public interface IConversationService
{
    ObservableCollection<Conversation> Conversations { get; }
    Conversation ActiveConversation { get; set; }
    event EventHandler<Conversation>? ActiveConversationChanged;
    
    Conversation CreateNewConversation(string? initialTitle = null);
    void SelectConversation(Conversation conversation);
    void TogglePin(Conversation conversation);
    void DeleteConversation(Conversation conversation);
    void AddMessage(Conversation conversation, string text, string sender, string? imageUrl = null);
    IEnumerable<Conversation> SearchConversations(string query, string categoryFilter = "All");
    void ClearAllHistory();
}
