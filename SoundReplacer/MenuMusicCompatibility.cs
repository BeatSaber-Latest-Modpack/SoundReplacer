using System.Linq;
using IPA.Loader;

namespace SoundReplacer
{
    /// <summary>
    /// Detects other mods that replace the menu music. When one of them is loaded,
    /// SoundReplacer's own menu music feature is turned off so the two don't fight over it.
    /// </summary>
    internal static class MenuMusicCompatibility
    {
        private static readonly string[] ConflictingPluginIds =
        {
            "Custom Menu Music",
            "BeatSaberPlus_MenuMusic"
        };

        private static bool _resolved;
        private static string? _conflictingPluginName;

        /// <summary>
        /// Name of the loaded mod that handles menu music, or null if there is none.
        /// </summary>
        public static string? ConflictingPluginName
        {
            get
            {
                if (!_resolved)
                {
                    _conflictingPluginName = PluginManager.EnabledPlugins
                        .FirstOrDefault(p => ConflictingPluginIds.Contains(p.Id))?.Name;
                    _resolved = true;
                }

                return _conflictingPluginName;
            }
        }

        public static bool IsMenuMusicEnabled => ConflictingPluginName == null;
    }
}
