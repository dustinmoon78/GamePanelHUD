using System;
using GamePanelHUDCore.Models;
using GamePanelHUDHealth.Models;
using KmyTarkovApi;
using KmyTarkovUtils;
using UnityEngine;
using static KmyTarkovApi.EFTHelpers;
using SettingsModel = GamePanelHUDHealth.Models.SettingsModel;

namespace GamePanelHUDHealth.Controllers
{
    public class HealthHUDController : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public HealthHUDController(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var hudCoreModel = HUDCoreModel.Instance;
            var healthHUDModel = HealthHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            var hasPlayer = hudCoreModel.HasPlayer;

            healthHUDModel.HealthHUDSw = hudCoreModel.AllHUDSw && healthHUDModel.HealthController != null &&
                                         hasPlayer &&
                                         settingsModel.KeyHealthHUDSw.Value;

            if (hasPlayer)
            {
                healthHUDModel.HealthController = EFTGlobal.HealthController;
            }

            var healthController = healthHUDModel.HealthController;

            if (healthController == null)
                return;

            var health = healthHUDModel.Health;

            health.Head =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.Head);
            health.Chest =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.Chest);
            health.Stomach =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.Stomach);
            health.LeftArm =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.LeftArm);
            health.RightArm =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.RightArm);
            health.LeftLeg =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.LeftLeg);
            health.RightLeg =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.RightLeg);
            health.Common =
                _HealthControllerHelper.GetBodyPartHealth(healthController, EBodyPart.Common);

            health.Hydration = _HealthControllerHelper.RefHydration.GetValue(healthController);
            health.Energy = _HealthControllerHelper.RefEnergy.GetValue(healthController);

            health.HealthRate = healthController.HealthRate;
            health.HydrationRate = healthController.HydrationRate;
            health.EnergyRate = healthController.EnergyRate;
        }
    }
}