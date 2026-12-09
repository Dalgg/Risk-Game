using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using RiskGame.Contracts.Invitation;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class InvitationRepositoryTests
    {
        private const string PendingStatus = "pending";
        private const string AcceptedStatus = "accepted";
        private const string ExpiredStatus = "expired";
        private const int MissingInvitationId = 999;
        private const int PastDays = -1;
        private const int LaterMinutes = 10;
        private const int NoInvitations = 0;

        [Fact]
        public void GetPendingInvitations_NoInvitations_ReturnsEmptyCollection()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Empty(invitations.Invitations);
        }

        [Fact]
        public void GetPendingInvitations_DifferentRecipients_ReturnsOnlyOwnInvitation()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int ownId = SeedPendingInvitation(setup);
            setup.SeedInvitation(setup.BuildInvitation(setup.SenderId, setup.OtherUserId, PendingStatus));

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Equal(ownId, invitations.Invitations.Single().InvitationId);
        }

        [Theory]
        [InlineData(AcceptedStatus)]
        [InlineData(ExpiredStatus)]
        public void GetPendingInvitations_ResolvedInvitation_ExcludesInvitation(string status)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.SeedInvitation(setup.BuildInvitation(setup.SenderId, setup.RecipientId, status));

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Empty(invitations.Invitations);
        }

        [Fact]
        public void GetPendingInvitations_ExpiredInvitation_ExcludesInvitation()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            LobbyInvitation invitation = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            invitation.ExpirationDate = DateTime.UtcNow.AddDays(PastDays);
            setup.SeedInvitation(invitation);

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Empty(invitations.Invitations);
        }

        [Fact]
        public void GetPendingInvitations_ClosedLobby_ExcludesInvitation()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            SeedPendingInvitation(setup);
            setup.CloseLobby();

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Empty(invitations.Invitations);
        }

        [Fact]
        public void GetPendingInvitations_DifferentSentDates_OrdersOldestFirst()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            LobbyInvitation newer = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            newer.SentDate = DateTime.UnixEpoch.AddMinutes(LaterMinutes);
            int newerId = setup.SeedInvitation(newer);
            int olderId = SeedPendingInvitation(setup);
            int[] expectedOrder = new int[] { olderId, newerId };

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Equal(expectedOrder, invitations.Invitations.Select(invitation => invitation.InvitationId));
        }

        [Fact]
        public void GetPendingInvitations_EqualSentDates_OrdersByIdentifier()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int firstId = SeedPendingInvitation(setup);
            int secondId = SeedPendingInvitation(setup);
            int[] expectedOrder = new int[] { firstId, secondId };

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Equal(expectedOrder, invitations.Invitations.Select(invitation => invitation.InvitationId));
        }

        [Fact]
        public void GetPendingInvitations_ExistingInvitation_ReturnsSenderUsername()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            SeedPendingInvitation(setup);

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Equal(setup.SenderUsername, invitations.Invitations.Single().SenderUsername);
        }

        [Fact]
        public void GetPendingInvitations_ExistingInvitation_ReturnsLobbyCode()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            SeedPendingInvitation(setup);

            PendingInvitationList invitations = setup.InvitationRepository.GetPendingInvitations(setup.RecipientId);

            Assert.Equal(setup.LobbyCode, invitations.Invitations.Single().LobbyCode);
        }

        [Fact]
        public void GetPendingInvitation_MultipleInvitations_ReturnsRequestedInvitation()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            SeedPendingInvitation(setup);
            int requestedId = SeedPendingInvitation(setup);

            LobbyInvitation invitation = setup.InvitationRepository.GetPendingInvitation(
                setup.RecipientId, requestedId);

            Assert.Equal(requestedId, invitation.IdInvitation);
        }

        [Fact]
        public void GetPendingInvitation_ExistingInvitation_LoadsRecipient()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);

            LobbyInvitation invitation = setup.InvitationRepository.GetPendingInvitation(
                setup.RecipientId, invitationId);

            Assert.Equal(setup.RecipientUsername, invitation.IdRecipientNavigation!.Username);
        }

        [Fact]
        public void GetPendingInvitation_UnknownIdentifier_ThrowsInvitationUnavailable()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.GetPendingInvitation(setup.RecipientId, MissingInvitationId));
        }

        [Fact]
        public void GetPendingInvitation_AnotherRecipient_ThrowsInvitationUnavailable()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.GetPendingInvitation(setup.OtherUserId, invitationId));
        }

        [Theory]
        [InlineData(AcceptedStatus)]
        [InlineData(ExpiredStatus)]
        public void GetPendingInvitation_ResolvedStatus_ThrowsInvitationUnavailable(string status)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = setup.SeedInvitation(setup.BuildInvitation(setup.SenderId, setup.RecipientId, status));

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.GetPendingInvitation(setup.RecipientId, invitationId));
        }

        [Fact]
        public void GetPendingInvitation_ExpiredInvitation_ThrowsInvitationUnavailable()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            LobbyInvitation invitation = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            invitation.ExpirationDate = DateTime.UtcNow.AddDays(PastDays);
            int invitationId = setup.SeedInvitation(invitation);

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.GetPendingInvitation(setup.RecipientId, invitationId));
        }

        [Fact]
        public void CompleteInvitation_AcceptedInvitation_PersistsAcceptedStatus()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);

            setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, true);

            Assert.Equal(AcceptedStatus, setup.ReadInvitation(invitationId).Status);
        }

        [Fact]
        public void CompleteInvitation_RejectedInvitation_DeletesRecord()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);

            setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, false);

            Assert.Equal(NoInvitations, setup.CountInvitations());
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_AnotherRecipient_ThrowsInvitationUnavailable(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.OtherUserId, invitationId, accepted));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_AnotherRecipient_PreservesPendingRecord(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);

            Record.Exception(() =>
                setup.InvitationRepository.CompleteInvitation(setup.OtherUserId, invitationId, accepted));

            Assert.Equal(PendingStatus, setup.ReadInvitation(invitationId).Status);
        }

        [Fact]
        public void CompleteInvitation_ExpiredAcceptance_ThrowsInvitationUnavailable()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            LobbyInvitation invitation = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            invitation.ExpirationDate = DateTime.UtcNow.AddDays(PastDays);
            int invitationId = setup.SeedInvitation(invitation);

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, true));
        }

        [Fact]
        public void CompleteInvitation_ExpiredAcceptance_PreservesPendingRecord()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            LobbyInvitation invitation = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            invitation.ExpirationDate = DateTime.UtcNow.AddDays(PastDays);
            int invitationId = setup.SeedInvitation(invitation);

            Record.Exception(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, true));

            Assert.Equal(PendingStatus, setup.ReadInvitation(invitationId).Status);
        }

        [Fact]
        public void CompleteInvitation_ExpiredRejection_DeletesRecord()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            LobbyInvitation invitation = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            invitation.ExpirationDate = DateTime.UtcNow.AddDays(PastDays);
            int invitationId = setup.SeedInvitation(invitation);

            setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, false);

            Assert.Equal(NoInvitations, setup.CountInvitations());
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_AlreadyAccepted_ThrowsInvitationUnavailable(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);
            setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, true);

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, accepted));
        }

        [Fact]
        public void CompleteInvitation_AlreadyRejected_ThrowsInvitationUnavailable()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);
            setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, false);

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, false));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_UnknownIdentifier_ThrowsInvitationUnavailable(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();

            Assert.Throws<InvitationUnavailableException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, MissingInvitationId, accepted));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_OtherPendingInvitation_PreservesOtherRecord(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);
            int otherId = SeedPendingInvitation(setup);

            setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, accepted);

            Assert.Equal(PendingStatus, setup.ReadInvitation(otherId).Status);
        }

        [Fact]
        public void GetPendingInvitations_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropInvitationsTable();

            Assert.Throws<DataOperationException>(() =>
                setup.InvitationRepository.GetPendingInvitations(setup.RecipientId));
        }

        [Fact]
        public void GetPendingInvitation_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropInvitationsTable();

            Assert.Throws<DataOperationException>(() =>
                setup.InvitationRepository.GetPendingInvitation(setup.RecipientId, MissingInvitationId));
        }

        [Fact]
        public void GetPendingInvitations_DatabaseUnavailable_PreservesDatabaseException()
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropInvitationsTable();

            Exception? operationException = Record.Exception(() =>
                setup.InvitationRepository.GetPendingInvitations(setup.RecipientId));

            Assert.IsType<SqliteException>(operationException!.InnerException);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_DatabaseUnavailable_ThrowsDataOperationException(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            setup.DropInvitationsTable();

            Assert.Throws<DataOperationException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, MissingInvitationId, accepted));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_WriteFailure_ThrowsDataOperationException(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);
            setup.BlockInvitationChanges();

            Assert.Throws<DataOperationException>(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, accepted));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CompleteInvitation_WriteFailure_PreservesPendingRecord(bool accepted)
        {
            using SocialRepositoryBuilder setup = new SocialRepositoryBuilder();
            int invitationId = SeedPendingInvitation(setup);
            setup.BlockInvitationChanges();

            Record.Exception(() =>
                setup.InvitationRepository.CompleteInvitation(setup.RecipientId, invitationId, accepted));

            Assert.Equal(PendingStatus, setup.ReadInvitation(invitationId).Status);
        }

        private static int SeedPendingInvitation(SocialRepositoryBuilder setup)
        {
            LobbyInvitation invitation = setup.BuildInvitation(setup.SenderId, setup.RecipientId, PendingStatus);
            return setup.SeedInvitation(invitation);
        }
    }
}
