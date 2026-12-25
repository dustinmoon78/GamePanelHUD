#if !UNITY_EDITOR

using EFT.Ballistics;
using GamePanelHUDHit.Models;

namespace GamePanelHUDHit
{
    public partial class GamePanelHUDHitPlugin
    {
        /// <summary>
        ///     The result is the damage that ArmorComponent.ApplyDurabilityDamage got, 0 if the armor wasn't damaged
        /// </summary>
        private static void ApplyDamage(DamageInfo damageInfo, float __result)
        {
            if (__result > 0)
            {
                ArmorModel.Instance.Set(damageInfo, __result);
            }
        }
    }
}

#endif