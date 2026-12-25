#if !UNITY_EDITOR

using EFT;
using GamePanelHUDCore.Models;
using EFT.Ballistics;

namespace GamePanelHUDHit
{
    public partial class GamePanelHUDHitPlugin
    {
        private static void ApplyDamageInfo(Player __instance, DamageInfo damageInfo, EBodyPart bodyPartType)
        {
            if ((damageInfo.Player?.iPlayer as Player) != HUDCoreModel.Instance.YourPlayer)
                return;

            BaseApplyDamageInfo(damageInfo, bodyPartType, __instance.HealthController.IsAlive);
        }
    }
}

#endif