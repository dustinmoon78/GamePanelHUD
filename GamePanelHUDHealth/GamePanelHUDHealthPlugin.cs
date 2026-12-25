#if !UNITY_EDITOR

using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using static KmyTarkovApi.EFTHelpers;
using SettingsModel = GamePanelHUDHealth.Models.SettingsModel;

namespace GamePanelHUDHealth
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudhealth", "GamePanelHUDHealth", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.gamepanelhudcore", ">=5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"localized\health")]
    public partial class GamePanelHUDHealthPlugin : BasePlugin
    {
        private static ManualLogSource _logSource;

        public override void Load()
        {
            _logSource = Log;

            SettingsModel.Create(Config);

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(GamePanelHUDHealthPlugin).Assembly, Log);

            foreach (var value in HUDCoreModel.Instance.LoadHUD("gamepanelhealthhud.bundle", "GamePanelHealthHUD")
                         .Init.Values)
            {
                value.ReplaceAllFont(EFTFontHelper.BenderNormal);
            }

            _MainMenuControllerClassHelper.Execute.Add(this, nameof(Execute));
        }
    }
}

#endif