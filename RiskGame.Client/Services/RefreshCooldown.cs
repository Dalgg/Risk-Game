using System;
using System.Globalization;
using System.Threading;
using Avalonia.Threading;
using RiskGame.Resources;

namespace RiskGame.Services
{
    public sealed class RefreshCooldown : IDisposable
    {
        public const int DefaultDurationSeconds = 5;
        private const int NoRemainingSeconds = 0;
        private const int TickIntervalMilliseconds = 250;
        private readonly TimeProvider timeProvider;
        private readonly TimeSpan duration;
        private readonly Action<Action> dispatchAction;
        private ITimer? activeTimer;
        private long startedTimestamp;
        private bool isActive;
        private int remainingSeconds;

        public RefreshCooldown()
            : this(TimeProvider.System, TimeSpan.FromSeconds(DefaultDurationSeconds), PostToUiThread)
        {
        }

        public RefreshCooldown(TimeProvider timeProvider)
            : this(timeProvider, TimeSpan.FromSeconds(DefaultDurationSeconds), PostToUiThread)
        {
        }

        public RefreshCooldown(TimeProvider timeProvider, TimeSpan duration, Action<Action> dispatchAction)
        {
            this.timeProvider = timeProvider;
            this.duration = duration;
            this.dispatchAction = dispatchAction;
        }

        public event EventHandler<EventArgs>? StateChanged;

        public bool IsActive
        {
            get { return isActive; }
        }

        public int RemainingSeconds
        {
            get { return remainingSeconds; }
        }

        public void Start()
        {
            DisposeTimer();
            startedTimestamp = timeProvider.GetTimestamp();
            isActive = true;
            remainingSeconds = CalculateRemainingSeconds();
            if (remainingSeconds > NoRemainingSeconds)
            {
                TimeSpan tickInterval = TimeSpan.FromMilliseconds(TickIntervalMilliseconds);
                activeTimer = timeProvider.CreateTimer(HandleTimerTick, null, tickInterval, tickInterval);
            }
            else
            {
                isActive = false;
            }
            NotifyStateChanged();
        }

        public void RefreshState()
        {
            if (isActive)
            {
                int updatedRemaining = CalculateRemainingSeconds();
                bool updatedActive = updatedRemaining > NoRemainingSeconds;
                bool hasChanged = updatedRemaining != remainingSeconds || updatedActive != isActive;
                remainingSeconds = updatedRemaining;
                isActive = updatedActive;
                if (!isActive)
                {
                    DisposeTimer();
                }
                if (hasChanged)
                {
                    NotifyStateChanged();
                }
            }
        }

        public string FormatButtonLabel(string baseLabel)
        {
            string formattedLabel = baseLabel;
            if (isActive && remainingSeconds > NoRemainingSeconds)
            {
                formattedLabel = string.Format(
                    CultureInfo.CurrentCulture,
                    Strings.RefreshCooldownFormat,
                    baseLabel,
                    remainingSeconds);
            }
            return formattedLabel;
        }

        public void Stop()
        {
            DisposeTimer();
            bool hadActiveState = isActive || remainingSeconds != NoRemainingSeconds;
            isActive = false;
            remainingSeconds = NoRemainingSeconds;
            if (hadActiveState)
            {
                NotifyStateChanged();
            }
        }

        public void Dispose()
        {
            Stop();
        }

        private static void PostToUiThread(Action action)
        {
            Dispatcher.UIThread.Post(action);
        }

        private void HandleTimerTick(object? state)
        {
            dispatchAction(RefreshState);
        }

        private int CalculateRemainingSeconds()
        {
            TimeSpan elapsed = timeProvider.GetElapsedTime(startedTimestamp);
            TimeSpan remaining = duration - elapsed;
            int seconds = NoRemainingSeconds;
            if (remaining > TimeSpan.Zero)
            {
                seconds = (int)Math.Ceiling(remaining.TotalSeconds);
            }
            return seconds;
        }

        private void DisposeTimer()
        {
            if (activeTimer != null)
            {
                activeTimer.Dispose();
                activeTimer = null;
            }
        }

        private void NotifyStateChanged()
        {
            EventHandler<EventArgs>? handler = StateChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
