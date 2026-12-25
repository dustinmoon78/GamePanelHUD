using System;
using GamePanelHUDCompass.Models;
using GamePanelHUDCore.Models;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using UnityEngine;
using SettingsModel = GamePanelHUDCompass.Models.SettingsModel;

namespace GamePanelHUDCompass.Views
{
    public class CompassHUDView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public CompassHUDView(IntPtr ptr) : base(ptr)
        {
        }

        [Il2CppFieldName(nameof(compassUIView))] private Il2CppReferenceField<CompassUIView> compassUIView;

        private RectTransform _rectTransform;

        private CanvasGroup _compassGroup;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();

            _compassGroup = compassUIView.Value.GetComponent<CanvasGroup>();
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var compassUIView = this.compassUIView.Value;

            var compassHUDModel = CompassHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            _compassGroup.alpha = settingsModel.KeyImmersiveCompass.Value
                ? compassHUDModel.Compass.CompassState ? 1 : 0
                : 1;

            _rectTransform.anchoredPosition = settingsModel.KeyAnchoredPosition.Value;
            _rectTransform.sizeDelta = compassHUDModel.Compass.SizeDelta;
            _rectTransform.localScale = settingsModel.KeyLocalScale.Value;

            compassUIView.gameObject.SetActive(compassHUDModel.CompassHUDSw);
            compassUIView.angleHUDSw = settingsModel.KeyAngleHUDSw.Value;

            compassUIView.angleNum = compassHUDModel.Compass.Angle;
            compassUIView.compassX = compassHUDModel.Compass.CompassX;

            compassUIView.arrowColor = settingsModel.KeyArrowColor.Value;
            compassUIView.azimuthsColor = settingsModel.KeyAzimuthsColor.Value;
            compassUIView.azimuthsAngleColor = settingsModel.KeyAzimuthsAngleColor.Value;
            compassUIView.directionColor = settingsModel.KeyDirectionColor.Value;
            compassUIView.angleColor = settingsModel.KeyAngleColor.Value;

            compassUIView.azimuthsAngleStyles = settingsModel.KeyAzimuthsAngleStyles.Value;
            compassUIView.directionStyles = settingsModel.KeyDirectionStyles.Value;
            compassUIView.angleStyles = settingsModel.KeyAngleStyles.Value;
        }
    }
}