using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Contracts.Scoreboard;
using RiskGame.Models;
using RiskGame.Server.Services;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class ScoreboardRepositoryBuilder : IDisposable
    {
        private const string ConnectionString = "Data Source=:memory:;Foreign Keys=True";
        private const string RequestingUsername = "score.requester";
        private const string FriendUsername = "score.friend";
        private const string OtherUsername = "score.other";
        private const string EmailSuffix = "@example.com";
        private const string TestPasswordHash = "scoreboard-test-hash";
        private const string LobbyCode = "SCOREA";
        private const string StandardRules = "Standard";
        private const string VictoryEndReason = "Victory";
        private const string AcceptedStatus = "accepted";
        private const string DropResultsSql = "DROP TABLE [MatchResult]";
        private const int DefaultTurnSeconds = 60;
        private const int DefaultTopLimit = 20;
        private const int MatchDurationMinutes = 10;
        private readonly SqliteConnection connection = new SqliteConnection(ConnectionString);
        private readonly DbContextOptions<RiskGameContext> options;
        private readonly int lobbyId;

        public ScoreboardRepositoryBuilder()
        {
            connection.Open();
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(connection).Options;
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.EnsureCreated();
            User requestingUser = BuildUser(RequestingUsername);
            User friend = BuildUser(FriendUsername);
            User otherUser = BuildUser(OtherUsername);
            Lobby lobby = new Lobby
            {
                LobbyCode = LobbyCode,
                RulesVariant = StandardRules,
                TurnDuration = DefaultTurnSeconds,
                CreationDate = DateTime.UnixEpoch
            };
            databaseContext.Users.AddRange(requestingUser, friend, otherUser);
            databaseContext.Lobbies.Add(lobby);
            databaseContext.SaveChanges();
            UserId = requestingUser.IdUser;
            FriendId = friend.IdUser;
            OtherUserId = otherUser.IdUser;
            lobbyId = lobby.IdLobby;
            Repository = new ScoreboardRepositoryService(CreateContext);
        }

        public ScoreboardRepositoryService Repository { get; }

        public int UserId { get; }

        public int FriendId { get; }

        public int OtherUserId { get; }

        public string Username => RequestingUsername;

        private RiskGameContext CreateContext()
        {
            return new RiskGameContext(options);
        }

        private static User BuildUser(string username)
        {
            return new User
            {
                Username = username,
                Email = username + EmailSuffix,
                Nickname = username,
                PasswordHash = TestPasswordHash,
                RegistrationDate = DateTime.UnixEpoch
            };
        }

        public ScoreboardFilter CreateFilter(bool friendsOnly = false, bool descending = true,
            int topLimit = DefaultTopLimit)
        {
            ScoreQuery query = new ScoreQuery
            {
                FriendsOnly = friendsOnly,
                Descending = descending,
                TopLimit = topLimit
            };
            return new ScoreboardFilter(query, UserId);
        }

        public void AddResult(int userId, int? finalPosition, int? finalScore)
        {
            using RiskGameContext databaseContext = CreateContext();
            Match match = new Match
            {
                IdLobby = lobbyId,
                StartDate = DateTime.UnixEpoch,
                EndDate = DateTime.UnixEpoch.AddMinutes(MatchDurationMinutes),
                EndReason = VictoryEndReason
            };
            MatchResult result = new MatchResult
            {
                IdMatchNavigation = match,
                IdUser = userId,
                FinalPosition = finalPosition,
                FinalScore = finalScore
            };
            databaseContext.Matches.Add(match);
            databaseContext.MatchResults.Add(result);
            databaseContext.SaveChanges();
        }

        public void AddFriendship(int firstUserId, int secondUserId, string status)
        {
            using RiskGameContext databaseContext = CreateContext();
            Friendship friendship = new Friendship
            {
                IdUser1 = firstUserId,
                IdUser2 = secondUserId,
                Status = status,
                RequestDate = DateTime.UnixEpoch
            };
            if (status == AcceptedStatus)
            {
                friendship.AcceptanceDate = DateTime.UnixEpoch;
            }
            databaseContext.Friendships.Add(friendship);
            databaseContext.SaveChanges();
        }

        public void RemoveAllUsers()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Users.ExecuteDelete();
        }

        public void DropResultsTable()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(DropResultsSql);
        }

        public void Dispose()
        {
            connection.Dispose();
        }
    }
}
