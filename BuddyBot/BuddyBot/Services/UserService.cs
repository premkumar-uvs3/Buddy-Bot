using System;
using BuddyBot.Models;

namespace BuddyBot.Services;

public class UserService : IUserService
{
    private UserProfile _currentUser = new();

    public UserProfile CurrentUser => _currentUser;

    public event EventHandler<UserProfile>? UserProfileChanged;

    public bool Login(string email, string password)
    {
        // Simple input validation check
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        _currentUser.Email = email;
        _currentUser.Name = email.Split('@')[0].Replace(".", " ");
        if (string.IsNullOrWhiteSpace(_currentUser.Name))
        {
            _currentUser.Name = "Buddy User";
        }
        else
        {
            // Capitalize names
            var words = _currentUser.Name.Split(' ');
            _currentUser.Name = string.Join(" ", words.Select(w => string.IsNullOrEmpty(w) ? "" : char.ToUpper(w[0]) + w.Substring(1)));
        }
        _currentUser.IsLoggedIn = true;

        UserProfileChanged?.Invoke(this, _currentUser);
        return true;
    }

    public void Logout()
    {
        _currentUser.IsLoggedIn = false;
        UserProfileChanged?.Invoke(this, _currentUser);
    }

    public void UpdateProfile(string name, string email)
    {
        _currentUser.Name = name;
        _currentUser.Email = email;
        UserProfileChanged?.Invoke(this, _currentUser);
    }

    public void UpdateSettings(string aiModel, string responseStyle, string theme, bool notifications, string apiKey)
    {
        _currentUser.SelectedAiModel = aiModel;
        _currentUser.ResponseStyle = responseStyle;
        _currentUser.ThemePreference = theme;
        _currentUser.NotificationsEnabled = notifications;
        _currentUser.ApiKey = apiKey;
        UserProfileChanged?.Invoke(this, _currentUser);
    }
}
