using System;
using GamePanelHUDCompass.Models;
using GamePanelHUDCore.Models;
using GamePanelHUDCore.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using UnityEngine;
using UnityEngine.UI;
using SettingsModel = GamePanelHUDCompass.Models.SettingsModel;

namespace GamePanelHUDCompass.Views
{
    public class CompassFireUIView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public CompassFireUIView(IntPtr ptr) : base(ptr)
        {
        }

        public bool active;

        public bool isBoss;

        public bool isFollower;

        public int Direction { get; private set; }

        public string who;

        public Vector3 where;

        public Color fireColor;

        public Color outlineColor;

        public Vector2 fireSizeDelta;

        public Vector2 outlineSizeDelta;

        [Il2CppFieldName(nameof(realOutline))] private Il2CppReferenceField<Image> realOutline;

        [Il2CppFieldName(nameof(virtualLeftOutline))] private Il2CppReferenceField<Image> virtualLeftOutline;

        [Il2CppFieldName(nameof(virtualRightOutline))] private Il2CppReferenceField<Image> virtualRightOutline;

        [Il2CppFieldName(nameof(realRed))] private Il2CppReferenceField<Image> realRed;

        [Il2CppFieldName(nameof(virtualLeftRed))] private Il2CppReferenceField<Image> virtualLeftRed;

        [Il2CppFieldName(nameof(virtualRightRed))] private Il2CppReferenceField<Image> virtualRightRed;

        private Animator _animatorFire;

        private RectTransform _rectTransform;

        private RectTransform _realOutlineRect;

        private RectTransform _virtualLeftOutlineRect;

        private RectTransform _virtualRightOutlineRect;

        private RectTransform _realRedRect;

        private RectTransform _virtualLeftRedRect;

        private RectTransform _virtualRightRedRect;

        private float _angle;

        private float FireX => -_angle * 8f + 8 * 360;

        private float FireXLeft => FireX - 8 * 360;

        private float FireXRight => FireX + 8 * 360;

        private void Awake()
        {
            _animatorFire = GetComponent<Animator>();

            _rectTransform = GetComponent<RectTransform>();

            _realOutlineRect = realOutline.Value.GetComponent<RectTransform>();
            _virtualLeftOutlineRect = virtualLeftOutline.Value.GetComponent<RectTransform>();
            _virtualRightOutlineRect = virtualRightOutline.Value.GetComponent<RectTransform>();

            _realRedRect = realRed.Value.GetComponent<RectTransform>();
            _virtualLeftRedRect = virtualLeftRed.Value.GetComponent<RectTransform>();
            _virtualRightRedRect = virtualRightRed.Value.GetComponent<RectTransform>();
        }

        private void Start()
        {
            _realOutlineRect.sizeDelta = outlineSizeDelta;
            _virtualLeftOutlineRect.sizeDelta = outlineSizeDelta;
            _virtualRightOutlineRect.sizeDelta = outlineSizeDelta;

            _realRedRect.sizeDelta = fireSizeDelta;
            _virtualLeftRedRect.sizeDelta = fireSizeDelta;
            _virtualRightRedRect.sizeDelta = fireSizeDelta;

            realOutline.Value.color = outlineColor;
            virtualLeftOutline.Value.color = outlineColor;
            virtualRightOutline.Value.color = outlineColor;

            realRed.Value.color = fireColor;
            virtualLeftRed.Value.color = fireColor;
            virtualRightRed.Value.color = fireColor;

            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var compassHUDModel = CompassHUDModel.Instance;
            var compassFireHUDModel = CompassFireHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            var lhs = where - compassFireHUDModel.CompassFire.CameraPosition;

            _angle = compassFireHUDModel.CompassFire.GetToAngle(lhs);

            var fireX = FireX;

            Direction = GetDirection(compassHUDModel.Compass.SizeDelta.x, compassHUDModel.Compass.CompassX, fireX,
                FireXLeft, FireXRight, lhs, compassFireHUDModel.CompassFire.PlayerRight);

            _rectTransform.anchoredPosition = new Vector2(fireX + compassHUDModel.Compass.CompassX,
                settingsModel.KeyCompassFireHeight.Value);

            _animatorFire.SetFloat(AnimatorHash.Active, settingsModel.KeyCompassFireActiveSpeed.Value);
            _animatorFire.SetFloat(AnimatorHash.Speed, settingsModel.KeyCompassFireWaitSpeed.Value);
            _animatorFire.SetFloat(AnimatorHash.ToSmallSpeed, settingsModel.KeyCompassFireToSmallSpeed.Value);
            _animatorFire.SetFloat(AnimatorHash.SmallSpeed, settingsModel.KeyCompassFireSmallWaitSpeed.Value);

            if (!active)
                return;

            _animatorFire.SetBool(AnimatorHash.Active, true);

            active = false;
        }

        public void Fire()
        {
            _animatorFire.SetTrigger(AnimatorHash.Fire);
        }

        private static int GetDirection(float panelX, float compassX, float fireX, float fireXLeft, float fireXRight,
            Vector3 lhs, Vector3 right)
        {
            var panelHalf = panelX / 2;

            var panelMaxX = panelHalf + compassX;

            var panelMinX = -panelHalf + compassX;

            var realInPanel = -fireX < panelMaxX && -fireX > panelMinX;

            var virtualInPanel = -fireXLeft < panelMaxX && -fireXLeft > panelMinX ||
                                 -fireXRight < panelMaxX && -fireXRight > panelMinX;

            if (!realInPanel && !virtualInPanel)
                return RealDirection(lhs, right) ? 1 : -1;

            return 0;
        }

        private static bool RealDirection(Vector3 lhs, Vector3 right)
        {
            return Vector3.Dot(lhs, right) < 0;
        }

        // ReSharper disable once UnusedMember.Local
        private void ToDestroy()
        {
            CompassFireHUDView.Remove(who);
        }

        public void Destroy()
        {
            HUDCoreModel.Instance.UpdateManger.Remove(this);
            Destroy(gameObject);
        }
    }
}