using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class LobbyRepositoryBuilder : IDisposable
    {
        private const string ConnectionString = "Data Source=:memory:;Foreign Keys=True";
        private const string SeededLobbyCode = "TESTAA";
        private const string StandardRules = "Standard";
        private const string AcceptedStatus = "accepted";
        private const string HostUsername = "lobby.host";
        private const string FriendUsername = "lobby.friend";
        private const string OtherUsername = "lobby.other";
        private const string EmailSuffix = "@example.com";
        private const string TestPasswordHash = "lobby-test-hash";
        private const string DropLobbiesSql = "DROP TABLE [Lobby]";
        private const string DropFriendshipsSql = "DROP TABLE [Friendship]";
        private const int DefaultTurnSeconds = 60;
        private readonly SqliteConnection connection = new SqliteConnection(ConnectionString);
        private readonly DbContextOptions<RiskGameContext> options;

        public LobbyRepositoryBuilder()
        {
            connection.Open();
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(connection).Options;
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.EnsureCreated();
            User host = BuildUser(HostUsername);
            User friend = BuildUser(FriendUsername);
            User otherUser = BuildUser(OtherUsername);
            Lobby lobby = BuildLobby(SeededLobbyCode);
            databaseContext.Users.AddRange(host, friend, otherUser);
            databaseContext.Lobbies.Add(lobby);
            databaseContext.SaveChanges();
            UserId = host.IdUser;
            FriendId = friend.IdUser;
            OtherUserId = otherUser.IdUser;
            LobbyId = lobby.IdLobby;
            Repository = new LobbyRepositoryService(CreateContext);
        }

        public LobbyRepositoryService Repository { get; }

        public int LobbyId { get; }

        public int UserId { get; }

        public int FriendId { get; }

        public int OtherUserId { get; }

        public string LobbyCode => SeededLobbyCode;

        public bool FailWrites { get; set; }

        private RiskGameContext CreateContext()
        {
            return new LobbyRepositoryContext(options, FailWrites);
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

        private static Lobby BuildLobby(string lobbyCode)
        {
            return new Lobby
            {
                LobbyCode = lobbyCode,
                RulesVariant = StandardRules,
                TurnDuration = DefaultTurnSeconds,
                CreationDate = DateTime.UnixEpoch
            };
        }

        public Lobby ReadLobby(int lobbyId)
        {
            using RiskGameContext databaseContext = CreateContext();
            Lobby? lobby = databaseContext.Lobbies.AsNoTracking().SingleOrDefault(room => room.IdLobby == lobbyId);
            if (lobby == null)
            {
                throw new LobbyNotFoundException("The test lobby was not found.");
            }
            return lobby;
        }

        public Match ReadMatch(int matchId)
        {
            using RiskGameContext databaseContext = CreateContext();
            Match? match = databaseContext.Matches.AsNoTracking().SingleOrDefault(game => game.IdMatch == matchId);
            if (match == null)
            {
                throw new MatchNotFoundException("The test match was not found.");
            }
            return match;
        }

        public LobbyInvitation ReadInvitation()
        {
            using RiskGameContext databaseContext = CreateContext();
            LobbyInvitation? invitation = databaseContext.LobbyInvitations.AsNoTracking().SingleOrDefault();
            if (invitation == null)
            {
                throw new InvitationUnavailableException("The test invitation was not found.");
            }
            return invitation;
        }

        public int CountLobbies()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.Lobbies.Count();
        }

        public int CountMatches()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.Matches.Count();
        }

        public int CountInvitations()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.LobbyInvitations.Count();
        }

        public void CloseLobby()
        {
            using RiskGameContext databaseContext = CreateContext();
            Lobby lobby = databaseContext.Lobbies.Single(room => room.IdLobby == LobbyId);
            lobby.ClosureDate = DateTime.UnixEpoch;
            databaseContext.SaveChanges();
        }

        public int AddLobby(string lobbyCode, bool isClosed)
        {
            using RiskGameContext databaseContext = CreateContext();
            Lobby lobby = BuildLobby(lobbyCode);
            if (isClosed)
            {
                lobby.ClosureDate = DateTime.UnixEpoch;
            }
            databaseContext.Lobbies.Add(lobby);
            databaseContext.SaveChanges();
            return lobby.IdLobby;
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

        public void DropLobbiesTable()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(DropLobbiesSql);
        }

        public void DropFriendshipsTable()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(DropFriendshipsSql);
        }

        public void Dispose()
        {
            connection.Dispose();
        }

        private sealed class LobbyRepositoryContext : RiskGameContext
        {
            private const string PersistenceFailureMessage = "Simulated lobby persistence failure.";
            private readonly bool failWrites;

            public LobbyRepositoryContext(DbContextOptions<RiskGameContext> options, bool failWrites) : base(options)
            {
                this.failWrites = failWrites;
            }

            public override int SaveChanges()
            {
                if (failWrites)
                {
                    throw new DbUpdateException(PersistenceFailureMessage);
                }
                return base.SaveChanges();
            }
        }
    }
}
