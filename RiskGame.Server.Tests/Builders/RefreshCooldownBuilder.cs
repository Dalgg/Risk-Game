extern alias Client;

using System;
using FriendsViewModel = Client::RiskGame.ViewModels.FriendsViewModel;
using InboxViewModel = Client::RiskGame.ViewModels.InboxViewModel;
using LeaderboardNavigationService = Client::RiskGame.Services.LeaderboardNavigationService;
using LeaderboardViewModel = Client::RiskGame.ViewModels.LeaderboardViewModel;
using ProfileViewModel = Client::RiskGame.ViewModels.ProfileViewModel;
using RefreshCooldown = Client::RiskGame.Services.RefreshCooldown;
using SessionUser = Client::RiskGame.Services.SessionUser;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class RefreshCooldownBuilder
    {
        private const int DefaultUserId = 71;
        private const string DefaultUsername = "cooldown.player";
        private const string DefaultNickname = "CooldownPlayer";
        private const string DefaultToken = "cooldown-session-token";
        private readonly CooldownTimeProvider timeProvider = new CooldownTimeProvider();
        private TimeSpan duration = TimeSpan.FromSeconds(RefreshCooldown.DefaultDurationSeconds);

        public CooldownTimeProvider TimeProvider
        {
            get { return timeProvider; }
        }

        public RefreshCooldownBuilder WithDurationSeconds(int seconds)
        {
            duration = TimeSpan.FromSeconds(seconds);
            return this;
        }

        public RefreshCooldown Build()
        {
            return new RefreshCooldown(timeProvider, duration, RunSynchronously);
        }

        public FriendsViewModel BuildFriendsViewModel(RefreshCooldown cooldown)
        {
            return new FriendsViewModel(CreateSessionUser(), cooldown);
        }

        public InboxViewModel BuildInboxViewModel(RefreshCooldown cooldown)
        {
            return new InboxViewModel(CreateSessionUser(), cooldown);
        }

        public LeaderboardViewModel BuildLeaderboardViewModel(RefreshCooldown cooldown)
        {
            return new LeaderboardViewModel(CreateSessionUser(), new LeaderboardNavigationService(), cooldown);
        }

        public ProfileViewModel BuildProfileViewModel(RefreshCooldown cooldown)
        {
            return new ProfileViewModel(CreateSessionUser(), cooldown);
        }

        private static SessionUser CreateSessionUser()
        {
            return new SessionUser(DefaultUserId, DefaultUsername, DefaultNickname)
            {
                SessionToken = DefaultToken
            };
        }

        private static void RunSynchronously(Action action)
        {
            action();
        }
    }
}
