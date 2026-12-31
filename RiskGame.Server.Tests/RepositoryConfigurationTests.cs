using System;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    [Collection(nameof(DatabaseConfigurationCollection))]
    public sealed class RepositoryConfigurationTests
    {
        private const string UserEmail = "configuration.player@example.com";
        private const string LobbyCode = "CONFIG";
        private const int UserId = 1;

        [Fact]
        public void FindUserByEmail_DefaultRepositoryWithInvalidConnectionString_ThrowsArgumentException()
        {
            using InvalidDatabaseConfigurationBuilder setup = new InvalidDatabaseConfigurationBuilder();
            AuthRepositoryService repository = new AuthRepositoryService();

            Assert.Throws<ArgumentException>(() => repository.FindUserByEmail(UserEmail));
        }

        [Fact]
        public void GetPendingRequests_DefaultRepositoryWithInvalidConnectionString_ThrowsArgumentException()
        {
            using InvalidDatabaseConfigurationBuilder setup = new InvalidDatabaseConfigurationBuilder();
            FriendRepositoryService repository = new FriendRepositoryService();

            Assert.Throws<ArgumentException>(() => repository.GetPendingRequests(UserId));
        }

        [Fact]
        public void GetPendingInvitations_DefaultRepositoryWithInvalidConnectionString_ThrowsArgumentException()
        {
            using InvalidDatabaseConfigurationBuilder setup = new InvalidDatabaseConfigurationBuilder();
            InvitationRepositoryService repository = new InvitationRepositoryService();

            Assert.Throws<ArgumentException>(() => repository.GetPendingInvitations(UserId));
        }

        [Fact]
        public void GetActiveLobbyByCode_DefaultRepositoryWithInvalidConnectionString_ThrowsArgumentException()
        {
            using InvalidDatabaseConfigurationBuilder setup = new InvalidDatabaseConfigurationBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService();

            Assert.Throws<ArgumentException>(() => repository.GetActiveLobbyByCode(LobbyCode));
        }

        [Fact]
        public void GetProfile_DefaultRepositoryWithInvalidConnectionString_ThrowsArgumentException()
        {
            using InvalidDatabaseConfigurationBuilder setup = new InvalidDatabaseConfigurationBuilder();
            ProfileRepositoryService repository = new ProfileRepositoryService();

            Assert.Throws<ArgumentException>(() => repository.GetProfile(UserId));
        }
    }
}
