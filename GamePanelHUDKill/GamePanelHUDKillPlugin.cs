#if !UNITY_EDITOR
using BepInEx;
using BepInEx.Unity.IL2CPP;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using GamePanelHUDKill.Models;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using static KmyTarkovApi.EFTHelpers;
using SettingsModel = GamePanelHUDKill.Models.SettingsModel;

namespace GamePanelHUDKill
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudkill", "GamePanelHUDKill", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.gamepanelhudcore", ">=5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"localized\kill")]
    public partial class GamePanelHUDKillPlugin : BasePlugin
    {
        public override void Load()
        {
            SettingsModel.Create(Config);

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(GamePanelHUDKillPlugin).Assembly, Log);

            var hudCoreModel = HUDCoreModel.Instance;
            var killHUDModel = KillHUDModel.Instance;

            var prefabs = hudCoreModel.LoadHUD("gamepanelkillhud.bundle", "GamePanelKillHUD");

            foreach (var value in prefabs.Init.Values)
            {
                value.ReplaceAllFont(EFTFontHelper.BenderNormal);
            }

            killHUDModel.ScreenRect = hudCoreModel.GamePanelHUDPublic.GetComponent<RectTransform>();
            killHUDModel.KillPrefab = prefabs.Asset["Kill"].ReplaceAllFont(EFTFontHelper.BenderNormal);

            _PlayerHelper.OnBeenKilledByAggressor.Add(this, nameof(OnBeenKilledByAggressor));
        }
    }
}

#endif