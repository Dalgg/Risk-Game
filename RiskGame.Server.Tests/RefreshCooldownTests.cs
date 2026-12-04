extern alias Client;

using System;
using System.Globalization;
using Xunit;
using RiskGame.Server.Tests.Builders;
using RefreshCooldown = Client::RiskGame.Services.RefreshCooldown;
using Strings = Client::RiskGame.Resources.Strings;

namespace RiskGame.Server.Tests
{
    public sealed class RefreshCooldownTests
    {
        private const int FullCooldownSeconds = 5;
        private const int NoRemainingSeconds = 0;
        private const int PartialElapsedMilliseconds = 1500;
        private const int FourRemainingSeconds = 4;
        private const int TwoElapsedSeconds = 2;
        private const int PastExpirationSeconds = 6;
        private const int SingleNotificationCount = 1;

        [Fact]
        public void Start_DefaultDuration_ActivatesCooldown()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();

            cooldown.Start();

            Assert.True(cooldown.IsActive);
        }

        [Fact]
        public void Start_DefaultDuration_SetsFiveRemainingSeconds()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();

            cooldown.Start();

            Assert.Equal(FullCooldownSeconds, cooldown.RemainingSeconds);
        }

        [Theory]
        [InlineData(1, 4)]
        [InlineData(2, 3)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public void RefreshState_ElapsedWholeSeconds_DecreasesRemainingSeconds(
            int elapsedSeconds,
            int expectedRemaining)
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();
            builder.TimeProvider.Advance(TimeSpan.FromSeconds(elapsedSeconds));

            builder.TimeProvider.TriggerTick();

            Assert.Equal(expectedRemaining, cooldown.RemainingSeconds);
        }

        [Fact]
        public void RefreshState_FractionalElapsedTime_RoundsRemainingSecondsUp()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();
            builder.TimeProvider.Advance(TimeSpan.FromMilliseconds(PartialElapsedMilliseconds));

            builder.TimeProvider.TriggerTick();

            Assert.Equal(FourRemainingSeconds, cooldown.RemainingSeconds);
        }

        [Fact]
        public void RefreshState_AfterFiveSeconds_DeactivatesCooldown()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();
            builder.TimeProvider.Advance(TimeSpan.FromSeconds(FullCooldownSeconds));

            builder.TimeProvider.TriggerTick();

            Assert.False(cooldown.IsActive);
        }

        [Fact]
        public void RefreshState_PastExpiration_DisposesActiveTimer()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();
            builder.TimeProvider.Advance(TimeSpan.FromSeconds(PastExpirationSeconds));

            builder.TimeProvider.TriggerTick();

            Assert.True(builder.TimeProvider.LatestTimer != null && builder.TimeProvider.LatestTimer.IsDisposed);
        }

        [Fact]
        public void FormatButtonLabel_ActiveCooldown_IncludesRemainingSeconds()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();
            string expectedLabel = string.Format(
                CultureInfo.CurrentCulture,
                Strings.RefreshCooldownFormat,
                Strings.ProfileRefresh,
                FullCooldownSeconds);

            string actualLabel = cooldown.FormatButtonLabel(Strings.ProfileRefresh);

            Assert.Equal(expectedLabel, actualLabel);
        }

        [Fact]
        public void FormatButtonLabel_InactiveCooldown_ReturnsBaseLabel()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();

            string actualLabel = cooldown.FormatButtonLabel(Strings.ProfileRefresh);

            Assert.Equal(Strings.ProfileRefresh, actualLabel);
        }

        [Fact]
        public void Stop_ActiveCooldown_ClearsRemainingSeconds()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();

            cooldown.Stop();

            Assert.Equal(NoRemainingSeconds, cooldown.RemainingSeconds);
        }

        [Fact]
        public void Stop_ActiveCooldown_DisposesActiveTimer()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();

            cooldown.Stop();

            Assert.True(builder.TimeProvider.LatestTimer != null && builder.TimeProvider.LatestTimer.IsDisposed);
        }

        [Fact]
        public void Start_CalledAgainMidCooldown_RestoresFullDuration()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            cooldown.Start();
            builder.TimeProvider.Advance(TimeSpan.FromSeconds(TwoElapsedSeconds));
            builder.TimeProvider.TriggerTick();

            cooldown.Start();

            Assert.Equal(FullCooldownSeconds, cooldown.RemainingSeconds);
        }

        [Fact]
        public void RefreshState_UnchangedSecond_DoesNotEmitDuplicateNotification()
        {
            RefreshCooldownBuilder builder = new RefreshCooldownBuilder();
            RefreshCooldown cooldown = builder.Build();
            int notifications = 0;
            EventHandler<EventArgs> handler = (sender, eventArgs) => notifications++;
            cooldown.StateChanged += handler;
            cooldown.Start();

            builder.TimeProvider.TriggerTick();
            cooldown.StateChanged -= handler;

            Assert.Equal(SingleNotificationCount, notifications);
        }
    }
}
