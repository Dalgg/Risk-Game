using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using RiskGame.Contracts.Friend;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class FriendRepositoryTests
    {
        private const string PendingStatus = "pending";
        private const string AcceptedStatus = "accepted";
        private const string RejectedStatus = "rejected";
        private const string UnknownUsername = "social.missing";
        private const int MissingIdentifier = 999;
        private const int NoFriendships = 0;
        private const int RequestDateOffsetDays = 1;

        [Fact]
        public void GetPendingRequests_NoRequests_ReturnsEmptyCollection()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.RecipientId);

            Assert.Empty(requests.Requests);
        }

        [Fact]
        public void GetPendingRequests_ReceivedRequest_ReturnsSenderUsername()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedFriendship(setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.RecipientId);

            Assert.Equal(setup.SenderUsername, requests.Requests.Single().SenderUsername);
        }

        [Fact]
        public void GetPendingRequests_SentRequest_DoesNotReturnOwnRequest()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedFriendship(setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.SenderId);

            Assert.Empty(requests.Requests);
        }

        [Fact]
        public void GetPendingRequests_AnotherRecipient_ExcludesForeignRequest()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedFriendship(setup.BuildFriendship(setup.SenderId, setup.OtherUserId, PendingStatus));

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.RecipientId);

            Assert.Empty(requests.Requests);
        }

        [Theory]
        [InlineData(AcceptedStatus)]
        [InlineData(RejectedStatus)]
        public void GetPendingRequests_ResolvedRequest_ExcludesRequest(string status)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedFriendship(setup.BuildFriendship(setup.SenderId, setup.RecipientId, status));

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.RecipientId);

            Assert.Empty(requests.Requests);
        }

        [Fact]
        public void GetPendingRequests_DifferentDates_OrdersOldestFirst()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            Friendship newerRequest = setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus);
            newerRequest.RequestDate = DateTime.UnixEpoch.AddDays(RequestDateOffsetDays);
            int newerId = setup.SeedFriendship(newerRequest);
            int olderId = setup.SeedFriendship(
                setup.BuildFriendship(setup.OtherUserId, setup.RecipientId, PendingStatus));
            int[] expectedOrder = new int[] { olderId, newerId };

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.RecipientId);

            Assert.Equal(expectedOrder, requests.Requests.Select(request => request.RequestId));
        }

        [Fact]
        public void GetPendingRequests_EqualDates_OrdersByIdentifier()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int firstId = setup.SeedFriendship(
                setup.BuildFriendship(setup.OtherUserId, setup.RecipientId, PendingStatus));
            int secondId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));
            int[] expectedOrder = new int[] { firstId, secondId };

            PendingFriendRequestList requests = setup.FriendRepository.GetPendingRequests(setup.RecipientId);

            Assert.Equal(expectedOrder, requests.Requests.Select(request => request.RequestId));
        }

        [Fact]
        public void SendFriendRequest_ValidRecipient_ReturnsRecipientIdentifier()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            int recipientId = setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);

            Assert.Equal(setup.RecipientId, recipientId);
        }

        [Fact]
        public void SendFriendRequest_ValidRecipient_PersistsParticipants()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int[] expectedParticipants = new int[] { setup.SenderId, setup.RecipientId };

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);
            Friendship friendship = ReadSentRequest(setup);

            Assert.Equal(expectedParticipants, new int[] { friendship.IdUser1, friendship.IdUser2 });
        }

        [Fact]
        public void SendFriendRequest_ValidRecipient_PersistsPendingStatus()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);

            Assert.Equal(PendingStatus, ReadSentRequest(setup).Status);
        }

        [Fact]
        public void SendFriendRequest_ValidRecipient_LeavesAcceptanceDateEmpty()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);

            Assert.Null(ReadSentRequest(setup).AcceptanceDate);
        }

        [Fact]
        public void SendFriendRequest_ValidRecipient_PersistsCurrentRequestDate()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            DateTime beforeRequest = DateTime.UtcNow;

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);
            DateTime afterRequest = DateTime.UtcNow;

            Assert.InRange(ReadSentRequest(setup).RequestDate, beforeRequest, afterRequest);
        }

        [Fact]
        public void SendFriendRequest_SelfRecipient_ThrowsFriendRequestRejected()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.SenderUsername));
        }

        [Fact]
        public void SendFriendRequest_UnknownRecipient_ThrowsFriendRequestRejected()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.SendFriendRequest(setup.SenderId, UnknownUsername));
        }

        [Theory]
        [InlineData(PendingStatus)]
        [InlineData(AcceptedStatus)]
        public void SendFriendRequest_ExistingForwardPair_ThrowsFriendRequestRejected(string status)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedFriendship(setup.BuildFriendship(setup.SenderId, setup.RecipientId, status));

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername));
        }

        [Theory]
        [InlineData(PendingStatus)]
        [InlineData(AcceptedStatus)]
        public void SendFriendRequest_ExistingReversePair_ThrowsFriendRequestRejected(string status)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedFriendship(setup.BuildFriendship(setup.RecipientId, setup.SenderId, status));

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername));
        }

        [Fact]
        public void SendFriendRequest_RejectedForwardPair_ReusesIdentifier()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, RejectedStatus));

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);

            Assert.Equal(requestId, ReadSentRequest(setup).IdFriendship);
        }

        [Fact]
        public void SendFriendRequest_RejectedReversePair_UpdatesParticipants()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.RecipientId, setup.SenderId, RejectedStatus));
            int[] expectedParticipants = new int[] { setup.SenderId, setup.RecipientId };

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);
            Friendship friendship = setup.ReadFriendship(requestId);

            Assert.Equal(expectedParticipants, new int[] { friendship.IdUser1, friendship.IdUser2 });
        }

        [Fact]
        public void SendFriendRequest_RejectedPair_ClearsOldAcceptanceDate()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            Friendship rejectedRequest = setup.BuildFriendship(setup.SenderId, setup.RecipientId, RejectedStatus);
            rejectedRequest.AcceptanceDate = DateTime.UnixEpoch;
            int requestId = setup.SeedFriendship(rejectedRequest);

            setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername);

            Assert.Null(setup.ReadFriendship(requestId).AcceptanceDate);
        }

        [Fact]
        public void SendFriendRequest_ExistingAcceptedPair_PreservesFriendshipStatus()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, AcceptedStatus));

            Record.Exception(() => setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername));

            Assert.Equal(AcceptedStatus, setup.ReadFriendship(requestId).Status);
        }

        [Fact]
        public void RespondToRequest_Acceptance_PersistsAcceptedStatus()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));

            setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, true);

            Assert.Equal(AcceptedStatus, setup.ReadFriendship(requestId).Status);
        }

        [Fact]
        public void RespondToRequest_Acceptance_PersistsCurrentAcceptanceDate()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));
            DateTime beforeResponse = DateTime.UtcNow;

            setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, true);
            DateTime afterResponse = DateTime.UtcNow;

            Assert.InRange(setup.ReadFriendship(requestId).AcceptanceDate.GetValueOrDefault(),
                beforeResponse, afterResponse);
        }

        [Fact]
        public void RespondToRequest_Rejection_PersistsRejectedStatus()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));

            setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, false);

            Assert.Equal(RejectedStatus, setup.ReadFriendship(requestId).Status);
        }

        [Fact]
        public void RespondToRequest_Rejection_ClearsAcceptanceDate()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            Friendship request = setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus);
            request.AcceptanceDate = DateTime.UnixEpoch;
            int requestId = setup.SeedFriendship(request);

            setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, false);

            Assert.Null(setup.ReadFriendship(requestId).AcceptanceDate);
        }

        [Fact]
        public void RespondToRequest_AnotherRecipient_ThrowsFriendRequestRejected()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.RespondToRequest(setup.OtherUserId, requestId, true));
        }

        [Fact]
        public void RespondToRequest_UnknownIdentifier_ThrowsFriendRequestRejected()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.RespondToRequest(setup.RecipientId, MissingIdentifier, true));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void RespondToRequest_ResolvedRequest_RejectsRepeatedResponse(bool accept)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));
            setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, accept);

            Assert.Throws<FriendRequestRejectedException>(() =>
                setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, accept));
        }

        [Fact]
        public void RespondToRequest_SelectedIdentifier_PreservesOtherPendingRequest()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int selectedId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));
            int otherId = setup.SeedFriendship(
                setup.BuildFriendship(setup.OtherUserId, setup.RecipientId, PendingStatus));

            setup.FriendRepository.RespondToRequest(setup.RecipientId, selectedId, true);

            Assert.Equal(PendingStatus, setup.ReadFriendship(otherId).Status);
        }

        [Fact]
        public void GetPendingRequests_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropFriendshipsTable();

            Assert.Throws<DataOperationException>(() => setup.FriendRepository.GetPendingRequests(setup.RecipientId));
        }

        [Fact]
        public void GetPendingRequests_DatabaseUnavailable_PreservesDatabaseException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropFriendshipsTable();

            Exception? operationException = Record.Exception(
                () => setup.FriendRepository.GetPendingRequests(setup.RecipientId));

            Assert.IsType<SqliteException>(operationException!.InnerException);
        }

        [Fact]
        public void SendFriendRequest_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropFriendshipsTable();

            Assert.Throws<DataOperationException>(() =>
                setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername));
        }

        [Fact]
        public void RespondToRequest_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropFriendshipsTable();

            Assert.Throws<DataOperationException>(() =>
                setup.FriendRepository.RespondToRequest(setup.RecipientId, MissingIdentifier, true));
        }

        [Fact]
        public void SendFriendRequest_SaveFailure_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() =>
                setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername));
        }

        [Fact]
        public void SendFriendRequest_SaveFailure_DoesNotInsertRequest()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.FailWrites = true;

            Record.Exception(() => setup.FriendRepository.SendFriendRequest(setup.SenderId, setup.RecipientUsername));

            Assert.Equal(NoFriendships, setup.CountFriendships());
        }

        [Fact]
        public void RespondToRequest_UpdateFailure_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));
            setup.BlockFriendshipUpdates();

            Assert.Throws<DataOperationException>(() =>
                setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, true));
        }

        [Fact]
        public void RespondToRequest_UpdateFailure_PreservesPendingStatus()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int requestId = setup.SeedFriendship(
                setup.BuildFriendship(setup.SenderId, setup.RecipientId, PendingStatus));
            setup.BlockFriendshipUpdates();

            Record.Exception(() => setup.FriendRepository.RespondToRequest(setup.RecipientId, requestId, true));

            Assert.Equal(PendingStatus, setup.ReadFriendship(requestId).Status);
        }

        private static Friendship ReadSentRequest(SocialRepositoryBuilder setup)
        {
            PendingFriendRequest request = setup.FriendRepository.GetPendingRequests(setup.RecipientId)
                .Requests.Single();
            return setup.ReadFriendship(request.RequestId);
        }
    }
}
