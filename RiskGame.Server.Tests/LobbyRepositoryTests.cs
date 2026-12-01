using System;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class LobbyRepositoryTests
    {
        private const string StandardRules = "Standard";
        private const string FastRules = "Fast";
        private const string OtherLobbyCode = "OTHERA";
        private const string MissingLobbyCode = "MISSAA";
        private const string EmptyInput = "";
        private const string WhitespaceInput = "   ";
        private const string LobbyCodePattern = "^[ABCDEFGHJKLMNPQRSTUVWXYZ23456789]{6}$";
        private const int ShortTurnSeconds = 30;
        private const int DefaultTurnSeconds = 60;
        private const int LongTurnSeconds = 90;
        private const int MissingLobbyId = 999;
        private const int UnassignedIdentifier = 0;
        private const int ExpectedLobbyCount = 2;
        private const int ExpectedMatchCount = 1;

        [Fact]
        public void GetActiveLobbyByCode_ExistingCode_ReturnsMatchingLobby()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.GetActiveLobbyByCode(setup.LobbyCode);

            Assert.Equal(setup.LobbyId, lobby.IdLobby);
        }

        [Fact]
        public void GetActiveLobbyByCode_PaddedCode_ReturnsMatchingLobby()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            string paddedCode = WhitespaceInput + setup.LobbyCode + WhitespaceInput;

            Lobby lobby = setup.Repository.GetActiveLobbyByCode(paddedCode);

            Assert.Equal(setup.LobbyId, lobby.IdLobby);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(EmptyInput)]
        [InlineData(WhitespaceInput)]
        public void GetActiveLobbyByCode_MissingCode_ThrowsLobbyNotFound(string? lobbyCode)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<LobbyNotFoundException>(() => setup.Repository.GetActiveLobbyByCode(lobbyCode!));
        }

        [Fact]
        public void GetActiveLobbyByCode_UnknownCode_ThrowsLobbyNotFound()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<LobbyNotFoundException>(() => setup.Repository.GetActiveLobbyByCode(MissingLobbyCode));
        }

        [Fact]
        public void GetActiveLobbyByCode_ClosedLobby_ThrowsLobbyNotFound()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.CloseLobby();

            Assert.Throws<LobbyNotFoundException>(() => setup.Repository.GetActiveLobbyByCode(setup.LobbyCode));
        }

        [Fact]
        public void GetActiveLobbyByCode_ReusedCode_ReturnsActiveLobby()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.CloseLobby();
            int activeLobbyId = setup.AddLobby(setup.LobbyCode, false);

            Lobby lobby = setup.Repository.GetActiveLobbyByCode(setup.LobbyCode);

            Assert.Equal(activeLobbyId, lobby.IdLobby);
        }

        [Theory]
        [InlineData(StandardRules)]
        [InlineData(FastRules)]
        public void CreateLobbyInDatabase_SupportedVariant_PersistsVariant(string rulesVariant)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(rulesVariant, DefaultTurnSeconds);

            Assert.Equal(rulesVariant, setup.ReadLobby(lobby.IdLobby).RulesVariant);
        }

        [Theory]
        [InlineData(ShortTurnSeconds)]
        [InlineData(DefaultTurnSeconds)]
        [InlineData(LongTurnSeconds)]
        public void CreateLobbyInDatabase_TurnDuration_PersistsDuration(int turnDuration)
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(StandardRules, turnDuration);

            Assert.Equal(turnDuration, setup.ReadLobby(lobby.IdLobby).TurnDuration);
        }

        [Fact]
        public void CreateLobbyInDatabase_ValidSettings_InsertsOneLobby()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.Equal(ExpectedLobbyCount, setup.CountLobbies());
        }

        [Fact]
        public void CreateLobbyInDatabase_ValidSettings_AssignsIdentifier()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.NotEqual(UnassignedIdentifier, lobby.IdLobby);
        }

        [Fact]
        public void CreateLobbyInDatabase_ValidSettings_LeavesLobbyOpen()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.Null(setup.ReadLobby(lobby.IdLobby).ClosureDate);
        }

        [Fact]
        public void CreateLobbyInDatabase_ValidSettings_PersistsCreationDate()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            DateTime beforeCreation = DateTime.UtcNow;

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);
            DateTime afterCreation = DateTime.UtcNow;

            Assert.InRange(setup.ReadLobby(lobby.IdLobby).CreationDate, beforeCreation, afterCreation);
        }

        [Fact]
        public void CreateLobbyInDatabase_ValidSettings_GeneratesAllowedCode()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.Matches(LobbyCodePattern, setup.ReadLobby(lobby.IdLobby).LobbyCode);
        }

        [Fact]
        public void CreateLobbyInDatabase_ExistingActiveCode_GeneratesDifferentCode()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Lobby lobby = setup.Repository.CreateLobbyInDatabase(StandardRules, DefaultTurnSeconds);

            Assert.NotEqual(setup.LobbyCode, lobby.LobbyCode);
        }

        [Fact]
        public void UpdateRules_ActiveLobby_PersistsVariant()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.UpdateRules(setup.LobbyId, FastRules, ShortTurnSeconds);

            Assert.Equal(FastRules, setup.ReadLobby(setup.LobbyId).RulesVariant);
        }

        [Fact]
        public void UpdateRules_ActiveLobby_PersistsDuration()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.UpdateRules(setup.LobbyId, FastRules, ShortTurnSeconds);

            Assert.Equal(ShortTurnSeconds, setup.ReadLobby(setup.LobbyId).TurnDuration);
        }

        [Fact]
        public void UpdateRules_AnotherLobby_PreservesOriginalLobby()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            int otherLobbyId = setup.AddLobby(OtherLobbyCode, false);

            setup.Repository.UpdateRules(otherLobbyId, FastRules, LongTurnSeconds);

            Assert.Equal(DefaultTurnSeconds, setup.ReadLobby(setup.LobbyId).TurnDuration);
        }

        [Fact]
        public void UpdateRules_ClosedLobby_ThrowsLobbyNotFound()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            setup.CloseLobby();

            Assert.Throws<LobbyNotFoundException>(() =>
                setup.Repository.UpdateRules(setup.LobbyId, FastRules, ShortTurnSeconds));
        }

        [Fact]
        public void UpdateRules_UnknownLobby_ThrowsLobbyNotFound()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            Assert.Throws<LobbyNotFoundException>(() =>
                setup.Repository.UpdateRules(MissingLobbyId, FastRules, ShortTurnSeconds));
        }

        [Fact]
        public void CreateMatchInDatabase_ExistingLobby_AssignsIdentifier()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            int matchId = setup.Repository.CreateMatchInDatabase(setup.LobbyId);

            Assert.NotEqual(UnassignedIdentifier, matchId);
        }

        [Fact]
        public void CreateMatchInDatabase_ExistingLobby_PersistsLobbyReference()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            int matchId = setup.Repository.CreateMatchInDatabase(setup.LobbyId);

            Assert.Equal(setup.LobbyId, setup.ReadMatch(matchId).IdLobby);
        }

        [Fact]
        public void CreateMatchInDatabase_ExistingLobby_InsertsOneMatch()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            setup.Repository.CreateMatchInDatabase(setup.LobbyId);

            Assert.Equal(ExpectedMatchCount, setup.CountMatches());
        }

        [Fact]
        public void CreateMatchInDatabase_ExistingLobby_LeavesMatchUnfinished()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            int matchId = setup.Repository.CreateMatchInDatabase(setup.LobbyId);

            Assert.Null(setup.ReadMatch(matchId).EndDate);
        }

        [Fact]
        public void CreateMatchInDatabase_ExistingLobby_LeavesEndReasonEmpty()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();

            int matchId = setup.Repository.CreateMatchInDatabase(setup.LobbyId);

            Assert.Null(setup.ReadMatch(matchId).EndReason);
        }

        [Fact]
        public void CreateMatchInDatabase_ExistingLobby_PersistsStartDate()
        {
            using LobbyRepositoryBuilder setup = new LobbyRepositoryBuilder();
            DateTime beforeCreation = DateTime.UtcNow;

            int matchId = setup.Repository.CreateMatchInDatabase(setup.LobbyId);
            DateTime afterCreation = DateTime.UtcNow;

            Assert.InRange(setup.ReadMatch(matchId).StartDate, beforeCreation, afterCreation);
        }
    }
}
