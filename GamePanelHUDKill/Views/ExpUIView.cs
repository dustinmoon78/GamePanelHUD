using System;
using GamePanelHUDCore.Models;
using GamePanelHUDCore.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using KmyTarkovUtils;
using TMPro;
using UnityEngine;

namespace GamePanelHUDKill.Views
{
    public class ExpUIView : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public ExpUIView(IntPtr ptr) : base(ptr)
        {
        }

        public bool active;

        public int xp;

        public int waitXp;

        public Color xpColor;

        public float xpWaitSpeed;

        public FontStyles xpStyles;

        public bool IsAnim => !IsPassive && !IsClear;

        private bool IsPassive => _animatorExpUI.GetCurrentAnimatorStateInfo(0).shortNameHash == AnimatorHash.Passive;

        private bool IsClear => _animatorExpUI.GetCurrentAnimatorStateInfo(0).shortNameHash == AnimatorHash.Clear;

        [Il2CppFieldName(nameof(xpValue))] private Il2CppReferenceField<TMP_Text> xpValue;

        private Animator _animatorExpUI;

        private void Awake()
        {
            _animatorExpUI = GetComponent<Animator>();
        }

        private void Start()
        {
            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            _animatorExpUI.SetFloat(AnimatorHash.Speed, xpWaitSpeed);

            if (!active || IsClear)
                return;

            xp += waitXp;

            waitXp = 0;

            var xpValue = this.xpValue.Value;

            xpValue.fontStyle = xpStyles;
            xpValue.color = xpColor;
            xpValue.text = xp.ToString();

            _animatorExpUI.SetTrigger(AnimatorHash.Active);

            active = false;
        }

        public void XpUp(int up, int lastXp)
        {
            if (!IsClear)
            {
                xp += up + lastXp;

                active = true;
            }
            else
            {
                waitXp += up + lastXp;

                active = true;
            }
        }

        public void XpComplete()
        {
            _animatorExpUI.SetTrigger(AnimatorHash.Complete);
        }

        // ReSharper disable once UnusedMember.Local
        private void ClearXp()
        {
            xp = 0;
        }
    }
}