using System;
using GamePanelHUDCompass.Models;
using GamePanelHUDCore.Models;
using KmyTarkovApi;
using KmyTarkovUtils;
using UnityEngine;
using SettingsModel = GamePanelHUDCompass.Models.SettingsModel;

namespace GamePanelHUDCompass.Controllers
{
    public class CompassFireHUDController : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public CompassFireHUDController(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var hudCoreModel = HUDCoreModel.Instance;
            var compassHUDModel = CompassHUDModel.Instance;
            var compassFireHUDModel = CompassFireHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            compassFireHUDModel.CompassFireHUDSw =
                compassHUDModel.CompassHUDSw && settingsModel.KeyCompassFireHUDSw.Value;

            if (!hudCoreModel.HasPlayer)
                return;

            compassFireHUDModel.CompassFire.NorthVector = EFTGlobal.LevelSettings.NorthVector;

            compassFireHUDModel.CompassFire.CameraPosition = compassHUDModel.CamTransform.position;

            compassFireHUDModel.CompassFire.PlayerRight = compassHUDModel.CamTransform.right;
        }
    }
}