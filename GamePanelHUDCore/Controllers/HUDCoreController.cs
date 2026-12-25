using System;
using GamePanelHUDCore.Models;
using UnityEngine;

namespace GamePanelHUDCore.Controllers
{
    public class HUDCoreController : MonoBehaviour
    {
        public HUDCoreController(IntPtr ptr) : base(ptr)
        {
        }

        public void Update()
        {
            var hudCoreModel = HUDCoreModel.Instance;

            bool allHUDSw;
            //All HUD always display 
            if (SettingsModel.Instance.KeyAllHUDAlways.Value)
            {
                allHUDSw = true;
            }
            //All HUD display 
            else if (hudCoreModel.HasPlayer)
            {
                //The player exists before the battle screen is shown for the first time
                var battleUIScreen = hudCoreModel.YourEftBattleUIScreen;

                allHUDSw = battleUIScreen != null && battleUIScreen.gameObject.activeSelf;
            }
            else
            {
                allHUDSw = false;
            }

            hudCoreModel.AllHUDSw = allHUDSw;

            hudCoreModel.UpdateManger.Update();
        }
    }
}