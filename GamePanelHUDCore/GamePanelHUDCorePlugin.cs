#if !UNITY_EDITOR

using BepInEx;
using BepInEx.Unity.IL2CPP;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using SPTushonka.Reflection.Il2Cpp;

namespace GamePanelHUDCore
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudcore", "GamePanelHUDCore", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.kmytarkovapi", ">=3.0.0")]
    //Only 5.0.x support
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"..\localized\core")]
    public class GamePanelHUDCorePlugin : BasePlugin
    {
        public override void Load()
        {
            SettingsModel.Create(Config);

            Il2CppInjection.RegisterAll(typeof(GamePanelHUDCorePlugin).Assembly, Log);

            HUDCoreModel.Create();
        }
    }
}

#endif