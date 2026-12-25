using System;
using GamePanelHUDCore.Models;
using GamePanelHUDHit.Models;
using KmyTarkovUtils;
using UnityEngine;
using SettingsModel = GamePanelHUDHit.Models.SettingsModel;

namespace GamePanelHUDHit.Controllers
{
    public class HitHUDController : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public HitHUDController(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var hudCoreModel = HUDCoreModel.Instance;
            var hitHUDModel = HitHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            var hasPlayer = hudCoreModel.HasPlayer;

            hitHUDModel.HitHUDSw = hudCoreModel.AllHUDSw && hasPlayer && settingsModel.KeyHitHUDSw.Value;

            if (!hasPlayer)
            {
                ArmorModel.Instance.Reset();
            }
        }
    }
}