#if !UNITY_EDITOR

using System;
using System.Threading.Tasks;
using EFT;
using GamePanelHUDHealth.Models;
using SPTushonka.Reflection.Il2Cpp;

namespace GamePanelHUDHealth
{
    public partial class GamePanelHUDHealthPlugin
    {
        private static async void Execute(Il2CppSystem.Threading.Tasks.Task<MainMenuShowOperation> __result)
        {
            //No task if another mod skipped the original method
            if (__result == null)
                return;

            //An exception in an async void method would close the game
            try
            {
                var mainMenuControllerClass = await __result.AsManaged();

                HealthHUDModel.Instance.HealthController = mainMenuControllerClass.HealthController;
            }
            catch (TaskCanceledException)
            {
            }
            catch (Exception ex)
            {
                _logSource.LogError(ex);
            }
        }
    }
}

#endif
