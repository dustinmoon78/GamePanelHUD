using System;
using System.Collections;
using GamePanelHUDCore.Models;
using GamePanelHUDCore.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using TMPro;
using UnityEngine;
using SettingsModel = GamePanelHUDKill.Models.SettingsModel;

namespace GamePanelHUDKill.Views
{
    public class KillUIView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public KillUIView(IntPtr ptr) : base(ptr)
        {
        }

        public bool active;

        public bool isKillInfo;

        public bool hasXp;

        public bool canDestroy;

        public string text;

        public string text2;

        public int xp;

        public Color xpColor;

        public FontStyles textFontStyles;

        public KillUIView after;

        [Il2CppFieldName(nameof(textValue))] private Il2CppReferenceField<TMP_Text> textValue;

        [Il2CppFieldName(nameof(xpValue))] private Il2CppReferenceField<TMP_Text> xpValue;

        private Animator _animatorKillUI;

        private void Awake()
        {
            _animatorKillUI = GetComponent<Animator>();
        }

        private void Start()
        {
            textValue.Value.fontStyle = textFontStyles;

            if (hasXp)
            {
                var xpValue = this.xpValue.Value;

                xpValue.fontStyle = SettingsModel.Instance.KeyKillXpStyles.Value;
                xpValue.color = xpColor;
                xpValue.text = xp.ToString();
            }

            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var settingsModel = SettingsModel.Instance;

            _animatorKillUI.SetFloat(AnimatorHash.Speed, settingsModel.KeyKillWaitSpeed.Value);

            if (active)
            {
                _animatorKillUI.SetBool(AnimatorHash.Active, true);

                StartCoroutine(TextPlay());

                active = false;
            }

            if (!canDestroy)
                return;

            _animatorKillUI.SetBool(AnimatorHash.CanDestroy, true);

            canDestroy = false;
        }

        [HideFromIl2Cpp]
        private IEnumerator TextPlay()
        {
            var settingsModel = SettingsModel.Instance;

            var textValue = this.textValue.Value;

            textValue.text = text;

            yield return TextAnimToLeft(textValue, settingsModel.KeyKillWriteWaitTime.Value);

            if (isKillInfo)
            {
                yield return new WaitForSecondsRealtime(settingsModel.KeyKillWaitTime.Value);

                textValue.text = text2;

                yield return TextAnimToRight(textValue, settingsModel.KeyKillWrite2WaitTime.Value);
            }

            _animatorKillUI.SetBool(AnimatorHash.Complete, true);

            KillHUDView.HasWaitInfoMinus();
        }

        private static IEnumerator TextAnimToRight(TMP_Text tmpText, float waitTime)
        {
            tmpText.ForceMeshUpdate();
            var textInfo = tmpText.textInfo;
            var textCount = textInfo.characterCount;

            tmpText.maxVisibleCharacters = 0;

            var complete = false;
            var current = 0;

            while (!complete)
            {
                if (current > textCount)
                {
                    current = textCount;

                    complete = true;
                }

                tmpText.maxVisibleCharacters = current;
                current++;

                yield return new WaitForSecondsRealtime(waitTime);
            }
        }

        private static IEnumerator TextAnimToLeft(TMP_Text tmpText, float waitTime)
        {
            tmpText.ForceMeshUpdate();
            var textInfo = tmpText.textInfo;
            var textCount = textInfo.characterCount;

            tmpText.firstVisibleCharacter = textCount;

            var complete = false;
            var current = textCount;

            while (!complete)
            {
                if (current < 0)
                {
                    current = 0;

                    complete = true;
                }

                tmpText.firstVisibleCharacter = current;
                current--;

                yield return new WaitForSecondsRealtime(waitTime);
            }
        }

        // ReSharper disable once UnusedMember.Local
        private void Destroy()
        {
            if (after != null)
            {
                after.canDestroy = true;
            }

            KillHUDView.HasInfoMinus();
            HUDCoreModel.Instance.UpdateManger.Remove(this);
            Destroy(gameObject);
        }
    }
}