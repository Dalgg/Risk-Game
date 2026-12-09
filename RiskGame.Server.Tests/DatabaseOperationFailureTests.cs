using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Contracts.Scoreboard;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class DatabaseOperationFailureTests
    {
        private const int UserId = 41;
        private const int OtherUserId = 43;
        private const int LobbyId = 18;
        private const int RequestId = 17;
        private const int TurnSeconds = 60;
        private const int RequiredReporters = 3;
        private const int SuspensionHours = 24;
        private const int ScoreLimit = 20;
        private const int NoStoredUsers = 0;
        private const string Username = "operation.player";
        private const string Email = "operation.player@example.com";
        private const string Nickname = "Operation Player";
        private const string Password = "OperationPassword1!";
        private const string NewPassword = "DifferentPassword2@";
        private const string PasswordHash = "operation-test-password-hash";
        private const string LobbyCode = "OPTEST";
        private const string StandardRules = "Standard";
        private const string AvatarReference = ProfileCustomizationRules.DefaultAvatarReference;
        private const string ConnectionString = "Data Source=:memory:";

        [Fact]
        public void AuthenticateUser_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            AuthRepositoryService repository = new AuthRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.AuthenticateUser(Username, Password));
        }

        [Fact]
        public void FindUserByEmail_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            AuthRepositoryService repository = new AuthRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.FindUserByEmail(Email));
        }

        [Fact]
        public void UpdatePasswordHash_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            AuthRepositoryService repository = new AuthRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.UpdatePasswordHash(UserId, PasswordHash));
        }

        [Fact]
        public void ValidateRegistration_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            AuthRepositoryService repository = new AuthRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.ValidateRegistration(Email, Username, Password));
        }

        [Fact]
        public void CreateVerifiedUser_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            AuthRepositoryService repository = new AuthRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.CreateVerifiedUser(CreateVerifiedUser()));
        }

        [Fact]
        public void GetActiveLobbyByCode_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.GetActiveLobbyByCode(LobbyCode));
        }

        [Fact]
        public void CreateLobbyInDatabase_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.CreateLobbyInDatabase(StandardRules, TurnSeconds));
        }

        [Fact]
        public void UpdateRules_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.UpdateRules(LobbyId, StandardRules, TurnSeconds));
        }

        [Fact]
        public void CreateMatchInDatabase_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.CreateMatchInDatabase(LobbyId));
        }

        [Fact]
        public void GetAcceptedFriends_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.GetAcceptedFriends(UserId));
        }

        [Fact]
        public void CreateLobbyInvitation_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.CreateLobbyInvitation(LobbyId, UserId, OtherUserId));
        }

        [Fact]
        public void GetPendingRequests_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            FriendRepositoryService repository = new FriendRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.GetPendingRequests(UserId));
        }

        [Fact]
        public void RespondToRequest_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            FriendRepositoryService repository = new FriendRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.RespondToRequest(UserId, RequestId, true));
        }

        [Fact]
        public void SendFriendRequest_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            FriendRepositoryService repository = new FriendRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.SendFriendRequest(UserId, Username));
        }

        [Fact]
        public void GetPendingInvitations_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            InvitationRepositoryService repository = new InvitationRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.GetPendingInvitations(UserId));
        }

        [Fact]
        public void GetPendingInvitation_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            InvitationRepositoryService repository = new InvitationRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.GetPendingInvitation(UserId, RequestId));
        }

        [Fact]
        public void CompleteInvitation_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            InvitationRepositoryService repository = new InvitationRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.CompleteInvitation(UserId, RequestId, true));
        }

        [Fact]
        public void GetProfile_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            ProfileRepositoryService repository = new ProfileRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.GetProfile(UserId));
        }

        [Fact]
        public void UpdateNickname_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            ProfileRepositoryService repository = new ProfileRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.UpdateNickname(UserId, Nickname));
        }

        [Fact]
        public void UpdateAvatar_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            ProfileRepositoryService repository = new ProfileRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.UpdateAvatar(UserId, AvatarReference));
        }

        [Fact]
        public void UpdatePassword_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            ProfileRepositoryService repository = new ProfileRepositoryService(setup.CreateContext);

            Assert.Throws<DataOperationException>(() => repository.UpdatePassword(UserId, Password, NewPassword));
        }

        [Fact]
        public void GetScores_InvalidDatabaseOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            ScoreboardRepositoryService repository = new ScoreboardRepositoryService(setup.CreateContext);
            ScoreboardFilter filter = new ScoreboardFilter(new ScoreQuery { TopLimit = ScoreLimit }, UserId);

            Assert.Throws<DataOperationException>(() => repository.GetScores(filter));
        }

        [Fact]
        public void SaveCompletedMatch_InvalidTransactionOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            MatchResultsRepositoryService repository = new MatchResultsRepositoryService(setup.CreateContext);
            ActiveMatch match = new CompletedMatchBuilder().Build();

            Assert.Throws<DataOperationException>(() => repository.SaveCompletedMatch(match));
        }

        [Fact]
        public void RecordReport_InvalidTransactionOperation_ThrowsDataOperationException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            PlayerReportRepositoryService repository = new PlayerReportRepositoryService(setup.CreateContext);
            PlayerReportSubmission submission = CreateReportSubmission();

            Assert.Throws<DataOperationException>(() => repository.RecordReport(submission));
        }

        [Fact]
        public void CreateLobbyInDatabase_InvalidDatabaseOperation_PreservesOriginalException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            LobbyRepositoryService repository = new LobbyRepositoryService(setup.CreateContext);
            DataOperationException failure = (DataOperationException)Record.Exception(() =>
                repository.CreateLobbyInDatabase(StandardRules, TurnSeconds))!;

            Assert.Same(setup.Failure, failure.InnerException);
        }

        [Fact]
        public void SaveCompletedMatch_InvalidTransactionOperation_PreservesOriginalException()
        {
            DatabaseOperationFailureBuilder setup = new DatabaseOperationFailureBuilder();
            MatchResultsRepositoryService repository = new MatchResultsRepositoryService(setup.CreateContext);
            ActiveMatch match = new CompletedMatchBuilder().Build();
            DataOperationException failure = (DataOperationException)Record.Exception(() =>
                repository.SaveCompletedMatch(match))!;

            Assert.Same(setup.Failure, failure.InnerException);
        }

        [Fact]
        public void CreateVerifiedUser_InvalidSaveOperation_ThrowsDataOperationException()
        {
            using SqliteConnection connection = new SqliteConnection(ConnectionString);
            connection.Open();
            DbContextOptions<RiskGameContext> options = CreateSchema(connection);
            AuthRepositoryService repository = new AuthRepositoryService(() => new FailingWriteContext(options));

            Assert.Throws<DataOperationException>(() => repository.CreateVerifiedUser(CreateVerifiedUser()));
        }

        [Fact]
        public void CreateVerifiedUser_InvalidSaveOperation_DoesNotInsertUser()
        {
            using SqliteConnection connection = new SqliteConnection(ConnectionString);
            connection.Open();
            DbContextOptions<RiskGameContext> options = CreateSchema(connection);
            AuthRepositoryService repository = new AuthRepositoryService(() => new FailingWriteContext(options));
            Record.Exception(() => repository.CreateVerifiedUser(CreateVerifiedUser()));
            using RiskGameContext databaseContext = new RiskGameContext(options);

            Assert.Equal(NoStoredUsers, databaseContext.Users.Count());
        }

        private static DbContextOptions<RiskGameContext> CreateSchema(SqliteConnection connection)
        {
            DbContextOptions<RiskGameContext> options = new DbContextOptionsBuilder<RiskGameContext>()
                .UseSqlite(connection).Options;
            using RiskGameContext databaseContext = new RiskGameContext(options);
            databaseContext.Database.EnsureCreated();
            return options;
        }

        private static User CreateVerifiedUser()
        {
            return new User
            {
                Username = Username,
                Email = Email,
                Nickname = Nickname,
                PasswordHash = PasswordHash,
                RegistrationDate = DateTime.UnixEpoch
            };
        }

        private static PlayerReportSubmission CreateReportSubmission()
        {
            return new PlayerReportSubmission
            {
                ReporterId = UserId,
                ReportedId = OtherUserId,
                LobbyId = LobbyId,
                ReportDateUtc = DateTime.UnixEpoch,
                BannedUntilUtc = DateTime.UnixEpoch.AddHours(SuspensionHours),
                RequiredDistinctReporters = RequiredReporters
            };
        }

        private sealed class FailingWriteContext : RiskGameContext
        {
            private const string FailureMessage = "Simulated invalid database write operation.";

            public FailingWriteContext(DbContextOptions<RiskGameContext> options) : base(options)
            {
            }

            public override int SaveChanges()
            {
                throw new InvalidOperationException(FailureMessage);
            }
        }
    }
}
