using System;
using System.Globalization;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class SocialRepositoryBuilder : IDisposable
    {
        private const string ConnectionString = "Data Source=:memory:;Foreign Keys=True";
        private const string SenderAccountName = "social.sender";
        private const string RecipientAccountName = "social.recipient";
        private const string OtherAccountName = "social.other";
        private const string NicknamePrefix = "Nickname ";
        private const string EmailSuffix = "@example.com";
        private const string PasswordHash = "social-test-hash";
        private const string LobbyCodeValue = "SOCIAL";
        private const string StandardRules = "Standard";
        private const string AcceptedStatus = "accepted";
        private const string InvitationCodePrefix = "SOCIAL";
        private const string DropFriendshipsSql = "DROP TABLE [Friendship]";
        private const string DropInvitationsSql = "DROP TABLE [LobbyInvitation]";
        private const string BlockFriendshipUpdatesSql =
            "CREATE TRIGGER fail_friend_update BEFORE UPDATE ON [Friendship] "
            + "BEGIN SELECT RAISE(ABORT, 'Simulated friendship update failure.'); END;";
        private const string BlockInvitationUpdatesSql =
            "CREATE TRIGGER fail_invitation_update BEFORE UPDATE ON [LobbyInvitation] "
            + "BEGIN SELECT RAISE(ABORT, 'Simulated invitation update failure.'); END;";
        private const string BlockInvitationDeletesSql =
            "CREATE TRIGGER fail_invitation_delete BEFORE DELETE ON [LobbyInvitation] "
            + "BEGIN SELECT RAISE(ABORT, 'Simulated invitation delete failure.'); END;";
        private const int TurnSeconds = 60;
        private const int FutureDays = 1;
        private readonly SqliteConnection connection = new SqliteConnection(ConnectionString);
        private readonly DbContextOptions<RiskGameContext> options;

        public SocialRepositoryBuilder()
        {
            connection.Open();
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(connection).Options;
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.EnsureCreated();
            User sender = BuildUser(SenderAccountName);
            User recipient = BuildUser(RecipientAccountName);
            User other = BuildUser(OtherAccountName);
            Lobby lobby = new Lobby
            {
                LobbyCode = LobbyCodeValue,
                RulesVariant = StandardRules,
                TurnDuration = TurnSeconds,
                CreationDate = DateTime.UnixEpoch
            };
            databaseContext.Users.AddRange(sender, recipient, other);
            databaseContext.Lobbies.Add(lobby);
            databaseContext.SaveChanges();
            SenderId = sender.IdUser;
            RecipientId = recipient.IdUser;
            OtherUserId = other.IdUser;
            LobbyId = lobby.IdLobby;
            FriendRepository = new FriendRepositoryService(CreateContext);
            InvitationRepository = new InvitationRepositoryService(CreateContext);
        }

        public FriendRepositoryService FriendRepository { get; }

        public InvitationRepositoryService InvitationRepository { get; }

        public int SenderId { get; }

        public int RecipientId { get; }

        public int OtherUserId { get; }

        public int LobbyId { get; }

        public string SenderUsername => SenderAccountName;

        public string RecipientUsername => RecipientAccountName;

        public string OtherUsername => OtherAccountName;

        public string LobbyCode => LobbyCodeValue;

        public bool FailWrites { get; set; }

        private RiskGameContext CreateContext()
        {
            return new SocialRepositoryContext(options, FailWrites);
        }

        private static User BuildUser(string username)
        {
            return new User
            {
                Username = username,
                Nickname = NicknamePrefix + username,
                Email = username + EmailSuffix,
                PasswordHash = PasswordHash,
                RegistrationDate = DateTime.UnixEpoch
            };
        }

        public Friendship BuildFriendship(int senderId, int recipientId, string status)
        {
            Friendship friendship = new Friendship
            {
                IdUser1 = senderId,
                IdUser2 = recipientId,
                Status = status,
                RequestDate = DateTime.UnixEpoch
            };
            if (status == AcceptedStatus)
            {
                friendship.AcceptanceDate = DateTime.UnixEpoch;
            }
            return friendship;
        }

        public int SeedFriendship(Friendship friendship)
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Friendships.Add(friendship);
            databaseContext.SaveChanges();
            return friendship.IdFriendship;
        }

        public Friendship ReadFriendship(int requestId)
        {
            using RiskGameContext databaseContext = CreateContext();
            Friendship? friendship = databaseContext.Friendships.AsNoTracking()
                .SingleOrDefault(request => request.IdFriendship == requestId);
            if (friendship == null)
            {
                throw new FriendRequestRejectedException("The test friendship was not found.");
            }
            return friendship;
        }

        public int CountFriendships()
        {
            using RiskGameContext databaseContext = CreateContext();
            return databaseContext.Friendships.Count();
        }

        public LobbyInvitation BuildInvitation(int senderId, int recipientId, string status)
        {
            using RiskGameContext databaseContext = CreateContext();
            string codeSuffix = databaseContext.LobbyInvitations.Count().ToString(CultureInfo.InvariantCulture);
            return new LobbyInvitation
            {
                IdLobby = LobbyId,
                IdSender = senderId,
                IdRecipient = recipientId,
                Status = status,
                InvitationCode = InvitationCodePrefix + codeSuffix,
                SentDate = DateTime.UnixEpoch,
                ExpirationDate = DateTime.UtcNow.AddDays(FutureDays)
            };
        }

        public int SeedInvitation(LobbyInvitation invitation)
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.LobbyInvitations.Add(invitation);
            databaseContext.SaveChanges();
            return invitation.IdInvitation;
        }

        public LobbyInvitation ReadInvitation(int invitationId)
        {
            using RiskGameContext databaseContext = CreateContext();
            LobbyInvitation? invitation = databaseContext.LobbyInvitations.AsNoTracking()
                .SingleOrDefault(candidate => candidate.IdInvitation == invitationId);
            if (invitation == null)
            {
                throw new InvitationUnavailableException("The test invitation was not found.");
            }
            return invitation;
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

        public void DropFriendshipsTable()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(DropFriendshipsSql);
        }

        public void DropInvitationsTable()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(DropInvitationsSql);
        }

        public void BlockFriendshipUpdates()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(BlockFriendshipUpdatesSql);
        }

        public void BlockInvitationChanges()
        {
            using RiskGameContext databaseContext = CreateContext();
            databaseContext.Database.ExecuteSqlRaw(BlockInvitationUpdatesSql);
            databaseContext.Database.ExecuteSqlRaw(BlockInvitationDeletesSql);
        }

        public void Dispose()
        {
            connection.Dispose();
        }

        private sealed class SocialRepositoryContext : RiskGameContext
        {
            private const string FailureMessage = "Simulated social persistence failure.";
            private readonly bool failWrites;

            public SocialRepositoryContext(DbContextOptions<RiskGameContext> options, bool failWrites) : base(options)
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
