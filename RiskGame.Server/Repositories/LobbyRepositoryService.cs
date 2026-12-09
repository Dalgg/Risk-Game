using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Services;

namespace RiskGame.Server.Services
{
    public class LobbyRepositoryService
    {
        private const string AllowedCodeCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private const int LobbyCodeLength = 6;
        private const int MaxCodeGenerationAttempts = 10;
        private const int MinimumValidIdentifier = 1;
        private const int MinutesForExpiration = 30;
        private const int NoFriends = 0;
        private readonly Func<RiskGameContext> createContext;

        public LobbyRepositoryService() : this(CreateDatabaseContext)
        {
        }

        public LobbyRepositoryService(Func<RiskGameContext> createContext)
        {
            this.createContext = createContext;
        }

        private static RiskGameContext CreateDatabaseContext()
        {
            return new RiskGameContext();
        }

        public virtual Lobby GetActiveLobbyByCode(string lobbyCode)
        {
            if (string.IsNullOrWhiteSpace(lobbyCode))
            {
                throw new LobbyNotFoundException("The requested lobby code does not exist or is closed.");
            }

            string normalizedLobbyCode = lobbyCode.Trim();

            try
            {
                using (RiskGameContext databaseContext = createContext())
                {
                    Lobby? activeLobby = databaseContext.Lobbies
                        .AsNoTracking()
                        .FirstOrDefault(lobbyEntity => lobbyEntity.LobbyCode == normalizedLobbyCode
                            && lobbyEntity.ClosureDate == null);

                    if (activeLobby == null)
                    {
                        throw new LobbyNotFoundException("The requested lobby code does not exist or is closed.");
                    }

                    return activeLobby;
                }
            }
            catch (DbException databaseException)
            {
                throw new DataOperationException("Could not query the lobby from the database.", databaseException);
            }
            catch (InvalidOperationException invalidOperationException)
            {
                JsonLogger.Error(invalidOperationException, "Database operation failed while querying the lobby.");
                throw new DataOperationException("Could not query the lobby from the database.", invalidOperationException);
            }
        }

        public virtual Lobby CreateLobbyInDatabase(string rulesVariantName, int turnDurationSeconds)
        {
            try
            {
                using (RiskGameContext databaseContext = createContext())
                {
                    string generatedCode = GenerateUniqueLobbyCode(databaseContext);
                    Lobby newLobbyEntity = new Lobby
                    {
                        LobbyCode = generatedCode,
                        RulesVariant = rulesVariantName,
                        TurnDuration = turnDurationSeconds,
                        CreationDate = DateTime.UtcNow,
                        ClosureDate = null
                    };

                    databaseContext.Lobbies.Add(newLobbyEntity);
                    databaseContext.SaveChanges();
                    return newLobbyEntity;
                }
            }
            catch (DbUpdateException databaseUpdateException)
            {
                throw new DataOperationException("Could not persist the new lobby in the database.", databaseUpdateException);
            }
            catch (DbException databaseException)
            {
                throw new DataOperationException("Could not connect to the database to create the lobby.", databaseException);
            }
            catch (InvalidOperationException invalidOperationException)
            {
                JsonLogger.Error(invalidOperationException, "Database operation failed while creating the lobby.");
                throw new DataOperationException("Could not create the lobby in the database.", invalidOperationException);
            }
        }

        public virtual void UpdateRules(int lobbyId, string rulesVariantName, int turnDurationSeconds)
        {
            try
            {
                using RiskGameContext databaseContext = createContext();
                Lobby? lobby = databaseContext.Lobbies.FirstOrDefault(
                    candidate => candidate.IdLobby == lobbyId && candidate.ClosureDate == null);
                if (lobby == null)
                {
                    throw new LobbyNotFoundException("The lobby is no longer available.");
                }
                lobby.RulesVariant = rulesVariantName;
                lobby.TurnDuration = turnDurationSeconds;
                databaseContext.SaveChanges();
            }
            catch (DbUpdateException databaseUpdateException)
            {
                throw new DataOperationException("Could not save lobby settings.", databaseUpdateException);
            }
            catch (DbException databaseException)
            {
                throw new DataOperationException("Could not connect to save lobby settings.", databaseException);
            }
            catch (InvalidOperationException invalidOperationException)
            {
                JsonLogger.Error(invalidOperationException, "Database operation failed while saving lobby settings.");
                throw new DataOperationException("Could not save lobby settings.", invalidOperationException);
            }
        }

        public virtual int CreateMatchInDatabase(int lobbyId)
        {
            try
            {
                using (RiskGameContext databaseContext = createContext())
                {
                    Match newMatchEntity = new Match
                    {
                        IdLobby = lobbyId,
                        StartDate = DateTime.UtcNow,
                        EndDate = null,
                        EndReason = null
                    };

                    databaseContext.Matches.Add(newMatchEntity);
                    databaseContext.SaveChanges();
                    return newMatchEntity.IdMatch;
                }
            }
            catch (DbUpdateException databaseUpdateException)
            {
                throw new DataOperationException("Could not persist the match in the database.", databaseUpdateException);
            }
            catch (DbException databaseException)
            {
                throw new DataOperationException("Could not connect to the database to create the match.", databaseException);
            }
            catch (InvalidOperationException invalidOperationException)
            {
                JsonLogger.Error(invalidOperationException, "Database operation failed while creating the match.");
                throw new DataOperationException("Could not create the match in the database.", invalidOperationException);
            }
        }

        public List<User> GetAcceptedFriends(int userId)
        {
            List<User> friends = new List<User>();
            try
            {
                if (userId >= MinimumValidIdentifier)
                {
                    using RiskGameContext databaseContext = createContext();
                    List<Friendship> friendshipList = databaseContext.Friendships
                        .AsNoTracking()
                        .Where(friendshipRecord =>
                            (friendshipRecord.IdUser1 == userId || friendshipRecord.IdUser2 == userId)
                            && friendshipRecord.Status == "accepted")
                        .ToList();

                    List<int> friendUserIds = new List<int>();
                    foreach (Friendship friendshipRecord in friendshipList)
                    {
                        int friendId;
                        if (friendshipRecord.IdUser1 == userId)
                        {
                            friendId = friendshipRecord.IdUser2;
                        }
                        else
                        {
                            friendId = friendshipRecord.IdUser1;
                        }

                        if (!friendUserIds.Contains(friendId))
                        {
                            friendUserIds.Add(friendId);
                        }
                    }

                    if (friendUserIds.Count > NoFriends)
                    {
                        friends = databaseContext.Users
                            .AsNoTracking()
                            .Where(userEntity => friendUserIds.Contains(userEntity.IdUser))
                            .ToList();
                    }
                }
            }
            catch (DbException databaseException)
            {
                throw new DataOperationException("Could not query friends list from the database.", databaseException);
            }
            catch (InvalidOperationException invalidOperationException)
            {
                JsonLogger.Error(invalidOperationException, "Database operation failed while querying the friends list.");
                throw new DataOperationException("Could not query friends list from the database.", invalidOperationException);
            }
            return friends;
        }

        public void CreateLobbyInvitation(int lobbyId, int senderUserId, int recipientUserId)
        {
            bool hasInvalidUsers = senderUserId < MinimumValidIdentifier || recipientUserId < MinimumValidIdentifier;
            if (lobbyId < MinimumValidIdentifier || hasInvalidUsers)
            {
                throw new ArgumentException("The invitation parameters must be positive identifiers.");
            }

            try
            {
                using (RiskGameContext databaseContext = createContext())
                {
                    string uniqueInvitationCode = GenerateUniqueLobbyCode(databaseContext);
                    DateTime currentDateTime = DateTime.UtcNow;
                    DateTime expirationDateTime = currentDateTime.AddMinutes(MinutesForExpiration);

                    LobbyInvitation newInvitationEntity = new LobbyInvitation
                    {
                        IdLobby = lobbyId,
                        IdSender = senderUserId,
                        IdRecipient = recipientUserId,
                        InvitationCode = uniqueInvitationCode,
                        Status = "pending",
                        SentDate = currentDateTime,
                        ExpirationDate = expirationDateTime
                    };

                    databaseContext.LobbyInvitations.Add(newInvitationEntity);
                    databaseContext.SaveChanges();
                }
            }
            catch (DbUpdateException databaseUpdateException)
            {
                throw new DataOperationException("Could not persist the lobby invitation in the database.", databaseUpdateException);
            }
            catch (DbException databaseException)
            {
                throw new DataOperationException("Could not connect to the database to create the lobby invitation.", databaseException);
            }
            catch (InvalidOperationException invalidOperationException)
            {
                JsonLogger.Error(invalidOperationException, "Database operation failed while creating the lobby invitation.");
                throw new DataOperationException("Could not create the lobby invitation in the database.", invalidOperationException);
            }
        }

        private static string GenerateUniqueLobbyCode(RiskGameContext databaseContext)
        {
            for (int attemptIndex = 0; attemptIndex < MaxCodeGenerationAttempts; attemptIndex++)
            {
                char[] codeCharacters = new char[LobbyCodeLength];
                for (int charIndex = 0; charIndex < LobbyCodeLength; charIndex++)
                {
                    int randomIndex = RandomNumberGenerator.GetInt32(0, AllowedCodeCharacters.Length);
                    codeCharacters[charIndex] = AllowedCodeCharacters[randomIndex];
                }

                string candidateCode = new string(codeCharacters);
                bool codeExists = databaseContext.Lobbies.Any(
                    lobbyEntity => lobbyEntity.LobbyCode == candidateCode && lobbyEntity.ClosureDate == null);

                if (!codeExists)
                {
                    return candidateCode;
                }
            }

            throw new DataOperationException("Could not generate a unique lobby code.");
        }
    }
}
