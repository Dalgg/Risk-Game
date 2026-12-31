using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Models;
using RiskGame.Server.Services;
using RiskGame.Services;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class ProfileRepositoryFailureBuilder : IDisposable
    {
        public const int UserId = 41;
        public const string CurrentPassword = "ProfilePassword1!";
        public const string OriginalNickname = "Profile Player";
        private const string ConnectionString = "Data Source=:memory:";
        private const string Username = "profile.failure";
        private const string Email = "profile.failure@example.com";
        private const string DropUsersTableSql = "DROP TABLE [User]";
        private static readonly string OriginalPasswordHash = PasswordHasher.Hash(CurrentPassword);
        private readonly SqliteConnection connection = new SqliteConnection(ConnectionString);
        private readonly DbContextOptions<RiskGameContext> options;

        public ProfileRepositoryFailureBuilder()
        {
            connection.Open();
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(connection).Options;
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.EnsureCreated();
            databaseContext.Users.Add(new User
            {
                IdUser = UserId,
                Username = Username,
                Email = Email,
                Nickname = OriginalNickname,
                PasswordHash = OriginalPasswordHash,
                AvatarReference = ProfileCustomizationRules.DefaultAvatarReference,
                RegistrationDate = DateTime.UnixEpoch
            });
            databaseContext.SaveChanges();
            Repository = new ProfileRepositoryService(CreateContext);
        }

        public ProfileRepositoryService Repository { get; }

        public bool FailWrites { get; set; }

        private RiskGameContext CreateContext()
        {
            return new ProfileFailureContext(options, FailWrites);
        }

        public User ReadUser()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.Users.AsNoTracking().Single(user => user.IdUser == UserId);
        }

        public void DropUsersTable()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(DropUsersTableSql);
        }

        public void Dispose()
        {
            connection.Dispose();
        }

        private sealed class ProfileFailureContext : RiskGameContext
        {
            private const string FailureMessage = "Simulated profile persistence failure.";
            private readonly bool failWrites;

            public ProfileFailureContext(DbContextOptions<RiskGameContext> options, bool failWrites) : base(options)
            {
                this.failWrites = failWrites;
            }

            public override int SaveChanges()
            {
                if (failWrites)
                {
                    throw new DbUpdateException(FailureMessage);
                }
                return base.SaveChanges();
            }
        }
    }
}
