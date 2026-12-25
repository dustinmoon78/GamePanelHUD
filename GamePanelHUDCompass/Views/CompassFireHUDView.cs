using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using GamePanelHUDCompass.Models;
using GamePanelHUDCore.Models;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using TMPro;
using UnityEngine;
using SettingsModel = GamePanelHUDCompass.Models.SettingsModel;

namespace GamePanelHUDCompass.Views
{
    public class CompassFireHUDView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public CompassFireHUDView(IntPtr ptr) : base(ptr)
        {
        }

        private readonly ConcurrentDictionary<string, CompassFireUIView> _compassFires =
            new ConcurrentDictionary<string, CompassFireUIView>();

        private readonly List<string> _removes = new List<string>();

        [Il2CppFieldName(nameof(compassFireRoot))] private Il2CppReferenceField<Transform> compassFireRoot;

        [Il2CppFieldName(nameof(firesRoot))] private Il2CppReferenceField<Transform> firesRoot;

        [Il2CppFieldName(nameof(fireLeft))] private Il2CppReferenceField<TMP_Text> fireLeft;

        [Il2CppFieldName(nameof(fireRight))] private Il2CppReferenceField<TMP_Text> fireRight;

        private CanvasGroup _compassFireGroup;

        private RectTransform _rectTransform;

        private RectTransform _fireLeftRect;

        private RectTransform _fireRightRect;

        internal static Action<string> Remove;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();

            _compassFireGroup = compassFireRoot.Value.GetComponent<CanvasGroup>();

            _fireLeftRect = fireLeft.Value.GetComponent<RectTransform>();
            _fireRightRect = fireRight.Value.GetComponent<RectTransform>();

            Remove = RemoveFireUI;

            var compassFireHUDModel = CompassFireHUDModel.Instance;

            compassFireHUDModel.ShowFire = ShowFire;
            compassFireHUDModel.DestroyFire = DestroyFireUI;
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var fireLeft = this.fireLeft.Value;
            var fireRight = this.fireRight.Value;

            var compassHUDModel = CompassHUDModel.Instance;
            var compassFireHUDModel = CompassFireHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            _rectTransform.anchoredPosition = settingsModel.KeyAnchoredPosition.Value;
            _rectTransform.sizeDelta = compassHUDModel.Compass.SizeDelta;
            _rectTransform.localScale = settingsModel.KeyLocalScale.Value;

            _compassFireGroup.alpha =
                compassFireHUDModel.CompassFireHUDSw &&
                (settingsModel.KeyImmersiveCompass.Value && compassHUDModel.Compass.CompassState ||
                 !settingsModel.KeyImmersiveCompass.Value)
                    ? 1
                    : 0;

            var directionPosition = settingsModel.KeyCompassFireDirectionAnchoredPosition.Value;

            _fireLeftRect.anchoredPosition = new Vector2(-directionPosition.x, directionPosition.y);
            _fireLeftRect.localScale = settingsModel.KeyCompassFireDirectionScale.Value;
            var leftDirectionColor = settingsModel.KeyCompassFireColor.Value;

            _fireRightRect.anchoredPosition = directionPosition;
            _fireRightRect.localScale = settingsModel.KeyCompassFireDirectionScale.Value;
            var rightDirectionColor = settingsModel.KeyCompassFireColor.Value;

            var left = false;
            var right = false;
            if (_compassFires.Count > 0)
            {
                if (_removes.Count > 0)
                {
                    for (var i = 0; i < _removes.Count; i++)
                    {
                        var remove = _removes[i];

                        if (!_compassFires.TryRemove(remove, out var ui))
                            continue;

                        ui.Destroy();

                        _removes.RemoveAt(i);
                    }
                }

                foreach (var fireUI in _compassFires.Values)
                {
                    var isBoos = fireUI.isBoss;

                    var isFollower = fireUI.isFollower;

                    switch (fireUI.Direction)
                    {
                        case 1:
                            left = true;

                            if (isBoos)
                            {
                                leftDirectionColor = settingsModel.KeyCompassFireBossColor.Value;
                            }
                            else if (isFollower)
                            {
                                leftDirectionColor = settingsModel.KeyCompassFireFollowerColor.Value;
                            }

                            break;
                        case -1:
                            right = true;

                            if (isBoos)
                            {
                                rightDirectionColor = settingsModel.KeyCompassFireBossColor.Value;
                            }
                            else if (isFollower)
                            {
                                rightDirectionColor = settingsModel.KeyCompassFireFollowerColor.Value;
                            }

                            break;
                    }
                }
            }

            fireLeft.gameObject.SetActive(left && settingsModel.KeyCompassFireDirectionHUDSw.Value);
            fireRight.gameObject.SetActive(right && settingsModel.KeyCompassFireDirectionHUDSw.Value);

            fireLeft.fontStyle = settingsModel.KeyCompassFireDirectionStyles.Value;
            fireRight.fontStyle = settingsModel.KeyCompassFireDirectionStyles.Value;

            fireLeft.color = leftDirectionColor;
            fireRight.color = rightDirectionColor;
        }

        [HideFromIl2Cpp]
        private void ShowFire(FireModel fireModel)
        {
            var settingsModel = SettingsModel.Instance;
            var compassFireHUDModel = CompassFireHUDModel.Instance;

            if ((!fireModel.IsSilenced || !settingsModel.KeyCompassFireSilenced.Value) &&
                fireModel.Distance <= settingsModel.KeyCompassFireDistance.Value)
            {
                _compassFires.AddOrUpdate(fireModel.Who, key =>
                {
                    var fireUI = Instantiate(compassFireHUDModel.FirePrefab, firesRoot.Value)
                        .GetComponent<CompassFireUIView>();

                    fireUI.who = fireModel.Who;

                    fireUI.where = fireModel.Where;

                    var isBoss = fireModel.Role.IsBoss();
                    var isFollower = fireModel.Role.IsFollower();

                    fireUI.isBoss = isBoss;

                    fireUI.isFollower = isFollower;

                    if (isBoss)
                    {
                        fireUI.fireColor = settingsModel.KeyCompassFireBossColor.Value;
                        fireUI.outlineColor = settingsModel.KeyCompassFireBossOutlineColor.Value;
                    }
                    else if (isFollower)
                    {
                        fireUI.fireColor = settingsModel.KeyCompassFireFollowerColor.Value;
                        fireUI.outlineColor = settingsModel.KeyCompassFireFollowerOutlineColor.Value;
                    }
                    else
                    {
                        fireUI.fireColor = settingsModel.KeyCompassFireColor.Value;
                        fireUI.outlineColor = settingsModel.KeyCompassFireOutlineColor.Value;
                    }

                    fireUI.fireSizeDelta = settingsModel.KeyCompassFireSizeDelta.Value;

                    fireUI.outlineSizeDelta = settingsModel.KeyCompassFireOutlineSizeDelta.Value;

                    fireUI.active = true;

                    return fireUI;
                }, (key, value) =>
                {
                    if (value == null)
                        return null;

                    value.where = fireModel.Where;
                    value.Fire();

                    return value;
                });
            }
        }

        private void DestroyFireUI(string id)
        {
            if (SettingsModel.Instance.KeyCompassFireDeadDestroy.Value && _compassFires.ContainsKey(id))
            {
                RemoveFireUI(id);
            }
        }

        private void RemoveFireUI(string id)
        {
            if (!_removes.Contains(id))
            {
                _removes.Add(id);
            }
        }
    }
}