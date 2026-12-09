using System.Collections.Generic;
using System.Linq;
using RiskGame.Contracts.Scoreboard;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class ScoreboardRepositoryFriendTests
    {
        private const string AcceptedStatus = "accepted";
        private const string PendingStatus = "pending";
        private const string RejectedStatus = "rejected";
        private const int WinningPosition = 1;
        private const int LosingPosition = 2;
        private const int WinningColumns = 3;
        private const int LosingColumns = 2;
        private const int TopPlayerLimit = 1;
        private const int DefaultTopLimit = 20;
        private const int UnknownUserId = 999;

        [Fact]
        public void GetScores_FriendsOnlyWithoutFriendships_IncludesRequestingUser()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(setup.UserId, scores.Single().UserId);
        }

        [Fact]
        public void GetScores_AcceptedSentFriendship_IncludesRecipient()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);
            int[] expectedIdentifiers = new int[] { setup.UserId, setup.FriendId }
                .OrderBy(identifier => identifier).ToArray();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(expectedIdentifiers, scores.Select(entry => entry.UserId).OrderBy(identifier => identifier));
        }

        [Fact]
        public void GetScores_AcceptedReceivedFriendship_IncludesSender()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.FriendId, setup.UserId, AcceptedStatus);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);
            int[] expectedIdentifiers = new int[] { setup.UserId, setup.FriendId }
                .OrderBy(identifier => identifier).ToArray();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(expectedIdentifiers, scores.Select(entry => entry.UserId).OrderBy(identifier => identifier));
        }

        [Theory]
        [InlineData(PendingStatus)]
        [InlineData(RejectedStatus)]
        public void GetScores_UnacceptedSentFriendship_ExcludesRecipient(string status)
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, status);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(setup.UserId, scores.Single().UserId);
        }

        [Theory]
        [InlineData(PendingStatus)]
        [InlineData(RejectedStatus)]
        public void GetScores_UnacceptedReceivedFriendship_ExcludesSender(string status)
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.FriendId, setup.UserId, status);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(setup.UserId, scores.Single().UserId);
        }

        [Fact]
        public void GetScores_UnrelatedAcceptedFriendship_ExcludesOtherAccounts()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.FriendId, setup.OtherUserId, AcceptedStatus);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(setup.UserId, scores.Single().UserId);
        }

        [Fact]
        public void GetScores_ReversedAcceptedPair_DoesNotDuplicateFriend()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            setup.AddFriendship(setup.FriendId, setup.UserId, AcceptedStatus);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Single(scores, entry => entry.UserId == setup.FriendId);
        }

        [Fact]
        public void GetScores_MixedAcceptedDirections_IncludesBothFriends()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            setup.AddFriendship(setup.OtherUserId, setup.UserId, AcceptedStatus);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);
            int[] expectedIdentifiers = new int[] { setup.UserId, setup.FriendId, setup.OtherUserId }
                .OrderBy(identifier => identifier).ToArray();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(expectedIdentifiers, scores.Select(entry => entry.UserId).OrderBy(identifier => identifier));
        }

        [Fact]
        public void GetScores_GlobalClassification_IncludesAccountsWithoutFriendship()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            ScoreboardFilter filter = setup.CreateFilter();
            int[] expectedIdentifiers = new int[] { setup.UserId, setup.FriendId, setup.OtherUserId }
                .OrderBy(identifier => identifier).ToArray();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(expectedIdentifiers, scores.Select(entry => entry.UserId).OrderBy(identifier => identifier));
        }

        [Fact]
        public void GetScores_UnrelatedLeader_AppliesFriendFilterBeforeLimit()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            setup.AddResult(setup.OtherUserId, WinningPosition, WinningColumns);
            setup.AddResult(setup.OtherUserId, WinningPosition, WinningColumns);
            setup.AddResult(setup.FriendId, WinningPosition, WinningColumns);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true, topLimit: TopPlayerLimit);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(setup.FriendId, scores.Single().UserId);
        }

        [Fact]
        public void GetScores_AcceptedFriends_OrdersFilteredClassification()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddFriendship(setup.UserId, setup.FriendId, AcceptedStatus);
            setup.AddFriendship(setup.OtherUserId, setup.UserId, AcceptedStatus);
            setup.AddResult(setup.FriendId, WinningPosition, WinningColumns);
            setup.AddResult(setup.OtherUserId, LosingPosition, LosingColumns);
            ScoreboardFilter filter = setup.CreateFilter(friendsOnly: true);
            int[] expectedIdentifiers = new int[] { setup.FriendId, setup.OtherUserId, setup.UserId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Equal(expectedIdentifiers, scores.Select(entry => entry.UserId));
        }

        [Fact]
        public void GetScores_UnknownRequestingAccount_ReturnsEmptyFriendClassification()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            ScoreQuery query = new ScoreQuery
            {
                FriendsOnly = true,
                Descending = true,
                TopLimit = DefaultTopLimit
            };
            ScoreboardFilter filter = new ScoreboardFilter(query, UnknownUserId);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(filter);

            Assert.Empty(scores);
        }
    }
}
