using System;
using System.IO;
using System.Text.Json;

namespace RiskGame.Services
{
    public sealed class AudioSettingsStore
    {
        private const string ApplicationDirectoryName = "RiskGame";
        private const string PreferencesFileName = "audio-settings.json";
        private const string LoadFailureMessage = "Could not load audio preferences from {0}.";
        private const string SaveFailureMessage = "Could not save audio preferences to {0}.";
        private readonly string filePath;

        public AudioSettingsStore() : this(GetDefaultFilePath())
        {
        }

        public AudioSettingsStore(string filePath)
        {
            this.filePath = Path.GetFullPath(filePath);
        }

        public AudioPreferences Load()
        {
            AudioPreferences preferences = new AudioPreferences();
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    AudioPreferences? savedPreferences = JsonSerializer.Deserialize<AudioPreferences>(json);
                    if (savedPreferences != null)
                    {
                        preferences = savedPreferences;
                    }
                }
            }
            catch (JsonException jsonException)
            {
                JsonLogger.Error(jsonException, LoadFailureMessage, filePath);
            }
            catch (IOException ioException)
            {
                JsonLogger.Error(ioException, LoadFailureMessage, filePath);
            }
            catch (UnauthorizedAccessException unauthorizedAccessException)
            {
                JsonLogger.Error(unauthorizedAccessException, LoadFailureMessage, filePath);
            }
            return preferences;
        }

        public bool Save(AudioPreferences preferences)
        {
            bool saved = false;
            try
            {
                string? directory = Path.GetDirectoryName(filePath);
                if (directory != null)
                {
                    Directory.CreateDirectory(directory);
                }
                string json = JsonSerializer.Serialize(preferences);
                File.WriteAllText(filePath, json);
                saved = true;
            }
            catch (IOException ioException)
            {
                JsonLogger.Error(ioException, SaveFailureMessage, filePath);
            }
            catch (UnauthorizedAccessException unauthorizedAccessException)
            {
                JsonLogger.Error(unauthorizedAccessException, SaveFailureMessage, filePath);
            }
            return saved;
        }

        private static string GetDefaultFilePath()
        {
            string userDirectory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
                Environment.SpecialFolderOption.DoNotVerify);
            return Path.Combine(userDirectory, ApplicationDirectoryName, PreferencesFileName);
        }
    }
}
