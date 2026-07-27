using BuddyBot.ViewModels;
using Microsoft.Maui.Controls;

namespace BuddyBot.Views;

public partial class ChatPage : ContentPage
{
    private readonly ChatViewModel _viewModel;

    public ChatPage(ChatViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
        ScrollToBottom();
    }

    private void ScrollToBottom()
    {
        if (_viewModel.Messages != null && _viewModel.Messages.Count > 0)
        {
            MessagesCollectionView.ScrollTo(_viewModel.Messages.Count - 1, animate: false);
        }
    }
}
