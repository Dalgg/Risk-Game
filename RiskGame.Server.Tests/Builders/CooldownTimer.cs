using System;
using System.Threading;
using System.Threading.Tasks;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class CooldownTimer : ITimer
    {
        private readonly TimerCallback callback;
        private readonly object? state;
        private bool isDisposed;

        public CooldownTimer(TimerCallback callback, object? state)
        {
            this.callback = callback;
            this.state = state;
        }

        public bool IsDisposed
        {
            get { return isDisposed; }
        }

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            return !isDisposed;
        }

        public void Trigger()
        {
            if (!isDisposed)
            {
                callback(state);
            }
        }

        public void Dispose()
        {
            isDisposed = true;
        }

        public ValueTask DisposeAsync()
        {
            isDisposed = true;
            return ValueTask.CompletedTask;
        }
    }
}
