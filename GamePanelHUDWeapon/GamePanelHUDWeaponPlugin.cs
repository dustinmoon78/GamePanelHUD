#if !UNITY_EDITOR

using BepInEx;
using BepInEx.Unity.IL2CPP;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using SettingsModel = GamePanelHUDWeapon.Models.SettingsModel;

namespace GamePanelHUDWeapon
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudweapon", "GamePanelHUDWeapon", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.gamepanelhudcore", ">=5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"localized\weapon")]
    public class GamePanelHUDWeaponPlugin : BasePlugin
    {
        public override void Load()
        {
            SettingsModel.Create(Config);

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(GamePanelHUDWeaponPlugin).Assembly, Log);

            foreach (var value in HUDCoreModel.Instance.LoadHUD("gamepanelweaponhud.bundle", "GamePanelWeaponHUD")
                         .Init.Values)
            {
                value.ReplaceAllFont(EFTFontHelper.BenderNormal);
            }
        }
    }
}

#endif