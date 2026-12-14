using System;
using SiraUtil.Affinity;
using UnityEngine;
using Zenject;

namespace SoundReplacer.Patches
{
    internal class MenuMusicPatches : IAffinity, IInitializable, IDisposable
    {
        private readonly SongPreviewPlayer _songPreviewPlayer;
        private readonly SoundLoader _soundLoader;
        private readonly PluginConfig _config;

        private readonly AudioClip _originalMenuMusic;
        private readonly AudioClip _originalLobbyMusic;
        private AudioClip? _menuMusic;
        private string? _loadedMenuMusicId;

        private MenuMusicPatches(SongPreviewPlayer songPreviewPlayer, GameServerLobbyFlowCoordinator lobbyFlowCoordinator, SoundLoader soundLoader, PluginConfig config)
        {
            _songPreviewPlayer = songPreviewPlayer;
            _soundLoader = soundLoader;
            _config = config;
            _originalMenuMusic = songPreviewPlayer.defaultAudioClip;
            _originalLobbyMusic = lobbyFlowCoordinator._ambienceAudioClip;
        }

        public void Initialize()
        {
            // SongPreviewPlayer.OnEnable may already have run before this patch was installed,
            // so apply the replacement before its delayed crossfade to the default clip kicks in.
            ApplyMenuMusic();
        }

        public void Dispose()
        {
            _soundLoader.Unload(SoundType.Menu);
        }

        public void ApplyMenuMusic()
        {
            _songPreviewPlayer._defaultAudioClip = _config.MenuMusic switch
            {
                SoundLoader.NoSoundID => SoundLoader.Empty,
                SoundLoader.DefaultSoundID => _originalMenuMusic,
                _ => LoadMenuMusic()
            };
        }

        private AudioClip LoadMenuMusic()
        {
            // OnEnable runs every time the menu is re-entered, so only load when the selection changed.
            if (_menuMusic == null || _loadedMenuMusicId != _config.MenuMusic)
            {
                _menuMusic = _soundLoader.Load(_menuMusic, SoundType.Menu);
                _loadedMenuMusicId = _config.MenuMusic;
            }

            return _menuMusic;
        }

        // SongPreviewPlayer.Start was removed; OnEnable now starts the crossfade to the default clip.
        [AffinityPatch(typeof(SongPreviewPlayer), nameof(SongPreviewPlayer.OnEnable))]
        [AffinityPrefix]
        private void ReplaceMenuMusic()
        {
            ApplyMenuMusic();
        }

        [AffinityPatch(typeof(SongPreviewPlayer), nameof(SongPreviewPlayer.CrossfadeToNewDefault))]
        [AffinityPrefix]
        private bool PreventExternalDefaultMenuMusic(AudioClip audioClip)
        {
            // If there is no custom sound in use, use the new default.
            if (_songPreviewPlayer.defaultAudioClip != _menuMusic && _songPreviewPlayer.defaultAudioClip != SoundLoader.Empty)
            {
                return true;
            }

            // If the new default is the default menu music, cancel the method.
            return audioClip != _originalMenuMusic && audioClip != _originalLobbyMusic;
        }
    }
}