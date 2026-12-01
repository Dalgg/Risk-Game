using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;
using RiskGame.Services;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class AuthRepositoryBuilder : IDisposable
    {
        private const string ConnectionString = "Data Source=:memory:";
        private const string ExistingUsername = "auth.existing";
        private const string ExistingEmail = "auth.existing@example.com";
        private const string ExistingNickname = "Existing Player";
        private const string CurrentPassword = "AuthPassword1!";
        private const string UpdatedPassword = "ChangedPassword2@";
        private const string NewUsername = "auth.verified";
        private const string NewEmail = "auth.verified@example.com";
        private const string NewNickname = "Verified Player";
        private const string LegacySalt = "AuthTestSalt12345";
        private const string HashAlgorithmPrefix = "PBKDF2-SHA256";
        private const string HashDelimiter = "$";
        private const string DropUsersTableSql = "DROP TABLE [User]";
        private const int LegacyIterations = 1000;
        private const int HashSize = 32;
        private static readonly string CurrentPasswordHash = PasswordHasher.Hash(CurrentPassword);
        private readonly SqliteConnection connection = new SqliteConnection(ConnectionString);
        private readonly DbContextOptions<RiskGameContext> options;

        public AuthRepositoryBuilder()
        {
            connection.Open();
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(connection).Options;
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.EnsureCreated();
            User existingUser = new User
            {
                Username = ExistingUsername,
                Email = ExistingEmail,
                Nickname = ExistingNickname,
                PasswordHash = CurrentPasswordHash,
                AvatarReference = ProfileCustomizationRules.DefaultAvatarReference,
                RegistrationDate = DateTime.UnixEpoch
            };
            databaseContext.Users.Add(existingUser);
            databaseContext.SaveChanges();
            UserId = existingUser.IdUser;
            Repository = new AuthRepositoryService(CreateContext);
        }

        public AuthRepositoryService Repository { get; }

        public int UserId { get; }

        public string Username => ExistingUsername;

        public string Email => ExistingEmail;

        public string Password => CurrentPassword;

        public string ReplacementPassword => UpdatedPassword;

        public bool FailWrites { get; set; }

        private RiskGameContext CreateContext()
        {
            return new AuthRepositoryContext(options, FailWrites);
        }

        public User BuildVerifiedUser()
        {
            return new User
            {
                Username = NewUsername,
                Email = NewEmail,
                Nickname = NewNickname,
                PasswordHash = CurrentPasswordHash,
                AvatarReference = ProfileCustomizationRules.DefaultAvatarReference,
                RegistrationDate = DateTime.UnixEpoch
            };
        }

        public User ReadUser(int userId)
        {
            using RiskGameContext databaseContext = CreateContext();
            User? user = databaseContext.Users.AsNoTracking().SingleOrDefault(account => account.IdUser == userId);
            if (user == null)
            {
                throw new ProfileNotFoundException("The test account was not found.");
            }
            return user;
        }

        public int CountUsers()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.Users.Count();
        }

        public void SetStoredHash(string passwordHash)
        {
            using RiskGameContext databaseContext = CreateContext();
            User user = databaseContext.Users.Single(account => account.IdUser == UserId);
            user.PasswordHash = passwordHash;
            databaseContext.SaveChanges();
        }

        public string UseLegacyHash(bool usePbkdf2)
        {
            string legacyHash = CurrentPassword;
            if (usePbkdf2)
            {
                byte[] salt = Encoding.UTF8.GetBytes(LegacySalt);
                byte[] derivedHash = Rfc2898DeriveBytes.Pbkdf2(CurrentPassword, salt,
                    LegacyIterations, HashAlgorithmName.SHA256, HashSize);
                legacyHash = string.Join(HashDelimiter, HashAlgorithmPrefix,
                    LegacyIterations.ToString(CultureInfo.InvariantCulture),
                    Convert.ToBase64String(salt), Convert.ToBase64String(derivedHash));
            }
            SetStoredHash(legacyHash);
            return legacyHash;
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

        private sealed class AuthRepositoryContext : RiskGameContext
        {
            private const string PersistenceFailureMessage = "Simulated authentication persistence failure.";
            private readonly bool failWrites;

            public AuthRepositoryContext(DbContextOptions<RiskGameContext> options, bool failWrites) : base(options)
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
