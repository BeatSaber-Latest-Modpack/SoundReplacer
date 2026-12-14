using SoundReplacer.Patches;
using SoundReplacer.UI;
using Zenject;

namespace SoundReplacer.Installers
{
    internal class MenuInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.Bind<SettingsViewController>().FromNewComponentAsViewController().AsSingle();
            Container.Bind<UI.SettingsFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle();
            Container.BindInterfacesTo<MenuButtonManager>().AsSingle();

            Container.BindInterfacesTo<ClickSoundPatch>().AsSingle();
            if (MenuMusicCompatibility.IsMenuMusicEnabled)
            {
                Container.BindInterfacesAndSelfTo<MenuMusicPatches>().AsSingle();
            }
            else
            {
                Plugin.Log.Info($"{MenuMusicCompatibility.ConflictingPluginName} is installed, menu music replacement is disabled.");
            }
            Container.BindInterfacesTo<LevelClearedSoundPatch>().AsSingle();
        }
    }
}
