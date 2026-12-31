using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using RiskGame.Models;
using RiskGame.Server.Services;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class LobbyCodeCollisionBuilder : DbCommandInterceptor, IDisposable
    {
        private const string ConnectionString = "Data Source=:memory:;Foreign Keys=True";
        private const string ExistsQueryPrefix = "SELECT EXISTS";
        private const string CollisionColumnName = "CodeExists";
        private const string SeededLobbyCode = "SEEDAA";
        private const string StandardRules = "Standard";
        private const string SenderUsername = "collision.sender";
        private const string RecipientUsername = "collision.recipient";
        private const string EmailSuffix = "@example.com";
        private const string PasswordHash = "collision-test-password-hash";
        private const int DefaultTurnSeconds = 60;
        private readonly SqliteConnection connection = new SqliteConnection(ConnectionString);
        private readonly DbContextOptions<RiskGameContext> options;
        private readonly int collisionCount;

        public LobbyCodeCollisionBuilder(int collisionCount)
        {
            this.collisionCount = collisionCount;
            connection.Open();
            DbContextOptions<RiskGameContext> schemaOptions = new DbContextOptionsBuilder<RiskGameContext>()
                .UseSqlite(connection).Options;
            using RiskGameContext databaseContext = new RiskGameContext(schemaOptions);
            databaseContext.Database.EnsureCreated();
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(connection)
                .AddInterceptors(this).Options;
            Repository = new LobbyRepositoryService(CreateContext);
        }

        public LobbyRepositoryService Repository { get; }

        public int CodeChecks { get; private set; }

        public int LobbyId { get; private set; }

        public int SenderUserId { get; private set; }

        public int RecipientUserId { get; private set; }

        private RiskGameContext CreateContext()
        {
            return new RiskGameContext(options);
        }

        public void SeedInvitationParticipants()
        {
            using RiskGameContext databaseContext = CreateContext();
            User sender = BuildUser(SenderUsername);
            User recipient = BuildUser(RecipientUsername);
            Lobby lobby = new Lobby
            {
                LobbyCode = SeededLobbyCode,
                RulesVariant = StandardRules,
                TurnDuration = DefaultTurnSeconds,
                CreationDate = DateTime.UnixEpoch
            };
            databaseContext.Users.AddRange(sender, recipient);
            databaseContext.Lobbies.Add(lobby);
            databaseContext.SaveChanges();
            LobbyId = lobby.IdLobby;
            SenderUserId = sender.IdUser;
            RecipientUserId = recipient.IdUser;
        }

        private static User BuildUser(string username)
        {
            return new User
            {
                Username = username,
                Email = username + EmailSuffix,
                Nickname = username,
                PasswordHash = PasswordHash,
                RegistrationDate = DateTime.UnixEpoch
            };
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            InterceptionResult<DbDataReader> commandResult = result;
            if (command.CommandText.StartsWith(ExistsQueryPrefix, StringComparison.OrdinalIgnoreCase))
            {
                CodeChecks++;
                DataTable collisionResult = new DataTable();
                collisionResult.Columns.Add(CollisionColumnName, typeof(bool));
                collisionResult.Rows.Add(CodeChecks <= collisionCount);
                commandResult = InterceptionResult<DbDataReader>.SuppressWithResult(
                    collisionResult.CreateDataReader());
            }
            return commandResult;
        }

        public int CountLobbies()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.Lobbies.Count();
        }

        public int CountInvitations()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.LobbyInvitations.Count();
        }

        public void Dispose()
        {
            connection.Dispose();
        }
    }
}
