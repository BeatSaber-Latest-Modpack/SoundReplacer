using System;
using System.IO;
using System.Linq;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;
using BeatSaberMarkupLanguage;
using IPA.Utilities;
using SoundReplacer.Patches;
using Zenject;

namespace SoundReplacer.UI
{
    [ViewDefinition("SoundReplacer.SettingsView.bsml")]
    [HotReload(RelativePathToLayout = "SettingsView.bsml")]
    internal class SettingsViewController : BSMLAutomaticViewController
    {
        private SongPreviewPlayer _songPreviewPlayer = null!;
        private PluginConfig _config = null!;
        private MenuMusicPatches? _menuMusicPatches;
        private BasicUIAudioManager _basicUIAudioManager = null!;

        [Inject]
        private void Construct(SongPreviewPlayer songPreviewPlayer, PluginConfig config, [InjectOptional] MenuMusicPatches? menuMusicPatches)
        {
            _songPreviewPlayer = songPreviewPlayer;
            _config = config;
            _menuMusicPatches = menuMusicPatches;
        }

        private void Awake()
        {
            _basicUIAudioManager = BeatSaberUI.BasicUIAudioManager;
        }

        public void RefreshSoundList()
        {
            try
            {
                var directoryInfo = new DirectoryInfo(Path.Combine(UnityGame.UserDataPath, nameof(SoundReplacer)));
                directoryInfo.Create();
                SoundList = SoundLoader.DefaultSounds
                    .Concat(directoryInfo
                        .EnumerateFiles("*", SearchOption.AllDirectories)
                        .Where(f => f.Extension is ".ogg" or ".mp3" or ".wav")
                        .Select(f => f.Name))
                    .ToArray();

                NotifyPropertyChanged(nameof(SoundList));
            }
            catch (Exception ex)
            {
                Plugin.Log.Error($"Could not load sounds. {ex}");
            }
        }

        [UIValue("sound-list")]
        protected string[] SoundList { get; private set; } = SoundLoader.DefaultSounds;

        [UIValue("good-hitsound")]
        protected string SettingCurrentGoodHitSound
        {
            get => _config.CutSound;
            set => _config.CutSound = value;
        }

        [UIValue("bad-hitsound")]
        protected string SettingCurrentBadHitSound
        {
            get => _config.BadCutSound;
            set => _config.BadCutSound = value;
        }

        [UIValue("menu-music")]
        protected string SettingCurrentMenuMusic
        {
            get => _config.MenuMusic;
            set
            {
                if (_menuMusicPatches == null)
                {
                    return;
                }

                _config.MenuMusic = value;
                _menuMusicPatches.ApplyMenuMusic();
                _songPreviewPlayer.CrossfadeToDefault();
            }
        }

        [UIValue("menu-music-enabled")]
        protected bool MenuMusicEnabled => MenuMusicCompatibility.IsMenuMusicEnabled;

        [UIValue("menu-music-disabled")]
        protected bool MenuMusicDisabled => !MenuMusicCompatibility.IsMenuMusicEnabled;

        [UIValue("menu-music-notice")]
        protected string MenuMusicNotice =>
            $"Menu music is disabled because {MenuMusicCompatibility.ConflictingPluginName} is installed and already replaces it.";

        [UIValue("menu-music-notice-hint")]
        protected string MenuMusicNoticeHint =>
            $"Two mods replacing the menu music at the same time conflict, and {MenuMusicCompatibility.ConflictingPluginName} would override this setting anyway. " +
            "Your SoundReplacer menu music choice is kept, and comes back if you remove that mod.";

        [UIValue("click-sound")]
        protected string SettingCurrentClickSound
        {
            get => _config.ClickSound;
            set
            {
                _config.ClickSound = value;
                _basicUIAudioManager.Start();
            }
        }

        [UIValue("success-sound")]
        protected string SettingCurrentSuccessSound
        {
            get => _config.LevelClearedSound;
            set => _config.LevelClearedSound = value;
        }

        [UIValue("fail-sound")]
        protected string SettingCurrentFailSound
        {
            get => _config.LevelFailedSound;
            set => _config.LevelFailedSound = value;
        }
    }
}
