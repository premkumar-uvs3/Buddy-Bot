using System;
using BuddyBot.ViewModels;
using Microsoft.Maui.Controls;

namespace BuddyBot.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }

    private void OnClearSearchClicked(object? sender, EventArgs e)
    {
        _viewModel.SearchQuery = string.Empty;
    }

    private async void OnViewAllClicked(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//HistoryPage");
    }
}
