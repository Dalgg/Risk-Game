using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using RiskGame.Services;
using RiskGame.ViewModels;

namespace RiskGame.Views
{
    public partial class FriendsWindow : Window
    {
        public FriendsWindow()
        {
            InitializeComponent();
            SessionUser? currentSessionUser = SessionService.CurrentUser;
            if (currentSessionUser != null && !currentSessionUser.IsGuest)
            {
                DataContext = new FriendsViewModel(currentSessionUser);
            }
        }

        protected override void OnClosed(EventArgs eventArgs)
        {
            if (DataContext is FriendsViewModel friendsViewModel)
            {
                friendsViewModel.Deactivate();
            }
            base.OnClosed(eventArgs);
        }

        private void OnWindowLoaded(object? sender, RoutedEventArgs routedEventArgs)
        {
            RefreshButton.Focus();
            if (DataContext is FriendsViewModel friendsViewModel)
            {
                friendsViewModel.ReloadFriends();
            }
        }

        private void OnBackClick(object? sender, RoutedEventArgs routedEventArgs)
        {
            if (Application.Current != null
                && Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
            {
                MainWindow mainWindow = new MainWindow();
                desktopLifetime.MainWindow = mainWindow;
                mainWindow.Show();
                Close();
            }
        }
    }
}
