using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class ScoreboardRepositoryTests
    {
        private const int WinningPosition = 1;
        private const int LosingPosition = 2;
        private const int ThirdPosition = 3;
        private const int LowScore = 2;
        private const int AdditionalScore = 3;
        private const int HighScore = 9;
        private const int CombinedScore = LowScore + AdditionalScore;
        private const int NoScore = 0;
        private const int NoWins = 0;
        private const int OneWin = 1;
        private const int TwoWins = 2;
        private const int ExpectedUserCount = 3;
        private const int TwoEntries = 2;
        private const int InvalidLimit = 0;
        private const int DatabaseUnavailableCode = 14;
        private const string DatabaseUnavailableMessage = "Simulated scoreboard database connection failure.";

        [Fact]
        public void GetScores_NoAccounts_ReturnsEmptyCollection()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.RemoveAllUsers();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Empty(scores);
        }

        [Fact]
        public void GetScores_AccountsWithoutResults_ReturnsAllAccounts()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(ExpectedUserCount, scores.Count);
        }

        [Fact]
        public void GetScores_AccountWithoutResults_ReturnsZeroWins()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(NoWins, scores.Single(entry => entry.UserId == setup.UserId).TotalWins);
        }

        [Fact]
        public void GetScores_AccountWithoutResults_ReturnsZeroScore()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(NoScore, scores.Single(entry => entry.UserId == setup.UserId).TotalScore);
        }

        [Fact]
        public void GetScores_StoredAccount_ReturnsUsername()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(setup.Username, scores.Single(entry => entry.UserId == setup.UserId).Username);
        }

        [Theory]
        [InlineData(WinningPosition, OneWin)]
        [InlineData(LosingPosition, NoWins)]
        [InlineData(ThirdPosition, NoWins)]
        [InlineData(null, NoWins)]
        public void GetScores_FinalPosition_CountsOnlyVictories(int? finalPosition, int expectedWins)
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, finalPosition, LowScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(expectedWins, scores.Single(entry => entry.UserId == setup.UserId).TotalWins);
        }

        [Fact]
        public void GetScores_MultipleVictories_ReturnsTotalWins()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.UserId, WinningPosition, AdditionalScore);
            setup.AddResult(setup.UserId, LosingPosition, LowScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(TwoWins, scores.Single(entry => entry.UserId == setup.UserId).TotalWins);
        }

        [Fact]
        public void GetScores_VictoryAndDefeat_SumsColumnsFromBothResults()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.UserId, LosingPosition, AdditionalScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(CombinedScore, scores.Single(entry => entry.UserId == setup.UserId).TotalScore);
        }

        [Fact]
        public void GetScores_NullScore_ReturnsZeroScore()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, null);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(NoScore, scores.Single(entry => entry.UserId == setup.UserId).TotalScore);
        }

        [Fact]
        public void GetScores_NullScore_PreservesVictoryCount()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, null);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(OneWin, scores.Single(entry => entry.UserId == setup.UserId).TotalWins);
        }

        [Fact]
        public void GetScores_NullAndKnownScores_PreservesKnownColumns()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.UserId, LosingPosition, null);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(LowScore, scores.Single(entry => entry.UserId == setup.UserId).TotalScore);
        }

        [Fact]
        public void GetScores_AnotherAccountWins_DoesNotAddForeignVictories()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, LosingPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(NoWins, scores.Single(entry => entry.UserId == setup.UserId).TotalWins);
        }

        [Fact]
        public void GetScores_AnotherAccountScores_DoesNotAddForeignColumns()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, LosingPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(LowScore, scores.Single(entry => entry.UserId == setup.UserId).TotalScore);
        }

        [Fact]
        public void GetScores_NewResultAfterQuery_RefreshesStatistics()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.Repository.GetScores(setup.CreateFilter());
            setup.AddResult(setup.UserId, WinningPosition, AdditionalScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(TwoWins, scores.Single(entry => entry.UserId == setup.UserId).TotalWins);
        }

        [Fact]
        public void GetScores_DescendingOrder_PrioritizesVictoriesOverColumns()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);
            int[] expectedOrder = new int[] { setup.UserId, setup.FriendId, setup.OtherUserId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(expectedOrder, scores.Select(entry => entry.UserId));
        }

        [Fact]
        public void GetScores_AscendingOrder_PrioritizesVictoriesOverColumns()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);
            int[] expectedOrder = new int[] { setup.OtherUserId, setup.FriendId, setup.UserId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter(descending: false));

            Assert.Equal(expectedOrder, scores.Select(entry => entry.UserId));
        }

        [Fact]
        public void GetScores_DescendingTiedVictories_OrdersByColumns()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);
            int[] expectedOrder = new int[] { setup.FriendId, setup.UserId, setup.OtherUserId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter());

            Assert.Equal(expectedOrder, scores.Select(entry => entry.UserId));
        }

        [Fact]
        public void GetScores_AscendingTiedVictories_OrdersByColumns()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);
            int[] expectedOrder = new int[] { setup.OtherUserId, setup.UserId, setup.FriendId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(setup.CreateFilter(descending: false));

            Assert.Equal(expectedOrder, scores.Select(entry => entry.UserId));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetScores_TiedStatistics_OrdersByUsername(bool descending)
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            int[] expectedOrder = new int[] { setup.FriendId, setup.OtherUserId, setup.UserId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(
                setup.CreateFilter(descending: descending));

            Assert.Equal(expectedOrder, scores.Select(entry => entry.UserId));
        }

        [Fact]
        public void GetScores_TopLimit_ReturnsLeadingAccountsAfterOrdering()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.UserId, WinningPosition, LowScore);
            setup.AddResult(setup.FriendId, WinningPosition, HighScore);
            int[] expectedOrder = new int[] { setup.UserId, setup.FriendId };

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(
                setup.CreateFilter(topLimit: TwoEntries));

            Assert.Equal(expectedOrder, scores.Select(entry => entry.UserId));
        }

        [Fact]
        public void GetScores_InvalidLimit_ReturnsSingleLeadingAccount()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.AddResult(setup.UserId, WinningPosition, LowScore);

            IReadOnlyList<ServerScoreEntry> scores = setup.Repository.GetScores(
                setup.CreateFilter(topLimit: InvalidLimit));

            Assert.Equal(setup.UserId, scores.Single().UserId);
        }

        [Fact]
        public void GetScores_MissingResultsTable_ThrowsDataOperationException()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.DropResultsTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.GetScores(setup.CreateFilter()));
        }

        [Fact]
        public void GetScores_MissingResultsTable_PreservesDatabaseException()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            setup.DropResultsTable();

            Exception? operationException = Record.Exception(() => setup.Repository.GetScores(setup.CreateFilter()));

            Assert.IsType<SqliteException>(operationException!.InnerException);
        }

        [Fact]
        public void GetScores_ContextCreationFailure_ThrowsDataOperationException()
        {
            using ScoreboardRepositoryBuilder setup = new ScoreboardRepositoryBuilder();
            ScoreboardRepositoryService repository = new ScoreboardRepositoryService(CreateUnavailableContext);

            Assert.Throws<DataOperationException>(() => repository.GetScores(setup.CreateFilter()));
        }

        private static RiskGameContext CreateUnavailableContext()
        {
            throw new SqliteException(DatabaseUnavailableMessage, DatabaseUnavailableCode);
        }
    }
}
