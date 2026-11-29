using CommunityToolkit.Mvvm.ComponentModel;
using RiskGame.Resources;
using RiskGame.Services;

namespace RiskGame.ViewModels
{
    public sealed partial class SettingsViewModel : ViewModelBase
    {
        private readonly AudioSettingsStore audioSettingsStore;

        [ObservableProperty]
        private bool isMusicEnabled;

        [ObservableProperty]
        private bool areConquestSoundsEnabled;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasStatusMessage))]
        private string statusMessage = string.Empty;

        public SettingsViewModel() : this(new AudioSettingsStore())
        {
        }

        public SettingsViewModel(AudioSettingsStore audioSettingsStore)
        {
            this.audioSettingsStore = audioSettingsStore;
            AudioPreferences preferences = audioSettingsStore.Load();
            isMusicEnabled = preferences.MusicEnabled;
            areConquestSoundsEnabled = preferences.ConquestSoundsEnabled;
        }

        public bool HasStatusMessage => !string.IsNullOrEmpty(StatusMessage);

        partial void OnIsMusicEnabledChanged(bool value)
        {
            SaveAudioPreferences();
        }

        partial void OnAreConquestSoundsEnabledChanged(bool value)
        {
            SaveAudioPreferences();
        }

        private void SaveAudioPreferences()
        {
            AudioPreferences preferences = new AudioPreferences
            {
                MusicEnabled = IsMusicEnabled,
                ConquestSoundsEnabled = AreConquestSoundsEnabled
            };
            StatusMessage = Strings.SettingsAudioSaveError;
            if (audioSettingsStore.Save(preferences))
            {
                StatusMessage = Strings.SettingsAudioSaved;
            }
            GameAudioService.ApplyPreferences(preferences);
        }
    }
}
