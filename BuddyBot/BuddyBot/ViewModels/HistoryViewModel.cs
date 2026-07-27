using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BuddyBot.Models;
using BuddyBot.Services;
using Microsoft.Maui.Controls;

namespace BuddyBot.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly IConversationService _conversationService;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _selectedCategory = "All"; // "All", "Pinned", "Recent"

    [ObservableProperty]
    private ObservableCollection<Conversation> _filteredConversations = new();

    public HistoryViewModel(IConversationService conversationService)
    {
        _conversationService = conversationService;
        LoadHistory();
    }

    public void OnAppearing()
    {
        LoadHistory();
    }

    partial void OnSearchQueryChanged(string value)
    {
        LoadHistory();
    }

    partial void OnSelectedCategoryChanged(string value)
    {
        LoadHistory();
    }

    private void LoadHistory()
    {
        var items = _conversationService.SearchConversations(SearchQuery, SelectedCategory);
        FilteredConversations = new ObservableCollection<Conversation>(items);
    }

    [RelayCommand]
    private void SelectCategory(string category)
    {
        SelectedCategory = category;
    }

    [RelayCommand]
    private async Task OpenConversationAsync(Conversation conversation)
    {
        if (conversation != null)
        {
            _conversationService.SelectConversation(conversation);
            await Shell.Current.GoToAsync("//ChatPage");
        }
    }

    [RelayCommand]
    private void TogglePin(Conversation conversation)
    {
        if (conversation != null)
        {
            _conversationService.TogglePin(conversation);
            LoadHistory();
        }
    }

    [RelayCommand]
    private async Task EditTitleAsync(Conversation conversation)
    {
        if (conversation != null && Shell.Current != null)
        {
            string newTitle = await Shell.Current.DisplayPromptAsync("Edit Title", "Enter new conversation title:", initialValue: conversation.Title);
            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                conversation.Title = newTitle.Trim();
                LoadHistory();
            }
        }
    }

    [RelayCommand]
    private async Task DeleteConversationAsync(Conversation conversation)
    {
        if (conversation != null && Shell.Current != null)
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Delete Conversation", $"Are you sure you want to delete '{conversation.Title}'?", "Delete", "Cancel");
            if (confirm)
            {
                _conversationService.DeleteConversation(conversation);
                LoadHistory();
            }
        }
    }

    [RelayCommand]
    private async Task ClearAllAsync()
    {
        if (Shell.Current != null)
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Clear All History", "Are you sure you want to clear all conversations? This cannot be undone.", "Clear All", "Cancel");
            if (confirm)
            {
                _conversationService.ClearAllHistory();
                LoadHistory();
            }
        }
    }
}
