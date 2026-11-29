extern alias Client;

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AudioPreferences = Client::RiskGame.Services.AudioPreferences;
using AudioSettingsStore = Client::RiskGame.Services.AudioSettingsStore;
using SettingsViewModel = Client::RiskGame.ViewModels.SettingsViewModel;
using SettingsWindow = Client::RiskGame.Views.SettingsWindow;
using Strings = Client::RiskGame.Resources.Strings;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class AudioSettingsBuilder : IDisposable
    {
        private const string DirectoryPrefix = "RiskGame-AudioSettings-";
        private const string PreferencesFileName = "audio-settings.json";
        private const string SpanishCultureName = "es-MX";
        private const string EnglishCultureName = "en-US";
        private const string MusicControlName = "MusicEnabledCheckBox";
        private const string ConquestControlName = "ConquestSoundsEnabledCheckBox";
        private const string LanguageControlName = "LanguageComboBox";
        private readonly string directoryName = DirectoryPrefix + Guid.NewGuid().ToString("N");
        private readonly string temporaryDirectory;
        private readonly CultureInfo? previousCulture = Strings.Culture;
        private SettingsWindow? window;

        public AudioSettingsBuilder()
        {
            temporaryDirectory = Path.GetFullPath(Path.Combine(Path.GetTempPath(), directoryName));
            Directory.CreateDirectory(temporaryDirectory);
            SettingsPath = Path.Combine(temporaryDirectory, PreferencesFileName);
            Store = new AudioSettingsStore(SettingsPath);
            Strings.Culture = new CultureInfo(SpanishCultureName);
        }

        public string SettingsPath { get; }

        public AudioSettingsStore Store { get; }

        public SettingsWindow Window
        {
            get
            {
                if (window == null)
                {
                    throw new InvalidOperationException("Create the settings window before accessing it.");
                }
                return window;
            }
        }

        public CheckBox MusicCheckBox => Window.FindControl<CheckBox>(MusicControlName)!;

        public CheckBox ConquestCheckBox => Window.FindControl<CheckBox>(ConquestControlName)!;

        public ComboBox LanguageComboBox => Window.FindControl<ComboBox>(LanguageControlName)!;

        public void WritePreferences(bool musicEnabled, bool conquestSoundsEnabled)
        {
            Store.Save(new AudioPreferences
            {
                MusicEnabled = musicEnabled, ConquestSoundsEnabled = conquestSoundsEnabled
            });
        }

        public void WriteRawPreferences(string contents)
        {
            File.WriteAllText(SettingsPath, contents);
        }

        public AudioSettingsStore CreateBlockedStore()
        {
            Directory.CreateDirectory(SettingsPath);
            return new AudioSettingsStore(SettingsPath);
        }

        public SettingsViewModel CreateViewModel()
        {
            return new SettingsViewModel(Store);
        }

        public void CreateWindow()
        {
            window = new SettingsWindow(CreateViewModel()) { WindowState = WindowState.Normal };
            window.Show();
            Dispatcher.UIThread.RunJobs();
        }

        public int CountCheckBoxes()
        {
            return Window.GetVisualDescendants().OfType<CheckBox>().Count();
        }

        public bool HasSlider()
        {
            return Window.GetVisualDescendants().OfType<Slider>().Any();
        }

        public void SetMusicChecked(bool enabled)
        {
            MusicCheckBox.IsChecked = enabled;
            Dispatcher.UIThread.RunJobs();
        }

        public void SetConquestChecked(bool enabled)
        {
            ConquestCheckBox.IsChecked = enabled;
            Dispatcher.UIThread.RunJobs();
        }

        public static void UseEnglish()
        {
            Strings.Culture = new CultureInfo(EnglishCultureName);
        }

        public void Dispose()
        {
            try
            {
                if (window != null)
                {
                    window.Close();
                    Dispatcher.UIThread.RunJobs();
                }
            }
            finally
            {
                Strings.Culture = previousCulture!;
                RemoveTemporaryDirectory();
            }
        }

        private void RemoveTemporaryDirectory()
        {
            string resolvedDirectory = Path.GetFullPath(temporaryDirectory);
            string expectedParent = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath()));
            bool hasExpectedParent = string.Equals(Path.GetDirectoryName(resolvedDirectory), expectedParent,
                StringComparison.OrdinalIgnoreCase);
            bool hasExpectedName = string.Equals(Path.GetFileName(resolvedDirectory), directoryName,
                StringComparison.Ordinal);
            bool isOwnedDirectory = hasExpectedParent && hasExpectedName;
            if (!isOwnedDirectory)
            {
                throw new InvalidOperationException("The temporary audio directory is outside its expected parent.");
            }
            if (Directory.Exists(resolvedDirectory))
            {
                Directory.Delete(resolvedDirectory, true);
            }
        }
    }
}
