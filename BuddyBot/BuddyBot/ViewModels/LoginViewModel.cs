using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BuddyBot.Services;
using Microsoft.Maui.Controls;

namespace BuddyBot.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IUserService _userService;

    [ObservableProperty]
    private string _email = "alex.morgan@example.com";

    [ObservableProperty]
    private string _password = "Password123!";

    [ObservableProperty]
    private string _emailErrorMessage = string.Empty;

    [ObservableProperty]
    private string _passwordErrorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasEmailError;

    [ObservableProperty]
    private bool _hasPasswordError;

    [ObservableProperty]
    private bool _isBusy;

    public LoginViewModel(IUserService userService)
    {
        _userService = userService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        HasEmailError = false;
        HasPasswordError = false;
        EmailErrorMessage = string.Empty;
        PasswordErrorMessage = string.Empty;

        // Validation
        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@") || !Email.Contains("."))
        {
            HasEmailError = true;
            EmailErrorMessage = "Please enter a valid email address (e.g. user@example.com).";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
        {
            HasPasswordError = true;
            PasswordErrorMessage = "Password must be at least 4 characters long.";
            return;
        }

        IsBusy = true;

        try
        {
            await Task.Delay(600); // Simulate network authentication
            bool success = _userService.Login(Email, Password);

            if (success)
            {
                // Navigate to Shell HomePage
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                HasEmailError = true;
                EmailErrorMessage = "Invalid credentials. Please check your email and password.";
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ForgotPasswordAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Reset Password", $"A password reset link has been sent to '{Email}'. Please check your inbox.", "OK");
        }
    }

    [RelayCommand]
    private async Task SocialLoginAsync(string provider)
    {
        IsBusy = true;
        await Task.Delay(400);
        _userService.Login($"user.{provider.ToLower()}@example.com", "social_pass");
        IsBusy = false;
        await Shell.Current.GoToAsync("//HomePage");
    }

    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.DisplayAlertAsync("Sign Up", "Sign Up feature demo. You can sign in directly with any email & password!", "Got it");
        }
    }
}
