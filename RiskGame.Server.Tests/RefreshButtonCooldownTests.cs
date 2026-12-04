extern alias Client;

using System;
using System.Globalization;
using Xunit;
using RiskGame.Server.Tests.Builders;
using FriendsViewModel = Client::RiskGame.ViewModels.FriendsViewModel;
using InboxViewModel = Client::RiskGame.ViewModels.InboxViewModel;
using LeaderboardViewModel = Client::RiskGame.ViewModels.LeaderboardViewModel;
using ProfileViewModel = Client::RiskGame.ViewModels.ProfileViewModel;
using RefreshCooldown = Client::RiskGame.Services.RefreshCooldown;
using Strings = Client::RiskGame.Resources.Strings;

namespace RiskGame.Server.Tests
{
    public sealed class RefreshButtonCooldownTests
    {
        private const int FullCooldownSeconds = 5;

        [Fact]
        public void FriendsRefreshCommand_DuringCooldown_CannotExecute()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            FriendsViewModel viewModel = builder.BuildFriendsViewModel(cooldown);

            cooldown.Start();

            Assert.False(viewModel.RefreshCommand.CanExecute(null));
        }

        [Fact]
        public void FriendsSendRequestCommand_DuringRefreshCooldown_RemainsExecutable()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            FriendsViewModel viewModel = builder.BuildFriendsViewModel(cooldown);

            cooldown.Start();

            Assert.True(viewModel.SendRequestCommand.CanExecute(null));
        }

        [Fact]
        public void FriendsRefreshCommand_AfterCooldownExpires_CanExecuteAgain()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            FriendsViewModel viewModel = builder.BuildFriendsViewModel(cooldown);
            cooldown.Start();
            builder.TimeProvider.Advance(TimeSpan.FromSeconds(FullCooldownSeconds));

            builder.TimeProvider.TriggerTick();

            Assert.True(viewModel.RefreshCommand.CanExecute(null));
        }

        [Fact]
        public void InboxRefreshCommand_DuringCooldown_CannotExecute()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            InboxViewModel viewModel = builder.BuildInboxViewModel(cooldown);

            cooldown.Start();

            Assert.False(viewModel.RefreshCommand.CanExecute(null));
        }

        [Fact]
        public void InboxRefreshButtonLabel_DuringCooldown_DisplaysCountdown()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            InboxViewModel viewModel = builder.BuildInboxViewModel(cooldown);
            string expectedLabel = string.Format(
                CultureInfo.CurrentCulture,
                Strings.RefreshCooldownFormat,
                Strings.ProfileRefresh,
                FullCooldownSeconds);

            cooldown.Start();

            Assert.Equal(expectedLabel, viewModel.RefreshButtonLabel);
        }

        [Fact]
        public void LeaderboardRefreshCommand_DuringCooldown_CannotExecute()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            LeaderboardViewModel viewModel = builder.BuildLeaderboardViewModel(cooldown);

            cooldown.Start();

            Assert.False(viewModel.RefreshCommand.CanExecute(null));
        }

        [Fact]
        public void LeaderboardGlobalCommand_DuringRefreshCooldown_RemainsExecutable()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            LeaderboardViewModel viewModel = builder.BuildLeaderboardViewModel(cooldown);

            cooldown.Start();

            Assert.True(viewModel.GlobalCommand.CanExecute(null));
        }

        [Fact]
        public void LeaderboardFriendsCommand_DuringRefreshCooldown_RemainsExecutable()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            LeaderboardViewModel viewModel = builder.BuildLeaderboardViewModel(cooldown);

            cooldown.Start();

            Assert.True(viewModel.FriendsCommand.CanExecute(null));
        }

        [Fact]
        public void LeaderboardSortCommand_DuringRefreshCooldown_RemainsExecutable()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            LeaderboardViewModel viewModel = builder.BuildLeaderboardViewModel(cooldown);

            cooldown.Start();

            Assert.True(viewModel.SortCommand.CanExecute(null));
        }

        [Fact]
        public void ProfileRetryCommand_DuringCooldown_CannotExecute()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            ProfileViewModel viewModel = builder.BuildProfileViewModel(cooldown);

            cooldown.Start();

            Assert.False(viewModel.RetryCommand.CanExecute(null));
        }

        [Fact]
        public void ProfileBackCommand_DuringRefreshCooldown_RemainsExecutable()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            ProfileViewModel viewModel = builder.BuildProfileViewModel(cooldown);

            cooldown.Start();

            Assert.True(viewModel.BackCommand.CanExecute(null));
        }

        [Fact]
        public void ProfileLogoutCommand_DuringRefreshCooldown_RemainsExecutable()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            ProfileViewModel viewModel = builder.BuildProfileViewModel(cooldown);

            cooldown.Start();

            Assert.True(viewModel.LogoutCommand.CanExecute(null));
        }

        [Fact]
        public void ProfileDeactivate_ActiveCooldown_StopsTimer()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            ProfileViewModel viewModel = builder.BuildProfileViewModel(cooldown);
            cooldown.Start();

            viewModel.Deactivate();

            Assert.False(cooldown.IsActive);
        }
    }
}
