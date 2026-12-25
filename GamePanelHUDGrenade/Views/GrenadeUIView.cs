using System;
using GamePanelHUDCore.Models;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using TMPro;
using UnityEngine;

namespace GamePanelHUDGrenade.Views
{
    public class GrenadeUIView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public GrenadeUIView(IntPtr ptr) : base(ptr)
        {
        }

        public bool zeroWarning;

        public int grenadeAmount;

        public Color grenadeColor;

        public Color warningColor;

        public FontStyles grenadeStyles;

        // ReSharper disable once InconsistentNaming
        [Il2CppFieldName(nameof(countValue))] private Il2CppReferenceField<TMP_Text> countValue;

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
            var countValue = this.countValue.Value;

            //Set GrenadeAmount int and color and Style to String
            Color grenadeValueColor;
            if (zeroWarning && grenadeAmount != 0 || !zeroWarning)
            {
                grenadeValueColor = grenadeColor;
            }
            else
            {
                grenadeValueColor = warningColor;
            }

            countValue.fontStyle = grenadeStyles;
            countValue.color = grenadeValueColor;
            countValue.text = grenadeAmount.ToString();
        }
    }
}