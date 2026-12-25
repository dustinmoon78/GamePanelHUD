using System;
using GamePanelHUDCore.Models;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamePanelHUDCompass.Views
{
    public class CompassUIView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public CompassUIView(IntPtr ptr) : base(ptr)
        {
        }

        public bool angleHUDSw;

        public float angleNum;

        public float compassX;

        public Color azimuthsColor;

        public Color azimuthsAngleColor;

        public Color arrowColor;

        public Color directionColor;

        public Color angleColor;

        public FontStyles azimuthsAngleStyles;

        public FontStyles directionStyles;

        public FontStyles angleStyles;

        [Il2CppFieldName(nameof(arrow))] private Il2CppReferenceField<Image> arrow;

        [Il2CppFieldName(nameof(azimuthsRoot))] private Il2CppReferenceField<RectTransform> azimuthsRoot;

        [Il2CppFieldName(nameof(directionValue))] private Il2CppReferenceField<TMP_Text> directionValue;

        [Il2CppFieldName(nameof(angleValue))] private Il2CppReferenceField<TMP_Text> angleValue;

        [Il2CppFieldName(nameof(azimuths))] private Il2CppReferenceField<Image> azimuths;

        [Il2CppFieldName(nameof(azimuthsAngle))] private Il2CppReferenceField<TMP_Text> azimuthsAngle;

        [Il2CppFieldName(nameof(virtualLeftAzimuths))] private Il2CppReferenceField<Image> virtualLeftAzimuths;

        [Il2CppFieldName(nameof(virtualLeftAzimuthsAngle))] private Il2CppReferenceField<TMP_Text> virtualLeftAzimuthsAngle;

        [Il2CppFieldName(nameof(virtualRightAzimuths))] private Il2CppReferenceField<Image> virtualRightAzimuths;

        [Il2CppFieldName(nameof(virtualRightAzimuthsAngle))] private Il2CppReferenceField<TMP_Text> virtualRightAzimuthsAngle;

        private Transform _anglePanelTransform;

        private static readonly int MaskSoftnessX = Shader.PropertyToID("_MaskSoftnessX");

        private void Awake()
        {
            azimuthsAngle.Value.fontMaterial.SetFloat(MaskSoftnessX, 100);
            virtualLeftAzimuthsAngle.Value.fontMaterial.SetFloat(MaskSoftnessX, 100);
            virtualRightAzimuthsAngle.Value.fontMaterial.SetFloat(MaskSoftnessX, 100);

            _anglePanelTransform = directionValue.Value.transform.parent;
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        private void OnEnable()
        {
            HUDCoreModel.Instance.UpdateManger.Run(this);
        }

        private void OnDisable()
        {
            HUDCoreModel.Instance.UpdateManger.Stop(this);
        }

        public void CustomUpdate()
        {
            var arrow = this.arrow.Value;
            var azimuthsRoot = this.azimuthsRoot.Value;
            var directionValue = this.directionValue.Value;
            var angleValue = this.angleValue.Value;
            var azimuths = this.azimuths.Value;
            var azimuthsAngle = this.azimuthsAngle.Value;
            var virtualLeftAzimuths = this.virtualLeftAzimuths.Value;
            var virtualLeftAzimuthsAngle = this.virtualLeftAzimuthsAngle.Value;
            var virtualRightAzimuths = this.virtualRightAzimuths.Value;
            var virtualRightAzimuthsAngle = this.virtualRightAzimuthsAngle.Value;

            arrow.color = arrowColor;

            azimuths.color = azimuthsColor;

            azimuthsAngle.fontStyle = azimuthsAngleStyles;
            azimuthsAngle.color = azimuthsAngleColor;

            virtualLeftAzimuths.color = azimuthsColor;

            virtualLeftAzimuthsAngle.fontStyle = azimuthsAngleStyles;
            virtualLeftAzimuthsAngle.color = azimuthsAngleColor;

            virtualRightAzimuths.color = azimuthsColor;

            virtualRightAzimuthsAngle.fontStyle = azimuthsAngleStyles;
            virtualRightAzimuthsAngle.color = azimuthsAngleColor;

            azimuthsRoot.anchoredPosition = new Vector2(compassX, 0);

            string direction;
            if (angleNum >= 45 && angleNum < 90)
            {
                direction = "NE";
            }
            else if (angleNum >= 90 && angleNum < 135)
            {
                direction = "E";
            }
            else if (angleNum >= 135 && angleNum < 180)
            {
                direction = "SE";
            }
            else if (angleNum >= 180 && angleNum < 225)
            {
                direction = "S";
            }
            else if (angleNum >= 225 && angleNum < 270)
            {
                direction = "SW";
            }
            else if (angleNum >= 270 && angleNum < 315)
            {
                direction = "W";
            }
            else if (angleNum >= 315 && angleNum < 360)
            {
                direction = "NW";
            }
            else
            {
                direction = "N";
            }

            _anglePanelTransform.gameObject.SetActive(angleHUDSw);

            directionValue.fontStyle = directionStyles;
            directionValue.color = directionColor;
            directionValue.text = direction;

            angleValue.fontStyle = angleStyles;
            angleValue.color = angleColor;
            angleValue.text = ((int)angleNum).ToString();
        }
    }
}