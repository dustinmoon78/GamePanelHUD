#if !UNITY_EDITOR

using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using GamePanelHUDCore.Models;
using UnityEngine;

namespace GamePanelHUDHit
{
    public partial class GamePanelHUDHitPlugin
    {
        private static readonly EBodyPart[] BodyParts =
        {
            EBodyPart.Head, EBodyPart.Chest, EBodyPart.Stomach, EBodyPart.LeftArm, EBodyPart.RightArm,
            EBodyPart.LeftLeg, EBodyPart.RightLeg
        };

        /// <summary>
        ///     The result is null if the target was already dead
        /// </summary>
        private static void CoopApplyShot(Player __instance, DamageInfo damageInfo, EBodyPart bodyPartType,
            PlayerHitInfo __result)
        {
            if (__result == null)
                return;

            if ((damageInfo.Player?.iPlayer as Player) != HUDCoreModel.Instance.YourPlayer)
                return;

            BaseApplyDamageInfo(damageInfo, bodyPartType,
                !IsLethal(__instance.HealthController, bodyPartType, damageInfo.Damage));
        }

        /// <summary>
        ///     Observed players only get their new health from the network later, so this computes whether the damage
        ///     kills, by the rules of ActiveHealthController.ApplyDamage. Don't apply it to a copy of the health
        ///     controller instead, Fika's sends every change over the network
        /// </summary>
        private static bool IsLethal(IHealthController healthController, EBodyPart bodyPart, float damage)
        {
            //The target can't take damage
            if (healthController.DamageCoeff <= 0f)
                return false;

            var current = healthController.GetBodyPartHealth(bodyPart).Current;

            if (damage >= current && (bodyPart == EBodyPart.Head || bodyPart == EBodyPart.Chest))
                return true;

            var overDamage = Mathf.Max(0f, damage - current);

            var otherMaximum = 0f;
            foreach (var otherPart in BodyParts)
            {
                if (IsOtherPart(otherPart))
                {
                    otherMaximum += healthController.GetBodyPartHealth(otherPart).Maximum;
                }
            }

            var globalConfiguration = Singleton<GlobalConfiguration>.Instance;

            overDamage *= globalConfiguration.OverDamageFactor[bodyPart];

            var remaining = Mathf.Max(0f, current - damage);
            foreach (var otherPart in BodyParts)
            {
                if (!IsOtherPart(otherPart))
                    continue;

                var health = healthController.GetBodyPartHealth(otherPart);

                var left = health.Current - overDamage * health.Maximum / otherMaximum *
                    globalConfiguration.Health.ProfileHealthSettings.BodyPartsSettings[otherPart]
                        .OverDamageReceivedMultiplier;

                if (left <= 0f && (otherPart == EBodyPart.Head || otherPart == EBodyPart.Chest))
                    return true;

                remaining += Mathf.Max(0f, left);
            }

            return remaining <= 0f;

            bool IsOtherPart(EBodyPart part)
            {
                return part != bodyPart && !healthController.IsBodyPartDestroyed(part);
            }
        }
    }
}

#endif