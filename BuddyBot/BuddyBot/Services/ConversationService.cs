using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BuddyBot.Models;

namespace BuddyBot.Services;

public class ConversationService : IConversationService
{
    private readonly ObservableCollection<Conversation> _conversations = new();
    private Conversation _activeConversation;

    public ObservableCollection<Conversation> Conversations => _conversations;

    public Conversation ActiveConversation
    {
        get => _activeConversation;
        set
        {
            if (_activeConversation != value)
            {
                _activeConversation = value;
                ActiveConversationChanged?.Invoke(this, _activeConversation);
            }
        }
    }

    public event EventHandler<Conversation>? ActiveConversationChanged;

    public ConversationService()
    {
        InitializeMockData();
        _activeConversation = _conversations.FirstOrDefault() ?? CreateNewConversation("Travel Itinerary");
    }

    private void InitializeMockData()
    {
        // 1. Travel Itinerary (Active demo conversation with images & rich messages)
        var travelItinerary = new Conversation
        {
            Id = "conv-1",
            Title = "Travel Itinerary",
            Timestamp = DateTime.Now.AddMinutes(-15),
            PreviewSnippet = "Here is your 5-day Japan exploration schedule featuring Tokyo & Kyoto...",
            IsPinned = true,
            Category = "Pinned"
        };
        travelItinerary.Messages.Add(new ChatMessage
        {
            Sender = "User",
            Content = "Can you build a 5-day travel itinerary for visiting Tokyo and Kyoto?",
            Timestamp = DateTime.Now.AddMinutes(-20)
        });
        travelItinerary.Messages.Add(new ChatMessage
        {
            Sender = "Assistant",
            Content = "Certainly! Here is an optimized 5-day itinerary:\n\n• **Day 1:** Explore Shinjuku, Shibuya Crossing, and Meiji Shrine in Tokyo.\n• **Day 2:** Visit Senso-ji Temple in Asakusa and enjoy teamLab Planets.\n• **Day 3:** Take the Bullet Train (Shinkansen) to Kyoto and visit Fushimi Inari Taisha.\n• **Day 4:** Stroll through Arashiyama Bamboo Grove and Kinkaku-ji (Golden Pavilion).\n• **Day 5:** Tea ceremony experience and traditional Gion walk.",
            Timestamp = DateTime.Now.AddMinutes(-18)
        });
        travelItinerary.Messages.Add(new ChatMessage
        {
            Sender = "User",
            Content = "That looks fantastic! Do you have any recommendations for traditional matcha spots in Kyoto?",
            Timestamp = DateTime.Now.AddMinutes(-16)
        });
        travelItinerary.Messages.Add(new ChatMessage
        {
            Sender = "Assistant",
            Content = "Here are top-rated traditional matcha spots in Kyoto:\n\n1. **Tsujiri Honten** in Gion - Renowned for matcha parfaits and ceremonial green tea.\n2. **Ippodo Tea Co.** - Historic tea house offering guided tastings.\n3. **Maccha House** - Famous for rich matcha tiramisu served in wooden boxes.",
            Timestamp = DateTime.Now.AddMinutes(-15)
        });

        // 2. Design Ideas
        var designIdeas = new Conversation
        {
            Id = "conv-2",
            Title = "Design Ideas",
            Timestamp = DateTime.Today.AddHours(10).AddMinutes(45),
            PreviewSnippet = "Design Ideas, new areas to consider for dark UI glassmorphism and mobile UX animations...",
            IsPinned = true,
            Category = "Pinned"
        };
        designIdeas.Messages.Add(new ChatMessage
        {
            Sender = "User",
            Content = "Give me creative design ideas for modern dark-themed mobile app interfaces.",
            Timestamp = DateTime.Today.AddHours(10).AddMinutes(40)
        });
        designIdeas.IdeasMock();

        // 3. Project Feedback
        var projectFeedback = new Conversation
        {
            Id = "conv-3",
            Title = "Project Feedback",
            Timestamp = DateTime.Today.AddHours(16).AddMinutes(20),
            PreviewSnippet = "Project feedback is a project summary detailing Sprint 4 deliverables and MVVM code review notes...",
            IsPinned = false,
            Category = "Recent"
        };
        projectFeedback.Messages.Add(new ChatMessage
        {
            Sender = "User",
            Content = "Can you summarize our project feedback from today's architectural review?",
            Timestamp = DateTime.Today.AddHours(16).AddMinutes(15)
        });
        projectFeedback.Messages.Add(new ChatMessage
        {
            Sender = "Assistant",
            Content = "Project feedback summary:\n• MVVM pattern successfully implemented with CommunityToolkit.Mvvm.\n• XAML styles cleanly organized in Resources/Styles.\n• UI response time is sub-100ms with smooth animations.",
            Timestamp = DateTime.Today.AddHours(16).AddMinutes(20)
        });

        // 4. Recipe Suggestion
        var recipeSuggestion = new Conversation
        {
            Id = "conv-4",
            Title = "Recipe Suggestion",
            Timestamp = DateTime.Today.AddHours(9).AddMinutes(11),
            PreviewSnippet = "Recipe suggestion, generate ideas for high-protein Mediterranean dinner bowls in 20 minutes...",
            IsPinned = false,
            Category = "Recent"
        };
        recipeSuggestion.Messages.Add(new ChatMessage
        {
            Sender = "User",
            Content = "Recipe suggestion: quick high-protein Mediterranean bowl.",
            Timestamp = DateTime.Today.AddHours(9).AddMinutes(10)
        });
        recipeSuggestion.Messages.Add(new ChatMessage
        {
            Sender = "Assistant",
            Content = "Try a **Grilled Chicken Quinoa Bowl** with cucumbers, cherry tomatoes, kalamata olives, feta cheese, and tzatziki drizzle!",
            Timestamp = DateTime.Today.AddHours(9).AddMinutes(11)
        });

        _conversations.Add(travelItinerary);
        _conversations.Add(designIdeas);
        _conversations.Add(projectFeedback);
        _conversations.Add(recipeSuggestion);
    }

    public Conversation CreateNewConversation(string? initialTitle = null)
    {
        var title = string.IsNullOrWhiteSpace(initialTitle) ? $"Chat {DateTime.Now:MM/dd HH:mm}" : initialTitle;
        var conversation = new Conversation
        {
            Title = title,
            Timestamp = DateTime.Now,
            PreviewSnippet = "Start of a new conversation with BuddyBot.",
            Category = "Recent",
            IsPinned = false
        };

        conversation.Messages.Add(new ChatMessage
        {
            Sender = "Assistant",
            Content = $"Hello! I'm **BuddyBot**. How can I help you with **{title}** today?",
            Timestamp = DateTime.Now
        });

        _conversations.Insert(0, conversation);
        ActiveConversation = conversation;
        return conversation;
    }

    public void SelectConversation(Conversation conversation)
    {
        if (conversation != null)
        {
            ActiveConversation = conversation;
        }
    }

    public void TogglePin(Conversation conversation)
    {
        if (conversation != null)
        {
            conversation.IsPinned = !conversation.IsPinned;
            conversation.Category = conversation.IsPinned ? "Pinned" : "Recent";
            
            // Trigger refresh by re-inserting or updating collection order
            var index = _conversations.IndexOf(conversation);
            if (index >= 0)
            {
                _conversations.RemoveAt(index);
                if (conversation.IsPinned)
                    _conversations.Insert(0, conversation);
                else
                    _conversations.Add(conversation);
            }
        }
    }

    public void DeleteConversation(Conversation conversation)
    {
        if (conversation != null && _conversations.Contains(conversation))
        {
            _conversations.Remove(conversation);
            if (ActiveConversation == conversation)
            {
                ActiveConversation = _conversations.FirstOrDefault() ?? CreateNewConversation("New Chat");
            }
        }
    }

    public void AddMessage(Conversation conversation, string text, string sender, string? imageUrl = null)
    {
        if (conversation == null || string.IsNullOrWhiteSpace(text)) return;

        var message = new ChatMessage
        {
            Sender = sender,
            Content = text,
            Timestamp = DateTime.Now,
            ImageUrl = imageUrl
        };

        conversation.Messages.Add(message);
        conversation.Timestamp = DateTime.Now;
        conversation.PreviewSnippet = text;

        // Move updated conversation to top
        int index = _conversations.IndexOf(conversation);
        if (index > 0)
        {
            _conversations.Move(index, 0);
        }
    }

    public IEnumerable<Conversation> SearchConversations(string query, string categoryFilter = "All")
    {
        var items = _conversations.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(categoryFilter) && !categoryFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            if (categoryFilter.Equals("Pinned", StringComparison.OrdinalIgnoreCase))
                items = items.Where(c => c.IsPinned);
            else if (categoryFilter.Equals("Recent", StringComparison.OrdinalIgnoreCase))
                items = items.Where(c => !c.IsPinned);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            items = items.Where(c => 
                c.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.PreviewSnippet.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.Messages.Any(m => m.Content.Contains(query, StringComparison.OrdinalIgnoreCase))
            );
        }

        return items;
    }

    public void ClearAllHistory()
    {
        _conversations.Clear();
        CreateNewConversation("New Chat");
    }
}

internal static class ConvExtensions
{
    public static void IdeasMock(this Conversation c)
    {
        c.Messages.Add(new ChatMessage
        {
            Sender = "Assistant",
            Content = "Here are key areas to consider for dark glassmorphic mobile UI:\n• Deep navy hues (`#0D223A`)\n• Vibrant cyan focus elements (`#00E5FF`)\n• Subtle inner card shadows and soft border highlights.",
            Timestamp = DateTime.Today.AddHours(10).AddMinutes(45)
        });
    }
}
