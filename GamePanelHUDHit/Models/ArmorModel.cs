#if !UNITY_EDITOR

using System;
using EFT;
using GamePanelHUDCore.Models;
using EFT.Ballistics;

namespace GamePanelHUDHit.Models
{
    internal class ArmorModel
    {
        private static readonly Lazy<ArmorModel> Lazy = new Lazy<ArmorModel>(() => new ArmorModel());

        public static ArmorModel Instance => Lazy.Value;

        public bool Activate;

        public float Damage;

        private ArmorModel()
        {
        }

        public void Set(DamageInfo damageInfo, float armorDamage)
        {
            if ((damageInfo.Player?.iPlayer as Player) != HUDCoreModel.Instance.YourPlayer)
                return;

            Damage = armorDamage;
            Activate = true;
        }

        public void Reset()
        {
            Damage = 0;
            Activate = false;
        }
    }
}

#endif