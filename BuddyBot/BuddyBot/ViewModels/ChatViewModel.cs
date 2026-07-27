using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BuddyBot.Models;
using BuddyBot.Services;
using Microsoft.Maui.Controls;

namespace BuddyBot.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly IConversationService _conversationService;
    private readonly IUserService _userService;

    [ObservableProperty]
    private Conversation _activeConversation;

    [ObservableProperty]
    private string _currentMessageText = string.Empty;

    [ObservableProperty]
    private bool _isBotThinking;

    public ObservableCollection<ChatMessage> Messages => ActiveConversation?.Messages ?? new();

    public ChatViewModel(IConversationService conversationService, IUserService userService)
    {
        _conversationService = conversationService;
        _userService = userService;
        _activeConversation = _conversationService.ActiveConversation;

        _conversationService.ActiveConversationChanged += (s, conv) =>
        {
            ActiveConversation = conv;
            OnPropertyChanged(nameof(Messages));
        };
    }

    public void OnAppearing()
    {
        ActiveConversation = _conversationService.ActiveConversation;
        OnPropertyChanged(nameof(Messages));
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentMessageText)) return;

        string userText = CurrentMessageText.Trim();
        CurrentMessageText = string.Empty;

        // Add User Message
        _conversationService.AddMessage(ActiveConversation, userText, "User");
        OnPropertyChanged(nameof(Messages));

        // Simulate AI Bot response
        IsBotThinking = true;
        await Task.Delay(800);

        string botResponse = GenerateAiReply(userText, _userService.CurrentUser.SelectedAiModel);
        _conversationService.AddMessage(ActiveConversation, botResponse, "Assistant");
        
        IsBotThinking = false;
        OnPropertyChanged(nameof(Messages));
    }

    private string GenerateAiReply(string query, string modelName)
    {
        string q = query.ToLower();
        if (q.Contains("hello") || q.Contains("hi") || q.Contains("hey"))
        {
            return $"Hello! I'm running on **{modelName}**. How can I assist you with your project, travel plans, or code today?";
        }
        if (q.Contains("travel") || q.Contains("hotel") || q.Contains("flight"))
        {
            return "Here are key travel tips for your trip:\n• Book accommodations at least 3 weeks in advance.\n• Purchase a regional transit card for fast local travel.\n• Keep digital backups of your passport & tickets!";
        }
        if (q.Contains("code") || q.Contains("maui") || q.Contains("dotnet") || q.Contains("c#"))
        {
            return "In .NET MAUI with MVVM:\n```csharp\n[RelayCommand]\nprivate async Task ExecuteAction()\n{\n    await Shell.Current.GoToAsync(\"//HomePage\");\n}\n```\n`CommunityToolkit.Mvvm` makes data binding seamless and maintainable!";
        }
        
        return $"Great point regarding **\"{query}\"**!\n\nI have processed your request using **{modelName}**.\n• Synthesized response context.\n• Applied formatting & recommendations.\n\nIs there anything specific you would like me to elaborate on?";
    }

    [RelayCommand]
    private async Task AttachImageAsync()
    {
        if (Shell.Current != null)
        {
            _conversationService.AddMessage(ActiveConversation, "Shared image reference from camera roll.", "User", "dotnet_bot.png");
            OnPropertyChanged(nameof(Messages));

            await Task.Delay(500);
            _conversationService.AddMessage(ActiveConversation, "I analyzed your uploaded image: It features the friendly .NET Bot avatar ready for action!", "Assistant");
            OnPropertyChanged(nameof(Messages));
        }
    }

    [RelayCommand]
    private async Task VoiceInputAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Voice Input", "Listening... (Speak now). Voice dictation active.", "Done");
            CurrentMessageText = "Explain MVVM pattern in .NET MAUI";
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("//HomePage");
    }

    [RelayCommand]
    private async Task OpenSettingsAsync()
    {
        await Shell.Current.GoToAsync("//SettingsPage");
    }
}
