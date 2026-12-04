using System;
using System.Threading;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class CooldownTimeProvider : TimeProvider
    {
        private long timestamp;
        private CooldownTimer? latestTimer;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public CooldownTimer? LatestTimer
        {
            get { return latestTimer; }
        }

        public override long GetTimestamp()
        {
            return Interlocked.Read(ref timestamp);
        }

        public override DateTimeOffset GetUtcNow()
        {
            return DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
        }

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            CooldownTimer timer = new CooldownTimer(callback, state);
            latestTimer = timer;
            return timer;
        }

        public void Advance(TimeSpan elapsed)
        {
            Interlocked.Add(ref timestamp, elapsed.Ticks);
        }

        public void TriggerTick()
        {
            if (latestTimer != null)
            {
                latestTimer.Trigger();
            }
        }
    }
}
