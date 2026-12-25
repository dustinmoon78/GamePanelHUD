using System;
using GamePanelHUDCore.Models;
using GamePanelHUDCore.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using TMPro;
using UnityEngine;

namespace GamePanelHUDWeapon.Views
{
    public class WeaponUIView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public WeaponUIView(IntPtr ptr) : base(ptr)
        {
        }

        public bool weaponNameAlways;

        public bool ammoTypeHUDSw;

        public bool fireModeHUDSw;

        public bool zeroWarning;

        public bool weaponIsTrigger;

        public int current;

        public int maximum;

        public int patron;

        public float normalized;

        public string weaponName;

        public string ammoType;

        public string fireMode;

        public float warningRate10;

        public float warningRate100;

        public float weaponNameSpeed;

        public float zeroWarningSpeed;

        public Color currentColor;

        public Color maxColor;

        public Color patronColor;

        public Color weaponNameColor;

        public Color ammoTypeColor;

        public Color fireModeColor;

        public Color addZerosColor;

        public Color warningColor;

        public FontStyles currentStyles;

        public FontStyles maximumStyles;

        public FontStyles patronStyles;

        public FontStyles weaponNameStyles;

        public FontStyles ammoTypeStyles;

        public FontStyles fireModeStyles;

        [Il2CppFieldName(nameof(zerosValue))] private Il2CppReferenceField<TMP_Text> zerosValue;

        [Il2CppFieldName(nameof(currentValue))] private Il2CppReferenceField<TMP_Text> currentValue;

        [Il2CppFieldName(nameof(maxSignValue))] private Il2CppReferenceField<TMP_Text> maxSignValue;

        [Il2CppFieldName(nameof(maxValue))] private Il2CppReferenceField<TMP_Text> maxValue;

        [Il2CppFieldName(nameof(patronSignValue))] private Il2CppReferenceField<TMP_Text> patronSignValue;

        [Il2CppFieldName(nameof(patronValue))] private Il2CppReferenceField<TMP_Text> patronValue;

        [Il2CppFieldName(nameof(weaponNameValue))] private Il2CppReferenceField<TMP_Text> weaponNameValue;

        [Il2CppFieldName(nameof(ammoTypeValue))] private Il2CppReferenceField<TMP_Text> ammoTypeValue;

        [Il2CppFieldName(nameof(fireModeValue))] private Il2CppReferenceField<TMP_Text> fireModeValue;

        private Animator _animatorWeaponName;

        private Animator _animatorCurrent;

        private Transform _patronPanelTransform;

        private Transform _fireModePanelTransform;

        private void Awake()
        {
            _animatorWeaponName = weaponNameValue.Value.transform.parent.GetComponent<Animator>();
            _animatorCurrent = currentValue.Value.GetComponent<Animator>();

            _patronPanelTransform = patronValue.Value.transform.parent;
            _fireModePanelTransform = fireModeValue.Value.transform.parent;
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
            var zerosValue = this.zerosValue.Value;
            var currentValue = this.currentValue.Value;
            var maxSignValue = this.maxSignValue.Value;
            var maxValue = this.maxValue.Value;
            var patronSignValue = this.patronSignValue.Value;
            var patronValue = this.patronValue.Value;
            var weaponNameValue = this.weaponNameValue.Value;
            var ammoTypeValue = this.ammoTypeValue.Value;
            var fireModeValue = this.fireModeValue.Value;

            //Set Current float and color and Style to String
            Color currentValueColor;
            if (current != 0 && (normalized > warningRate10 && maximum <= 10 ||
                                 normalized >= warningRate100 && maximum > 10))
            {
                currentValueColor = currentColor;
            }
            else
            {
                currentValueColor = warningColor;
            }

            if (current < 10 && maximum > 10)
            {
                zerosValue.gameObject.SetActive(true);
                currentValue.alignment = TextAlignmentOptions.TopLeft;
            }
            else
            {
                zerosValue.gameObject.SetActive(false);
                currentValue.alignment = TextAlignmentOptions.TopRight;
            }

            zerosValue.fontStyle = currentStyles;
            zerosValue.color = addZerosColor;

            currentValue.fontStyle = currentStyles;
            currentValue.color = currentValueColor;
            currentValue.text = current.ToString();

            maxSignValue.fontStyle = maximumStyles;
            maxSignValue.color = maxColor;

            //Set Maximum float and color and Style to String
            maxValue.fontStyle = maximumStyles;
            maxValue.color = maxColor;
            maxValue.text = maximum.ToString();

            patronSignValue.fontStyle = patronStyles;
            patronSignValue.color = patronColor;

            //Patron HUD display
            _patronPanelTransform.gameObject.SetActive(patron != 0);

            //Set Patron float and color and Style to String
            patronValue.fontStyle = patronStyles;
            patronValue.color = patronColor;
            patronValue.text = patron.ToString();

            //Set Weapon Name
            weaponNameValue.fontStyle = weaponNameStyles;
            weaponNameValue.color = weaponNameColor;
            weaponNameValue.text = weaponName;

            _animatorWeaponName.SetBool(AnimatorHash.Always, weaponNameAlways);
            _animatorWeaponName.SetFloat(AnimatorHash.Speed, weaponNameSpeed);

            _animatorCurrent.SetBool(AnimatorHash.Zero, current == 0 && patron == 0 && zeroWarning);
            _animatorCurrent.SetFloat(AnimatorHash.Speed, zeroWarningSpeed);

            //Fire Mode HUD display
            _fireModePanelTransform.gameObject.SetActive(fireModeHUDSw);

            //Set Fire Mode
            fireModeValue.fontStyle = fireModeStyles;
            fireModeValue.color = fireModeColor;
            fireModeValue.text = fireMode;

            ammoTypeValue.gameObject.SetActive(ammoTypeHUDSw);

            ammoTypeValue.fontStyle = ammoTypeStyles;
            ammoTypeValue.color = ammoTypeColor;
            ammoTypeValue.text = ammoType;

            if (!weaponIsTrigger)
                return;

            _animatorWeaponName.SetTrigger(AnimatorHash.Active);

            weaponIsTrigger = false;
        }
    }
}