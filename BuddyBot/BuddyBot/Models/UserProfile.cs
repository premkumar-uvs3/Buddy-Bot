namespace BuddyBot.Models;

public class UserProfile
{
    public string Name { get; set; } = "Alex Morgan";
    public string Email { get; set; } = "alex.morgan@example.com";
    public string AvatarUrl { get; set; } = "user_avatar.png";
    public string Initials => string.IsNullOrEmpty(Name) ? "BB" : string.Concat(Name.Split(' ').Select(x => x.FirstOrDefault())).ToUpper();
    public string Bio { get; set; } = "AI Tech Enthusiast & Mobile Architect";
    public bool IsLoggedIn { get; set; } = true;
    public string SelectedAiModel { get; set; } = "GPT-4o";
    public string ResponseStyle { get; set; } = "Helpful & Detailed";
    public string ThemePreference { get; set; } = "Dark";
    public bool NotificationsEnabled { get; set; } = true;
    public string ApiKey { get; set; } = "sk-proj-••••••••••••••••3A9x";
}
