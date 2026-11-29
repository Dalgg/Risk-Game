extern alias Client;

using System;
using System.IO;
using System.Threading.Tasks;
using RiskGame.Server.Tests.Builders;
using Xunit;
using AudioPreferences = Client::RiskGame.Services.AudioPreferences;
using AudioSettingsStore = Client::RiskGame.Services.AudioSettingsStore;
using GameAudioService = Client::RiskGame.Services.GameAudioService;
using SettingsViewModel = Client::RiskGame.ViewModels.SettingsViewModel;
using Strings = Client::RiskGame.Resources.Strings;

namespace RiskGame.Server.Tests
{
    [CollectionDefinition(CollectionName, DisableParallelization = true)]
    public sealed class AudioSettingsCollection
    {
        public const string CollectionName = "Audio settings client";
    }

    [Collection(AudioSettingsCollection.CollectionName)]
    public sealed class AudioSettingsTests
    {
        private const int ExpectedCheckBoxCount = 2;
        private const int EnglishOptionIndex = 1;
        private const string MalformedPreferences = "{ this is invalid JSON }";
        private const string NullPreferences = "null";
        private const string InvalidPreferenceValue = "{\"MusicEnabled\":\"disabled\"}";

        [Fact]
        public void Load_MissingPreferences_EnablesMusicByDefault()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();

            AudioPreferences preferences = setup.Store.Load();

            Assert.True(preferences.MusicEnabled);
        }

        [Fact]
        public void Load_MissingPreferences_EnablesConquestSoundsByDefault()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();

            AudioPreferences preferences = setup.Store.Load();

            Assert.True(preferences.ConquestSoundsEnabled);
        }

        [Fact]
        public void Save_DisabledMusic_RestoresMusicPreference()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WritePreferences(false, true);

            AudioPreferences preferences = new AudioSettingsStore(setup.SettingsPath).Load();

            Assert.False(preferences.MusicEnabled);
        }

        [Fact]
        public void Save_DisabledMusic_PreservesConquestSounds()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WritePreferences(false, true);

            AudioPreferences preferences = new AudioSettingsStore(setup.SettingsPath).Load();

            Assert.True(preferences.ConquestSoundsEnabled);
        }

        [Fact]
        public void Save_DisabledConquestSounds_RestoresSoundPreference()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WritePreferences(true, false);

            AudioPreferences preferences = new AudioSettingsStore(setup.SettingsPath).Load();

            Assert.False(preferences.ConquestSoundsEnabled);
        }

        [Fact]
        public void Save_DisabledConquestSounds_PreservesMusic()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WritePreferences(true, false);

            AudioPreferences preferences = new AudioSettingsStore(setup.SettingsPath).Load();

            Assert.True(preferences.MusicEnabled);
        }

        [Theory]
        [InlineData(MalformedPreferences)]
        [InlineData(NullPreferences)]
        [InlineData(InvalidPreferenceValue)]
        public void Load_InvalidPreferences_UsesMusicDefault(string contents)
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WriteRawPreferences(contents);

            AudioPreferences preferences = setup.Store.Load();

            Assert.True(preferences.MusicEnabled);
        }

        [Fact]
        public void Load_MalformedPreferences_UsesConquestSoundDefault()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WriteRawPreferences(MalformedPreferences);

            AudioPreferences preferences = setup.Store.Load();

            Assert.True(preferences.ConquestSoundsEnabled);
        }

        [Fact]
        public void Save_DirectoryTarget_ReportsFailureWithoutThrowing()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            AudioSettingsStore blockedStore = setup.CreateBlockedStore();

            bool saved = blockedStore.Save(new AudioPreferences());

            Assert.False(saved);
        }

        [Fact]
        public void SettingsViewModel_InitialLoading_DoesNotCreatePreferencesFile()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();

            setup.CreateViewModel();

            Assert.False(File.Exists(setup.SettingsPath));
        }

        [Fact]
        public void SettingsViewModel_ExistingMusicPreference_RestoresSelection()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WritePreferences(false, true);

            SettingsViewModel viewModel = setup.CreateViewModel();

            Assert.False(viewModel.IsMusicEnabled);
        }

        [Fact]
        public void SettingsViewModel_ExistingSoundPreference_RestoresSelection()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.WritePreferences(true, false);

            SettingsViewModel viewModel = setup.CreateViewModel();

            Assert.False(viewModel.AreConquestSoundsEnabled);
        }

        [Fact]
        public void IsMusicEnabled_Changed_PersistsMusicSelection()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            SettingsViewModel viewModel = setup.CreateViewModel();

            viewModel.IsMusicEnabled = false;

            Assert.False(new AudioSettingsStore(setup.SettingsPath).Load().MusicEnabled);
        }

        [Fact]
        public void IsMusicEnabled_Changed_PreservesSoundSelection()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            SettingsViewModel viewModel = setup.CreateViewModel();

            viewModel.IsMusicEnabled = false;

            Assert.True(new AudioSettingsStore(setup.SettingsPath).Load().ConquestSoundsEnabled);
        }

        [Fact]
        public void AreConquestSoundsEnabled_Changed_PersistsSoundSelection()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            SettingsViewModel viewModel = setup.CreateViewModel();

            viewModel.AreConquestSoundsEnabled = false;

            Assert.False(new AudioSettingsStore(setup.SettingsPath).Load().ConquestSoundsEnabled);
        }

        [Fact]
        public void AreConquestSoundsEnabled_Changed_PreservesMusicSelection()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            SettingsViewModel viewModel = setup.CreateViewModel();

            viewModel.AreConquestSoundsEnabled = false;

            Assert.True(new AudioSettingsStore(setup.SettingsPath).Load().MusicEnabled);
        }

        [Fact]
        public void SettingsViewModel_Reopened_RestoresSavedPreference()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            setup.CreateViewModel().AreConquestSoundsEnabled = false;

            SettingsViewModel reopened = setup.CreateViewModel();

            Assert.False(reopened.AreConquestSoundsEnabled);
        }

        [Fact]
        public void SettingsViewModel_SaveFailure_ShowsLocalizedError()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            SettingsViewModel viewModel = new SettingsViewModel(setup.CreateBlockedStore());

            viewModel.IsMusicEnabled = false;

            Assert.Equal(Strings.SettingsAudioSaveError, viewModel.StatusMessage);
        }

        [Fact]
        public void SettingsViewModel_SaveSuccess_ShowsLocalizedConfirmation()
        {
            using AudioSettingsBuilder setup = new AudioSettingsBuilder();
            SettingsViewModel viewModel = setup.CreateViewModel();

            viewModel.IsMusicEnabled = false;

            Assert.Equal(Strings.SettingsAudioSaved, viewModel.StatusMessage);
        }

        [Fact]
        public void SettingsWindow_Opened_ContainsTwoAudioCheckBoxes()
        {
            ProfileTestApplication.Run(() =>
            {
                using AudioSettingsBuilder setup = new AudioSettingsBuilder();

                setup.CreateWindow();

                Assert.Equal(ExpectedCheckBoxCount, setup.CountCheckBoxes());
            });
        }

        [Fact]
        public void SettingsWindow_Opened_RemovesInactiveSliders()
        {
            ProfileTestApplication.Run(() =>
            {
                using AudioSettingsBuilder setup = new AudioSettingsBuilder();

                setup.CreateWindow();

                Assert.False(setup.HasSlider());
            });
        }

        [Fact]
        public void SettingsWindow_MusicCheckBoxChanged_PersistsSelection()
        {
            ProfileTestApplication.Run(() =>
            {
                using AudioSettingsBuilder setup = new AudioSettingsBuilder();
                setup.CreateWindow();

                setup.SetMusicChecked(false);

                Assert.False(setup.Store.Load().MusicEnabled);
            });
        }

        [Fact]
        public void SettingsWindow_ConquestCheckBoxChanged_PersistsSelection()
        {
            ProfileTestApplication.Run(() =>
            {
                using AudioSettingsBuilder setup = new AudioSettingsBuilder();
                setup.CreateWindow();

                setup.SetConquestChecked(false);

                Assert.False(setup.Store.Load().ConquestSoundsEnabled);
            });
        }

        [Fact]
        public void SettingsWindow_EnglishCulture_SelectsExistingLanguageOption()
        {
            ProfileTestApplication.Run(() =>
            {
                using AudioSettingsBuilder setup = new AudioSettingsBuilder();
                AudioSettingsBuilder.UseEnglish();

                setup.CreateWindow();

                Assert.Equal(EnglishOptionIndex, setup.LanguageComboBox.SelectedIndex);
            });
        }

        [Fact]
        public async Task GameAudioService_ConcurrentCalls_CompleteWithoutThrowing()
        {
            const int WorkerCount = 8;
            const int IterationsPerWorker = 25;
            Task[] workers = new Task[WorkerCount];

            Exception? caughtException = await Record.ExceptionAsync(async () =>
            {
                for (int workerIndex = 0; workerIndex < WorkerCount; workerIndex++)
                {
                    workers[workerIndex] = Task.Run(() =>
                    {
                        for (int iteration = 0; iteration < IterationsPerWorker; iteration++)
                        {
                            GameAudioService.PlayMenuMusic();
                            GameAudioService.PlayMatchMusic();
                            GameAudioService.ApplyPreferences(new AudioPreferences
                            {
                                MusicEnabled = iteration % 2 == 0,
                                ConquestSoundsEnabled = iteration % 2 != 0
                            });
                            GameAudioService.PlayConquestSound();
                            GameAudioService.Shutdown();
                        }
                    });
                }

                await Task.WhenAll(workers);
            });

            Assert.Null(caughtException);
        }
    }
}
