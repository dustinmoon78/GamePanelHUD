#if !UNITY_EDITOR

using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT.Airdrop;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using GamePanelHUDCompass.Models;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using KmyTarkovApi;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using static KmyTarkovApi.EFTHelpers;
using SettingsModel = GamePanelHUDCompass.Models.SettingsModel;

namespace GamePanelHUDCompass
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudcompass", "GamePanelHUDCompass", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.gamepanelhudcore", ">=5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"localized\compass")]
    public partial class GamePanelHUDCompassPlugin : BasePlugin
    {
        /// <summary>静态日志入口——控制器与构建器都是静态方法，需要能打日志</summary>
        internal static ManualLogSource LogSource;

        public override void Load()
        {
            SettingsModel.Create(Config);

            LogSource = Log;

            // 区域表拉取跑在后台线程，日志源在这里注入，失败时才能看到原因
            VisitApi.VisitZoneClient.Log = Log;

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(GamePanelHUDCompassPlugin).Assembly, Log);

            var prefabs = HUDCoreModel.Instance.LoadHUD("gamepanelcompasshud.bundle", "GamePanelCompassHUD");

            foreach (var value in prefabs.Init.Values)
            {
                value.ReplaceAllFont(EFTFontHelper.BenderNormal);
            }

            CompassHUDModel.Instance.ScreenRect =
                HUDCoreModel.Instance.GamePanelHUDPublic.GetComponent<RectTransform>();

            CompassFireHUDModel.Instance.FirePrefab = prefabs.Asset["Fire"].ReplaceAllFont(EFTFontHelper.BenderNormal);

            CompassStaticHUDModel.Instance.StaticPrefab =
                prefabs.Asset["Point"].ReplaceAllFont(EFTFontHelper.BenderNormal);

            _FirearmControllerHelper.InitiateShot.Add(this, nameof(InitiateShot));
            _PlayerHelper.OnDead.Add(this, nameof(OnDead));
            _PlayerHelper.SetPropVisibility.Add(this, nameof(SetPropVisibility));

            _AirdropLogicClassHelper.RaycastGround.Add(this, nameof(RaycastGround));

            _AbstractQuestControllerClassHelper.OnConditionValueChanged.Add(this, nameof(OnConditionValueChanged));
        }

        private static void GetNameDescriptionKey(AirdropSynchronizableObject boxSync, out string nameKey,
            out string descriptionKey)
        {
            switch (boxSync.AirdropType)
            {
                case EAirdropType.Common:
                    nameKey = "6223349b3136504a544d1608 Name";
                    descriptionKey = "6223349b3136504a544d1608 Description";
                    break;
                case EAirdropType.Supply:
                    nameKey = "622334fa3136504a544d160c Name";
                    descriptionKey = "622334fa3136504a544d160c Description";
                    break;
                case EAirdropType.Medical:
                    nameKey = "622334c873090231d904a9fc Name";
                    descriptionKey = "622334c873090231d904a9fc Description";
                    break;
                case EAirdropType.Weapon:
                    nameKey = "6223351bb5d97a7b2c635ca7 Name";
                    descriptionKey = "6223351bb5d97a7b2c635ca7 Description";
                    break;
                default:
                    nameKey = "Unknown";
                    descriptionKey = "Unknown";
                    break;
            }
        }

        private static void ShowAirdrop(Vector3 position, string nameKey, string descriptionKey,
            LootableContainer container)
        {
            var compassStaticHUDModel = CompassStaticHUDModel.Instance;

            var controller = container.ItemOwner;

            var item = (SearchableItem)controller.RootItem;

            var staticModel = new StaticModel
            {
                Id = $"Airdrop_{compassStaticHUDModel.AirdropCount++}",
                Where = position,
                NameKey = nameKey,
                DescriptionKey = descriptionKey,
                InfoType = StaticModel.Type.Airdrop,
                Requirements = new Func<bool>[]
                {
                    () => EFTGlobal.Player.SearchController.IsSearched(item)
                }
            };

            compassStaticHUDModel.ShowStatic(staticModel);
        }
    }
}

#endif