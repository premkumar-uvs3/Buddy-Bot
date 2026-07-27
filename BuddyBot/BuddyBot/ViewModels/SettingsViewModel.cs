using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BuddyBot.Models;
using BuddyBot.Services;
using Microsoft.Maui.Controls;

namespace BuddyBot.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IUserService _userService;
    private readonly IConversationService _conversationService;

    [ObservableProperty]
    private UserProfile _user;

    [ObservableProperty]
    private List<string> _aiModels = new() { "GPT-4o", "Gemini 1.5 Pro", "Claude 3.5 Sonnet", "Gemini Flash 3.6" };

    [ObservableProperty]
    private string _selectedAiModel;

    [ObservableProperty]
    private List<string> _responseStyles = new() { "Helpful & Detailed", "Concise & Fast", "Creative & Expressive", "Technical & Precise" };

    [ObservableProperty]
    private string _selectedResponseStyle;

    [ObservableProperty]
    private List<string> _themes = new() { "Dark", "System Default", "Light" };

    [ObservableProperty]
    private string _selectedTheme;

    [ObservableProperty]
    private bool _notificationsEnabled;

    [ObservableProperty]
    private string _apiKey;

    [ObservableProperty]
    private string _appVersion = "v1.2.0 (Build 2026)";

    public SettingsViewModel(IUserService userService, IConversationService conversationService)
    {
        _userService = userService;
        _conversationService = conversationService;

        _user = _userService.CurrentUser;
        _selectedAiModel = _user.SelectedAiModel;
        _selectedResponseStyle = _user.ResponseStyle;
        _selectedTheme = _user.ThemePreference;
        _notificationsEnabled = _user.NotificationsEnabled;
        _apiKey = _user.ApiKey;

        _userService.UserProfileChanged += (s, u) =>
        {
            User = u;
            SelectedAiModel = u.SelectedAiModel;
            SelectedResponseStyle = u.ResponseStyle;
            SelectedTheme = u.ThemePreference;
            NotificationsEnabled = u.NotificationsEnabled;
            ApiKey = u.ApiKey;
        };
    }

    public void OnAppearing()
    {
        User = _userService.CurrentUser;
    }

    partial void OnSelectedAiModelChanged(string value) => SaveSettings();
    partial void OnSelectedResponseStyleChanged(string value) => SaveSettings();
    partial void OnSelectedThemeChanged(string value) => SaveSettings();
    partial void OnNotificationsEnabledChanged(bool value) => SaveSettings();

    private void SaveSettings()
    {
        _userService.UpdateSettings(SelectedAiModel, SelectedResponseStyle, SelectedTheme, NotificationsEnabled, ApiKey);
    }

    [RelayCommand]
    private async Task EditProfileAsync()
    {
        if (Shell.Current != null)
        {
            string newName = await Shell.Current.DisplayPromptAsync("Edit Profile", "Update Full Name:", initialValue: User.Name);
            if (!string.IsNullOrWhiteSpace(newName))
            {
                _userService.UpdateProfile(newName.Trim(), User.Email);
            }
        }
    }

    [RelayCommand]
    private async Task UpdateApiKeyAsync()
    {
        if (Shell.Current != null)
        {
            string newKey = await Shell.Current.DisplayPromptAsync("API Key", "Enter new Open/Gemini API Key:", initialValue: ApiKey);
            if (!string.IsNullOrWhiteSpace(newKey))
            {
                ApiKey = newKey.Trim();
                SaveSettings();
                await Shell.Current.DisplayAlertAsync("Success", "API Key updated securely.", "OK");
            }
        }
    }

    [RelayCommand]
    private async Task ClearHistoryAsync()
    {
        if (Shell.Current != null)
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Warning", "Are you sure you want to delete all chat history? This action cannot be reversed.", "Clear All", "Cancel");
            if (confirm)
            {
                _conversationService.ClearAllHistory();
                await Shell.Current.DisplayAlertAsync("Done", "All conversation history has been cleared.", "OK");
            }
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        if (Shell.Current != null)
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Sign Out", "Are you sure you want to sign out of BuddyBot?", "Sign Out", "Cancel");
            if (confirm)
            {
                _userService.Logout();
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }

    [RelayCommand]
    private async Task OpenHelpSupportAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Help & Support", "BuddyBot v1.2.0\nFor assistance, visit support.buddybot.ai or contact our 24/7 AI help desk.", "OK");
        }
    }
}
