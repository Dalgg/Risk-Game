using RiskGame.Exceptions;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class LobbyRepositoryCodeTests
    {
        private const string StandardRules = "Standard";
        private const int DefaultTurnSeconds = 60;
        private const int OneCollision = 1;
        private const int ExpectedCodeChecksAfterCollision = 2;
        private const int MaximumCodeChecks = 10;
        private const int OneStoredLobby = 1;
        private const int OneStoredInvitation = 1;
        private const int NoStoredRecords = 0;

        [Fact]
        public void CreateLobbyInDatabase_FirstCodeExists_PersistsLobbyAfterRetry()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(OneCollision);

            setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.Equal(OneStoredLobby, setup.CountLobbies());
        }

        [Fact]
        public void CreateLobbyInDatabase_FirstCodeExists_ChecksAnotherCode()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(OneCollision);

            setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.Equal(ExpectedCodeChecksAfterCollision, setup.CodeChecks);
        }

        [Fact]
        public void CreateLobbyInDatabase_AllCodesExist_ThrowsDataOperationException()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(MaximumCodeChecks);

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds));
        }

        [Fact]
        public void CreateLobbyInDatabase_AllCodesExist_StopsAtMaximumAttempts()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(MaximumCodeChecks);

            Record.Exception(() => setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds));

            Assert.Equal(MaximumCodeChecks, setup.CodeChecks);
        }

        [Fact]
        public void CreateLobbyInDatabase_AllCodesExist_DoesNotInsertLobby()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(MaximumCodeChecks);

            Record.Exception(() => setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds));

            Assert.Equal(NoStoredRecords, setup.CountLobbies());
        }

        [Fact]
        public void CreateLobbyInvitation_AllCodesExist_ThrowsDataOperationException()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(MaximumCodeChecks);
            setup.SeedInvitationParticipants();

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.SenderUserId, setup.RecipientUserId));
        }

        [Fact]
        public void CreateLobbyInvitation_AllCodesExist_DoesNotInsertInvitation()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(MaximumCodeChecks);
            setup.SeedInvitationParticipants();

            Record.Exception(() => setup.Repository.CreateLobbyInvitation(
                setup.LobbyId, setup.SenderUserId, setup.RecipientUserId));

            Assert.Equal(NoStoredRecords, setup.CountInvitations());
        }

        [Fact]
        public void CreateLobbyInvitation_FirstCodeExists_PersistsInvitationAfterRetry()
        {
            using LobbyCodeCollisionBuilder setup = new LobbyCodeCollisionBuilder(OneCollision);
            setup.SeedInvitationParticipants();

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.SenderUserId, setup.RecipientUserId);

            Assert.Equal(OneStoredInvitation, setup.CountInvitations());
        }
    }
}
