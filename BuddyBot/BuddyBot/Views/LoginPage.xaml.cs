using BuddyBot.ViewModels;
using Microsoft.Maui.Controls;

namespace BuddyBot.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
