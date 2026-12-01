using System;
using System.Collections.Generic;
using System.Linq;
using RiskGame.Models;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class LobbyRepositorySocialTests
    {
        private const int InvalidIdentifier = 0;
        private const int GuestIdentifier = -1;
        private const int UnknownUserIdentifier = 999;
        private const int ExpectedInvitationCount = 1;
        private const int InvitationExpirationMinutes = 30;
        private const string AcceptedStatus = "accepted";
        private const string PendingStatus = "pending";
        private const string RejectedStatus = "rejected";
        private const string InvitationCodePattern = "^[ABCDEFGHJKLMNPQRSTUVWXYZ23456789]{6}$";

        [Fact]
        public void GetAcceptedFriends_NoFriendships_ReturnsEmptyList()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Empty(friends);
        }

        [Theory]
        [InlineData(InvalidIdentifier)]
        [InlineData(GuestIdentifier)]
        public void GetAcceptedFriends_InvalidIdentifier_ReturnsEmptyList(int userId)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.DropFriendshipsTable();

            List<User> friends = setup.Repository.GetAcceptedFriends(userId);

            Assert.Empty(friends);
        }

        [Fact]
        public void GetAcceptedFriends_UnknownIdentifier_ReturnsEmptyList()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            List<User> friends = setup.Repository.GetAcceptedFriends(UnknownUserIdentifier);

            Assert.Empty(friends);
        }

        [Fact]
        public void GetAcceptedFriends_SentAcceptedFriendship_ReturnsRecipient()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Equal(setup.FriendId, friends.Single().IdUser);
        }

        [Fact]
        public void GetAcceptedFriends_ReceivedAcceptedFriendship_ReturnsSender()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.AddFriendship(setup.FriendId, setup.UserId, AcceptedStatus);

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Equal(setup.FriendId, friends.Single().IdUser);
        }

        [Theory]
        [InlineData(PendingStatus)]
        [InlineData(RejectedStatus)]
        public void GetAcceptedFriends_UnacceptedFriendship_ExcludesAccount(string status)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, status);

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Empty(friends);
        }

        [Fact]
        public void GetAcceptedFriends_UnrelatedFriendship_ExcludesAccounts()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.AddFriendship(setup.FriendId, setup.OtherUserId, AcceptedStatus);

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Empty(friends);
        }

        [Fact]
        public void GetAcceptedFriends_ReversedDuplicatePair_ReturnsOneFriend()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            setup.AddFriendship(setup.FriendId, setup.UserId, AcceptedStatus);

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Single(friends);
        }

        [Fact]
        public void GetAcceptedFriends_MixedFriendshipDirections_ReturnsBothFriends()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            setup.AddFriendship(setup.OtherUserId, setup.UserId, AcceptedStatus);
            int[] expectedIdentifiers = new int[] { setup.FriendId, setup.OtherUserId }
                .OrderBy(identifier => identifier).ToArray();

            List<User> friends = setup.Repository.GetAcceptedFriends(setup.UserId);

            Assert.Equal(expectedIdentifiers, friends.OrderBy(user => user.IdUser).Select(user => user.IdUser));
        }

        [Fact]
        public void CreateLobbyInvitation_ExistingAccounts_InsertsOneInvitation()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);

            Assert.Equal(ExpectedInvitationCount, setup.CountInvitations());
        }

        [Fact]
        public void CreateLobbyInvitation_ExistingAccounts_PersistsIdentifiers()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            int[] expectedIdentifiers = new int[] { setup.LobbyId, setup.UserId, setup.FriendId };

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);
            LobbyInvitation invitation = setup.ReadInvitation();

            Assert.Equal(expectedIdentifiers,
                new int[] { invitation.IdLobby, invitation.IdSender, invitation.IdRecipient.GetValueOrDefault() });
        }

        [Fact]
        public void CreateLobbyInvitation_ExistingAccounts_PersistsPendingStatus()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);

            Assert.Equal(PendingStatus, setup.ReadInvitation().Status);
        }

        [Fact]
        public void CreateLobbyInvitation_RegisteredRecipient_LeavesRecipientEmailEmpty()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);

            Assert.Null(setup.ReadInvitation().RecipientEmail);
        }

        [Fact]
        public void CreateLobbyInvitation_ExistingAccounts_ExpiresAfterThirtyMinutes()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);
            LobbyInvitation invitation = setup.ReadInvitation();

            Assert.Equal(invitation.SentDate.AddMinutes(InvitationExpirationMinutes), invitation.ExpirationDate);
        }

        [Fact]
        public void CreateLobbyInvitation_ExistingAccounts_PersistsCurrentSentDate()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            DateTime beforeCreation = DateTime.UtcNow;

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);
            DateTime afterCreation = DateTime.UtcNow;

            Assert.InRange(setup.ReadInvitation().SentDate, beforeCreation, afterCreation);
        }

        [Fact]
        public void CreateLobbyInvitation_ExistingAccounts_PersistsValidCode()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, setup.FriendId);

            Assert.Matches(InvitationCodePattern, setup.ReadInvitation().InvitationCode);
        }

        [Theory]
        [InlineData(InvalidIdentifier)]
        [InlineData(GuestIdentifier)]
        public void CreateLobbyInvitation_InvalidLobbyIdentifier_ThrowsArgumentException(int lobbyId)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<ArgumentException>(() =>
                setup.Repository.CreateLobbyInvitation(lobbyId, setup.UserId, setup.FriendId));
        }

        [Theory]
        [InlineData(InvalidIdentifier)]
        [InlineData(GuestIdentifier)]
        public void CreateLobbyInvitation_InvalidSenderIdentifier_ThrowsArgumentException(int senderUserId)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<ArgumentException>(() =>
                setup.Repository.CreateLobbyInvitation(setup.LobbyId, senderUserId, setup.FriendId));
        }

        [Theory]
        [InlineData(InvalidIdentifier)]
        [InlineData(GuestIdentifier)]
        public void CreateLobbyInvitation_InvalidRecipientIdentifier_ThrowsArgumentException(int recipientUserId)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<ArgumentException>(() =>
                setup.Repository.CreateLobbyInvitation(setup.LobbyId, setup.UserId, recipientUserId));
        }
    }
}
