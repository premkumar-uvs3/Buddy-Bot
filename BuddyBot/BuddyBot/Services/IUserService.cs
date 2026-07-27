using System;
using BuddyBot.Models;

namespace BuddyBot.Services;

public interface IUserService
{
    UserProfile CurrentUser { get; }
    event EventHandler<UserProfile>? UserProfileChanged;
    bool Login(string email, string password);
    void Logout();
    void UpdateProfile(string name, string email);
    void UpdateSettings(string aiModel, string responseStyle, string theme, bool notifications, string apiKey);
}
