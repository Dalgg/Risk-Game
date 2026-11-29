using System;
using System.IO;
using MiniAudioEx.Core.AdvancedAPI;
using MiniAudioEx.Native;

namespace RiskGame.Services
{
    public static class GameAudioService
    {
        private const string MenuMusicPath = "Assets/Audio/Music/menuSong.mp3";
        private const string MatchMusicPath = "Assets/Audio/Music/matchSong.mp3";
        private const string ConquestSoundPath = "Assets/Audio/Effects/sonidoConquista.wav";
        private const string AudioFailureFormat = "Audio operation failed: {0}. Result: {1}.";
        private const string MissingAudioFormat = "Audio file was not found: {0}.";
        private const float MusicVolume = 0.25f;
        private const float ConquestVolume = 0.65f;
        private const ulong StartFrame = 0;
        private static readonly object SyncRoot = new object();
        private static AudioPreferences preferences = new AudioPreferences();
        private static MaEngine? audioEngine;
        private static MaSound? musicSound;
        private static MaSound? conquestSound;
        private static string selectedMusicPath = MenuMusicPath;
        private static bool isRunning;
        private static bool hasEngineFailure;
        private static bool hasMusicFailure;
        private static bool hasConquestFailure;

        public static void Initialize()
        {
            lock (SyncRoot)
            {
                if (!isRunning)
                {
                    preferences = new AudioSettingsStore().Load();
                    isRunning = true;
                    PlayMenuMusic();
                }
            }
        }

        public static void PlayMenuMusic()
        {
            SelectMusic(MenuMusicPath);
        }

        public static void PlayMatchMusic()
        {
            SelectMusic(MatchMusicPath);
        }

        private static void SelectMusic(string musicPath)
        {
            lock (SyncRoot)
            {
                if (selectedMusicPath != musicPath)
                {
                    if (musicSound != null)
                    {
                        musicSound.Dispose();
                        musicSound = null;
                    }
                    selectedMusicPath = musicPath;
                    hasMusicFailure = false;
                }
                RefreshMusic();
            }
        }

        public static void ApplyPreferences(AudioPreferences audioPreferences)
        {
            lock (SyncRoot)
            {
                if (isRunning && audioPreferences != null)
                {
                    preferences = audioPreferences;
                    hasEngineFailure = false;
                    hasMusicFailure = false;
                    hasConquestFailure = false;
                    UpdateEnginePlayback();
                    RefreshMusic();
                    if (!preferences.ConquestSoundsEnabled && conquestSound != null)
                    {
                        LogAudioResult(conquestSound.Stop(), "Stop conquest sound");
                    }
                }
            }
        }

        private static void UpdateEnginePlayback()
        {
            if (audioEngine != null)
            {
                bool isAudioEnabled = preferences.MusicEnabled || preferences.ConquestSoundsEnabled;
                if (isAudioEnabled)
                {
                    LogAudioResult(audioEngine.Start(), "Start audio engine");
                }
                else
                {
                    LogAudioResult(audioEngine.Stop(), "Stop audio engine");
                }
            }
        }

        private static void RefreshMusic()
        {
            bool canPlayMusic = isRunning && preferences.MusicEnabled;
            if (canPlayMusic && !hasMusicFailure)
            {
                if (EnsureEngine())
                {
                    StartMusic();
                }
            }
            else if (musicSound != null)
            {
                LogAudioResult(musicSound.Stop(), "Stop music");
            }
        }

        private static bool EnsureEngine()
        {
            bool shouldInitialize = audioEngine == null && !hasEngineFailure;
            if (shouldInitialize)
            {
                try
                {
                    InitializeEngine();
                }
                catch (DllNotFoundException dllNotFoundException)
                {
                    hasEngineFailure = true;
                    JsonLogger.Error(dllNotFoundException, "The native audio library could not be loaded.");
                }
                catch (BadImageFormatException badImageFormatException)
                {
                    hasEngineFailure = true;
                    JsonLogger.Error(badImageFormatException, "The native audio library has an incompatible format.");
                }
                catch (EntryPointNotFoundException entryPointNotFoundException)
                {
                    hasEngineFailure = true;
                    JsonLogger.Error(entryPointNotFoundException, "The native audio library is incompatible.");
                }
            }
            return audioEngine != null;
        }

        private static void InitializeEngine()
        {
            MaEngine initializedEngine = new MaEngine();
            ma_result initializationResult = initializedEngine.Initialize();
            if (initializationResult == ma_result.success)
            {
                audioEngine = initializedEngine;
            }
            else
            {
                hasEngineFailure = true;
                initializedEngine.Dispose();
                LogAudioResult(initializationResult, "Initialize audio engine");
            }
        }

        private static void StartMusic()
        {
            if (musicSound == null)
            {
                LoadMusic();
            }
            if (musicSound != null && !musicSound.IsPlaying())
            {
                ma_result playbackResult = musicSound.Start();
                hasMusicFailure = playbackResult != ma_result.success;
                LogAudioResult(playbackResult, "Play music");
            }
        }

        private static void LoadMusic()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, selectedMusicPath);
            hasMusicFailure = true;
            if (File.Exists(filePath) && audioEngine != null)
            {
                MaSound loadedMusic = new MaSound();
                ma_result loadingResult = loadedMusic.InitializeFromFile(audioEngine, filePath, ma_sound_flags.stream);
                if (loadingResult == ma_result.success)
                {
                    loadedMusic.SetLooping(true);
                    loadedMusic.SetSpatializationEnabled(false);
                    loadedMusic.SetVolume(MusicVolume);
                    musicSound = loadedMusic;
                    hasMusicFailure = false;
                }
                else
                {
                    loadedMusic.Dispose();
                    LogAudioResult(loadingResult, "Load music");
                }
            }
            else
            {
                LogMissingAudio(filePath);
            }
        }

        public static void PlayConquestSound()
        {
            lock (SyncRoot)
            {
                bool canPlayConquest = isRunning && preferences.ConquestSoundsEnabled;
                if (canPlayConquest && !hasConquestFailure)
                {
                    if (EnsureEngine())
                    {
                        StartConquestSound();
                    }
                }
            }
        }

        private static void StartConquestSound()
        {
            if (conquestSound == null)
            {
                LoadConquestSound();
            }
            if (conquestSound != null)
            {
                LogAudioResult(conquestSound.Stop(), "Stop previous conquest sound");
                conquestSound.SeekToPCMFrame(StartFrame);
                ma_result playbackResult = conquestSound.Start();
                hasConquestFailure = playbackResult != ma_result.success;
                LogAudioResult(playbackResult, "Play conquest sound");
            }
        }

        private static void LoadConquestSound()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, ConquestSoundPath);
            hasConquestFailure = true;
            if (File.Exists(filePath) && audioEngine != null)
            {
                MaSound loadedConquest = new MaSound();
                ma_result loadingResult = loadedConquest.InitializeFromFile(
                    audioEngine, filePath, ma_sound_flags.decode);
                if (loadingResult == ma_result.success)
                {
                    loadedConquest.SetSpatializationEnabled(false);
                    loadedConquest.SetVolume(ConquestVolume);
                    conquestSound = loadedConquest;
                    hasConquestFailure = false;
                }
                else
                {
                    loadedConquest.Dispose();
                    LogAudioResult(loadingResult, "Load conquest sound");
                }
            }
            else
            {
                LogMissingAudio(filePath);
            }
        }

        private static void LogAudioResult(ma_result operationResult, string operation)
        {
            if (operationResult != ma_result.success)
            {
                string message = string.Format(AudioFailureFormat, operation, operationResult);
                JsonLogger.Error(new InvalidOperationException(message), message);
            }
        }

        private static void LogMissingAudio(string filePath)
        {
            string message = string.Format(MissingAudioFormat, filePath);
            JsonLogger.Error(new FileNotFoundException(message, filePath), message);
        }

        public static void Shutdown()
        {
            lock (SyncRoot)
            {
                isRunning = false;
                if (musicSound != null)
                {
                    musicSound.Dispose();
                    musicSound = null;
                }
                if (conquestSound != null)
                {
                    conquestSound.Dispose();
                    conquestSound = null;
                }
                if (audioEngine != null)
                {
                    audioEngine.Dispose();
                    audioEngine = null;
                }
                selectedMusicPath = MenuMusicPath;
                hasEngineFailure = false;
                hasMusicFailure = false;
                hasConquestFailure = false;
            }
        }
    }
}
