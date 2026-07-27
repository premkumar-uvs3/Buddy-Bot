using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BuddyBot.Models;
using BuddyBot.Services;
using Microsoft.Maui.Controls;

namespace BuddyBot.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly IUserService _userService;
    private readonly IConversationService _conversationService;

    [ObservableProperty]
    private UserProfile _user;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Conversation> _filteredRecentConversations = new();

    public HomeViewModel(IUserService userService, IConversationService conversationService)
    {
        _userService = userService;
        _conversationService = conversationService;
        _user = _userService.CurrentUser;

        _userService.UserProfileChanged += (s, u) => User = u;
        LoadConversations();
    }

    public void OnAppearing()
    {
        User = _userService.CurrentUser;
        LoadConversations();
    }

    partial void OnSearchQueryChanged(string value)
    {
        FilterConversations();
    }

    private void LoadConversations()
    {
        FilterConversations();
    }

    private void FilterConversations()
    {
        var result = _conversationService.SearchConversations(SearchQuery);
        FilteredRecentConversations = new ObservableCollection<Conversation>(result);
    }

    [RelayCommand]
    private async Task StartNewChatAsync()
    {
        var newConv = _conversationService.CreateNewConversation("New Assistant Chat");
        _conversationService.SelectConversation(newConv);
        await Shell.Current.GoToAsync("//ChatPage");
    }

    [RelayCommand]
    private async Task SelectConversationAsync(Conversation conversation)
    {
        if (conversation != null)
        {
            _conversationService.SelectConversation(conversation);
            await Shell.Current.GoToAsync("//ChatPage");
        }
    }

    [RelayCommand]
    private async Task OpenFlyoutAsync()
    {
        Shell.Current.FlyoutIsPresented = !Shell.Current.FlyoutIsPresented;
        await Task.CompletedTask;
    }
}
