using Microsoft.Data.Sqlite;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class LobbyRepositoryFailureTests
    {
        private const string StandardRules = "Standard";
        private const string FastRules = "Fast";
        private const string DatabaseUnavailableMessage = "Simulated lobby database connection failure.";
        private const int DefaultTurnSeconds = 60;
        private const int ShortTurnSeconds = 30;
        private const int InitialLobbyCount = 1;
        private const int NoMatches = 0;
        private const int NoInvitations = 0;
        private const int MissingIdentifier = 999;
        private const int DatabaseUnavailableCode = 14;

        [Fact]
        public void GetActiveLobbyByCode_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.DropLobbiesTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.GetActiveLobbyByCode(setup.LobbyCode));
        }

        [Fact]
        public void CreateLobbyInDatabase_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.DropLobbiesTable();

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds));
        }

        [Fact]
        public void UpdateRules_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.DropLobbiesTable();

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.UpdateRules(setup.LobbyId, FastRules, ShortTurnSeconds));
        }

        [Fact]
        public void CreateMatchInDatabase_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(CreateUnavailableContext);

            Assert.Throws<DataOperationException>(() => repository.CreateMatchInDatabase(setup.LobbyId));
        }

        [Fact]
        public void GetAcceptedFriends_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.DropFriendshipsTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.GetAcceptedFriends(setup.UserId));
        }

        [Fact]
        public void CreateLobbyInvitation_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.DropLobbiesTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateLobbyInvitation(
                setup.LobbyId, setup.UserId, setup.FriendId));
        }

        [Fact]
        public void CreateLobbyInDatabase_SaveFailure_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds));
        }

        [Fact]
        public void CreateLobbyInDatabase_SaveFailure_DoesNotInsertLobby()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds));

            Assert.Equal(InitialLobbyCount, setup.CountLobbies());
        }

        [Fact]
        public void UpdateRules_SaveFailure_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.UpdateRules(setup.LobbyId, FastRules, ShortTurnSeconds));
        }

        [Fact]
        public void UpdateRules_SaveFailure_PreservesStoredVariant()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.UpdateRules(setup.LobbyId, FastRules, ShortTurnSeconds));

            Assert.Equal(StandardRules, setup.ReadLobby(setup.LobbyId).RulesVariant);
        }

        [Fact]
        public void CreateMatchInDatabase_SaveFailure_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateMatchInDatabase(setup.LobbyId));
        }

        [Fact]
        public void CreateMatchInDatabase_SaveFailure_DoesNotInsertMatch()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.CreateMatchInDatabase(setup.LobbyId));

            Assert.Equal(NoMatches, setup.CountMatches());
        }

        [Fact]
        public void CreateLobbyInvitation_SaveFailure_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateLobbyInvitation(
                setup.LobbyId, setup.UserId, setup.FriendId));
        }

        [Fact]
        public void CreateLobbyInvitation_SaveFailure_DoesNotInsertInvitation()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId));

            Assert.Equal(NoInvitations, setup.CountInvitations());
        }

        [Fact]
        public void CreateMatchInDatabase_UnknownLobby_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateMatchInDatabase(MissingIdentifier));
        }

        [Fact]
        public void CreateMatchInDatabase_UnknownLobby_DoesNotInsertMatch()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Record.Exception(() => setup.Repository.CreateMatchInDatabase(MissingIdentifier));

            Assert.Equal(NoMatches, setup.CountMatches());
        }

        [Fact]
        public void CreateLobbyInvitation_UnknownLobby_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateLobbyInvitation(
                MissingIdentifier, setup.UserId, setup.FriendId));
        }

        [Fact]
        public void CreateLobbyInvitation_UnknownSender_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateLobbyInvitation(
                setup.LobbyId, MissingIdentifier, setup.FriendId));
        }

        [Fact]
        public void CreateLobbyInvitation_UnknownRecipient_ThrowsDataOperationException()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateLobbyInvitation(
                setup.LobbyId, setup.UserId, MissingIdentifier));
        }

        [Fact]
        public void CreateLobbyInvitation_UnknownRecipient_DoesNotInsertInvitation()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Record.Exception(() => setup.Repository.CreateLobbyInvitation(
                setup.LobbyId, setup.UserId, MissingIdentifier));

            Assert.Equal(NoInvitations, setup.CountInvitations());
        }

        private static RiskGameContext CreateUnavailableContext()
        {
            throw new SqliteException(DatabaseUnavailableMessage, DatabaseUnavailableCode);
        }
    }
}
