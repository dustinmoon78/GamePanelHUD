#if !UNITY_EDITOR

using BepInEx;
using BepInEx.Unity.IL2CPP;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using SettingsModel = GamePanelHUDGrenade.Models.SettingsModel;

namespace GamePanelHUDGrenade
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudgrenade", "GamePanelHUDGrenade", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.gamepanelhudcore", ">=5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"localized\grenade")]
    public class GamePanelHUDGrenadePlugin : BasePlugin
    {
        public override void Load()
        {
            SettingsModel.Create(Config);

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(GamePanelHUDGrenadePlugin).Assembly, Log);

            foreach (var value in HUDCoreModel.Instance.LoadHUD("gamepanelgrenadehud.bundle", "GamePanelGrenadeHUD")
                         .Init.Values)
            {
                value.ReplaceAllFont(EFTFontHelper.BenderNormal);
            }
        }
    }
}

#endif