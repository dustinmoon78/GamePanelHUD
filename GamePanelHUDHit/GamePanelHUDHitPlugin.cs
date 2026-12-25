#if !UNITY_EDITOR

using BepInEx;
using BepInEx.Unity.IL2CPP;
using GamePanelHUDCore.Attributes;
using GamePanelHUDCore.Models;
using GamePanelHUDHit.Models;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using static KmyTarkovApi.EFTHelpers;
using SettingsModel = GamePanelHUDHit.Models.SettingsModel;
using EFT.Ballistics;

namespace GamePanelHUDHit
{
    [BepInPlugin("com.kmyuhkyuk.gamepanelhudhit", "GamePanelHUDHit", "5.0.0")]
    [BepInDependency("com.kmyuhkyuk.gamepanelhudcore", ">=5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    [EFTConfigurationPluginAttributes("https://hub.sp-tarkov.com/files/file/652-game-panel-hud", @"localized\hit")]
    public partial class GamePanelHUDHitPlugin : BasePlugin
    {
        public override void Load()
        {
            SettingsModel.Create(Config);

            //The bundle contains components of this assembly, Unity only finds them when they are registered before
            Il2CppInjection.RegisterAll(typeof(GamePanelHUDHitPlugin).Assembly, Log);

            var hudCoreModel = HUDCoreModel.Instance;

            foreach (var value in hudCoreModel.LoadHUD("gamepanelhithud.bundle", "GamePanelHitHUD").Init.Values)
            {
                value.ReplaceAllFont(EFTFontHelper.BenderNormal);
            }

            HitHUDModel.Instance.ScreenRect = hudCoreModel.GamePanelHUDPublic.GetComponent<RectTransform>();

            _PlayerHelper.ApplyDamageInfo.Add(this, nameof(ApplyDamageInfo));
            _ArmorComponentHelper.ApplyDamage.Add(this, nameof(ApplyDamage));

            //Coop, the first one runs when this client is the host, the second one when it isn't
            _PlayerHelper.ObservedCoopApplyShot?.Add(this, nameof(CoopApplyShot));
            _PlayerHelper.ObservedCoopApplyClientShot?.Add(this, nameof(CoopApplyShot));
        }

        private static void BaseApplyDamageInfo(DamageInfo damageInfo, EBodyPart bodyPartType, bool isAlive)
        {
            var armorModel = ArmorModel.Instance;

            float armorDamage;
            bool hasArmorHit;
            if (armorModel.Activate)
            {
                armorDamage = armorModel.Damage;
                hasArmorHit = true;

                armorModel.Reset();
            }
            else
            {
                armorDamage = 0;
                hasArmorHit = false;
            }

            HitModel.Hit hitType;
            if (isAlive)
            {
                hitType = hasArmorHit ? HitModel.Hit.HasArmorHit : HitModel.Hit.OnlyHp;
            }
            else
            {
                hitType = HitModel.Hit.Dead;
            }

            var info = new HitModel
            {
                Damage = damageInfo.Damage,
                DamagePart = bodyPartType,
                HitPoint = damageInfo.HitPoint,
                ArmorDamage = armorDamage,
                HasArmorHit = hasArmorHit,
                HitType = hitType,
                HitDirection = damageInfo.Direction
            };

            HitHUDModel.Instance.ShowHit(info);
        }
    }
}

#endif