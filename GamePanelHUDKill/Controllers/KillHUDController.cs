using System;
using GamePanelHUDCore.Models;
using GamePanelHUDKill.Models;
using KmyTarkovUtils;
using UnityEngine;
using SettingsModel = GamePanelHUDKill.Models.SettingsModel;

namespace GamePanelHUDKill.Controllers
{
    public class KillHUDController : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public KillHUDController(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var hudCoreModel = HUDCoreModel.Instance;
            var killHUDModel = KillHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            var hasPlayer = hudCoreModel.HasPlayer;

            killHUDModel.KillHUDSw =
                hudCoreModel.AllHUDSw && hasPlayer && settingsModel.KeyKillHUDSw.Value;
            killHUDModel.ExpHUDSw = hudCoreModel.AllHUDSw && hasPlayer && settingsModel.KeyExpHUDSw.Value;

            if (!hasPlayer)
            {
                killHUDModel.KillCount = 0;
            }
        }
    }
}